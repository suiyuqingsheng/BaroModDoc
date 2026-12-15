using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BaroAutoDocZh;

internal sealed class TranslationTable
{
    public Dictionary<string, string> Strings { get; } = new(StringComparer.Ordinal);
    public Dictionary<string, string> Fragments { get; } = new(StringComparer.Ordinal);

    public static TranslationTable Load(string path)
    {
        var table = new TranslationTable();
        if (!File.Exists(path)) { return table; }

        using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        JsonElement root = doc.RootElement;
        if (root.TryGetProperty("strings", out JsonElement strings) && strings.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty prop in strings.EnumerateObject())
            {
                table.Strings[prop.Name] = prop.Value.GetString() ?? string.Empty;
            }
        }

        if (root.TryGetProperty("fragments", out JsonElement fragments) && fragments.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty prop in fragments.EnumerateObject())
            {
                table.Fragments[prop.Name] = prop.Value.GetString() ?? string.Empty;
            }
        }

        return table;
    }
}

internal sealed record PageTranslationResult(
    string Markdown,
    int TranslatedBlocks,
    int UntranslatedBlocks,
    IReadOnlyList<string> StaleKeys);

internal sealed class MarkdownTranslator
{
    private sealed record FragmentEntry(string Source, string From, string To);

    private readonly TranslationTable common;
    private readonly TranslationTable page;
    private readonly List<FragmentEntry> fragments;

    private readonly HashSet<string> usedKeys = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> slugCounts = new(StringComparer.Ordinal);
    private int translatedBlocks;
    private int untranslatedBlocks;

    private static readonly Regex ListPrefixRegex = new(@"^(\s*(?:[-+*]|\d+\.)\s+)(.*)$", RegexOptions.Compiled);
    private static readonly Regex HeadingRegex = new(@"^(#{1,6})[ \t]+(.*?)\s*$", RegexOptions.Compiled);
    private static readonly Regex ExplicitIdRegex = new(@"\s*\{#([^}]+)\}\s*$", RegexOptions.Compiled);
    private static readonly Regex SeparatorCellRegex = new(@"^:?-+:?$", RegexOptions.Compiled);
    private static readonly Regex HtmlTagRegex = new(@"<[^>]*>", RegexOptions.Compiled);
    private static readonly Regex MarkdownLinkRegex = new(@"\[([^\]]*)\]\([^)]*\)", RegexOptions.Compiled);
    private static readonly Regex WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex SiteLinkRegex = new(@"\(/BaroModDoc/([^)\s]+)\)", RegexOptions.Compiled);

    private readonly string pageDirectory;

    public MarkdownTranslator(TranslationTable common, TranslationTable page, string relativePath)
    {
        this.common = common;
        this.page = page;
        pageDirectory = Path.GetDirectoryName(relativePath)?.Replace('\\', '/') ?? string.Empty;

        fragments = new List<FragmentEntry>();
        foreach (var (from, to) in common.Fragments) { fragments.Add(new("common", from, to)); }
        foreach (var (from, to) in page.Fragments) { fragments.Add(new("page", from, to)); }
        fragments.Sort(static (a, b) => b.From.Length.CompareTo(a.From.Length));
    }

    public PageTranslationResult Translate(string source)
    {
        string normalized = source.Replace("\r\n", "\n").Replace('\r', '\n');
        (List<string> frontMatter, string body) = SplitFrontMatter(normalized);

        UpdateFrontMatter(frontMatter);
        string[] lines = body.Split('\n');
        List<string> output = new();
        bool inFence = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string trimmed = line.Trim();

            if (IsFenceDelimiter(trimmed))
            {
                inFence = !inFence;
                output.Add(line);
                continue;
            }

            if (inFence)
            {
                output.Add(line);
                continue;
            }

            if (trimmed.StartsWith('|'))
            {
                int end = i;
                while (end + 1 < lines.Length && lines[end + 1].Trim().StartsWith('|')) { end++; }
                if (end > i && IsSeparatorRow(lines[i + 1]))
                {
                    output.AddRange(TranslateTable(lines, i, end));
                    i = end;
                    continue;
                }
            }

            if (trimmed.Length == 0 || trimmed == "---")
            {
                output.Add(line);
                continue;
            }

            Match headingMatch = HeadingRegex.Match(line);
            if (headingMatch.Success)
            {
                output.Add(TranslateHeading(headingMatch));
                continue;
            }

            Match listMatch = ListPrefixRegex.Match(line);
            if (listMatch.Success)
            {
                string content = listMatch.Groups[2].Value;
                (string translated, bool ok, bool changed) = TranslateText(content);
                output.Add(ok || changed ? listMatch.Groups[1].Value + translated : line);
                continue;
            }

            string leading = line[..(line.Length - line.TrimStart().Length)];
            (string translatedLine, bool translatedOk, bool fragmentsChanged) = TranslateText(trimmed);
            output.Add(translatedOk || fragmentsChanged ? leading + translatedLine : line);
        }

        bool inFenceOutput = false;
        for (int i = 0; i < output.Count; i++)
        {
            if (IsFenceDelimiter(output[i].Trim()))
            {
                inFenceOutput = !inFenceOutput;
                continue;
            }

            if (!inFenceOutput)
            {
                output[i] = RewriteSiteLinks(output[i]);
            }
        }

        string result = string.Join('\n', output);
        if (!result.EndsWith('\n')) { result += "\n"; }

        if (!frontMatter.Any(static l => l.TrimStart().StartsWith("title:", StringComparison.Ordinal)))
        {
            string? pageTitle = null;
            foreach (string outputLine in output)
            {
                Match levelOne = HeadingRegex.Match(outputLine);
                if (levelOne.Success && levelOne.Groups[1].Value == "#")
                {
                    pageTitle = ExplicitIdRegex.Replace(levelOne.Groups[2].Value, string.Empty).Trim();
                    break;
                }
            }

            if (!string.IsNullOrWhiteSpace(pageTitle))
            {
                frontMatter.Add($"title: \"{pageTitle.Replace("\"", "\\\"")}\"");
            }
        }

        var builder = new StringBuilder();
        builder.Append("---\n");
        foreach (string fmLine in frontMatter) { builder.Append(fmLine).Append('\n'); }
        builder.Append("---\n\n");
        builder.Append(result);

        List<string> stale = new();
        foreach (string key in page.Strings.Keys.Concat(page.Fragments.Keys))
        {
            if (!usedKeys.Contains(key)) { stale.Add(key); }
        }

        return new PageTranslationResult(builder.ToString(), translatedBlocks, untranslatedBlocks, stale);
    }

    private static bool IsFenceDelimiter(string trimmed)
        => trimmed.StartsWith("```", StringComparison.Ordinal) || trimmed.StartsWith("~~~", StringComparison.Ordinal);

    private static (List<string> FrontMatter, string Body) SplitFrontMatter(string text)
    {
        List<string> frontMatter = new();
        if (!text.StartsWith("---\n", StringComparison.Ordinal)) { return (frontMatter, text); }

        int end = text.IndexOf("\n---\n", 4, StringComparison.Ordinal);
        if (end < 0)
        {
            if (text.EndsWith("\n---", StringComparison.Ordinal) && text.Length > 8)
            {
                end = text.Length - 4;
            }
            else
            {
                return (frontMatter, text);
            }
        }

        string block = text[4..end];
        foreach (string line in block.Split('\n'))
        {
            if (line.Length > 0) { frontMatter.Add(line); }
        }

        int bodyStart = end + 4;
        if (bodyStart > text.Length) { bodyStart = text.Length; }
        return (frontMatter, text[bodyStart..]);
    }

    private static void UpdateFrontMatter(List<string> frontMatter)
    {
        bool foundLang = false;
        for (int i = 0; i < frontMatter.Count; i++)
        {
            if (frontMatter[i].TrimStart().StartsWith("lang:", StringComparison.Ordinal))
            {
                frontMatter[i] = "lang: zh";
                foundLang = true;
            }
        }

        if (!foundLang) { frontMatter.Add("lang: zh"); }
    }

    private string TranslateHeading(Match match)
    {
        string hashes = match.Groups[1].Value;
        string text = match.Groups[2].Value.Trim();
        string? explicitId = null;
        Match idMatch = ExplicitIdRegex.Match(text);
        if (idMatch.Success)
        {
            explicitId = idMatch.Groups[1].Value;
            text = text[..idMatch.Index].TrimEnd();
        }

        if (!TryLookupExact(text, out string translated))
        {
            return match.Value;
        }

        translatedBlocks++;
        string slug = explicitId ?? BuildUniqueSlug(text);
        return $"{hashes} {translated} {{#{slug}}}";
    }

    private string BuildUniqueSlug(string heading)
    {
        string baseSlug = BuildSlug(heading);
        if (!slugCounts.TryGetValue(baseSlug, out int count))
        {
            slugCounts[baseSlug] = 1;
            return baseSlug;
        }

        slugCounts[baseSlug] = count + 1;
        return $"{baseSlug}-{count}";
    }

    private static string BuildSlug(string heading)
    {
        string s = HtmlTagRegex.Replace(heading, string.Empty);
        s = s.Replace("`", string.Empty);
        s = MarkdownLinkRegex.Replace(s, "$1");
        s = s.ToLowerInvariant();

        var builder = new StringBuilder();
        foreach (char c in s)
        {
            if (char.IsLetterOrDigit(c) || c is ' ' or '-' or '_') { builder.Append(c); }
        }

        return WhitespaceRegex.Replace(builder.ToString().Trim(), "-");
    }

    private string RewriteSiteLinks(string line)
    {
        if (!line.Contains("/BaroModDoc/", StringComparison.Ordinal)) { return line; }

        return SiteLinkRegex.Replace(line, match =>
        {
            string target = match.Groups[1].Value;
            string anchor = string.Empty;
            int hashIndex = target.IndexOf('#');
            if (hashIndex >= 0)
            {
                anchor = target[hashIndex..];
                target = target[..hashIndex];
            }

            string basePath = Path.Combine(Path.GetTempPath(), "baromodoc-zh-root");
            string from = Path.Combine(basePath, pageDirectory.Replace('/', Path.DirectorySeparatorChar));
            string to = Path.Combine(basePath, target.Replace('/', Path.DirectorySeparatorChar));
            string relative = Path.GetRelativePath(from, to).Replace('\\', '/');
            return $"({relative}{anchor})";
        });
    }

    private bool IsSeparatorRow(string line)
    {
        List<string> cells = SplitRow(line);
        return cells.Count > 0 && cells.All(static c => c.Length > 0 && SeparatorCellRegex.IsMatch(c));
    }

    private static List<string> SplitRow(string line)
    {
        string text = line.Trim();
        if (text.StartsWith('|')) { text = text[1..]; }
        if (text.EndsWith('|') && (text.Length < 2 || text[^2] != '\\')) { text = text[..^1]; }

        List<string> cells = new();
        StringBuilder current = new();
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '\\' && i + 1 < text.Length)
            {
                current.Append(c).Append(text[i + 1]);
                i++;
            }
            else if (c == '|')
            {
                cells.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        cells.Add(current.ToString().Trim());
        return cells;
    }

    private IEnumerable<string> TranslateTable(string[] lines, int start, int end)
    {
        List<List<string>> rows = new();
        List<bool> separators = new();
        for (int i = start; i <= end; i++)
        {
            List<string> cells = SplitRow(lines[i]);
            bool separator = i > start && cells.Count > 0 && cells.All(static c => c.Length > 0 && SeparatorCellRegex.IsMatch(c));
            if (separator)
            {
                rows.Add(cells);
                separators.Add(true);
                continue;
            }

            List<string> translatedCells = new(cells.Count);
            foreach (string cell in cells)
            {
                if (cell.Length == 0)
                {
                    translatedCells.Add(cell);
                    continue;
                }

                (string translated, bool ok, bool changed) = TranslateText(cell);
                if (ok || changed)
                {
                    translatedCells.Add(translated);
                }
                else
                {
                    translatedCells.Add(cell);
                    if (IsLikelyProse(cell)) { untranslatedBlocks++; }
                }
            }
            rows.Add(translatedCells);
            separators.Add(false);
        }

        int columnCount = rows.Count == 0 ? 0 : rows.Max(static r => r.Count);
        int[] widths = new int[columnCount];
        for (int r = 0; r < rows.Count; r++)
        {
            if (separators[r]) { continue; }
            for (int c = 0; c < rows[r].Count; c++)
            {
                widths[c] = Math.Max(widths[c], DisplayWidth(rows[r][c]));
            }
        }

        List<string> output = new();
        for (int r = 0; r < rows.Count; r++)
        {
            var builder = new StringBuilder("|");
            for (int c = 0; c < columnCount; c++)
            {
                if (separators[r])
                {
                    int width = Math.Max(3, widths[c]);
                    builder.Append(' ').Append('-', width).Append(" |");
                }
                else
                {
                    string cell = c < rows[r].Count ? rows[r][c] : string.Empty;
                    builder.Append(' ').Append(PadToDisplayWidth(cell, widths[c])).Append(" |");
                }
            }
            output.Add(builder.ToString());
        }

        return output;
    }

    private static int DisplayWidth(string text)
    {
        int width = 0;
        foreach (Rune rune in text.EnumerateRunes())
        {
            width += IsWideRune(rune.Value) ? 2 : 1;
        }
        return width;
    }

    private static bool IsWideRune(int codePoint)
    {
        return (codePoint >= 0x1100 && codePoint <= 0x115F)
            || (codePoint >= 0x2E80 && codePoint <= 0xA4CF)
            || (codePoint >= 0xAC00 && codePoint <= 0xD7A3)
            || (codePoint >= 0xF900 && codePoint <= 0xFAFF)
            || (codePoint >= 0xFE30 && codePoint <= 0xFE6F)
            || (codePoint >= 0xFF00 && codePoint <= 0xFF60)
            || (codePoint >= 0xFFE0 && codePoint <= 0xFFE6)
            || (codePoint >= 0x1F300 && codePoint <= 0x1FAFF)
            || (codePoint >= 0x20000 && codePoint <= 0x3FFFD);
    }

    private static string PadToDisplayWidth(string text, int targetWidth)
    {
        int width = DisplayWidth(text);
        return width >= targetWidth ? text : text + new string(' ', targetWidth - width);
    }

    private (string Text, bool Exact, bool Changed) TranslateText(string text)
    {
        if (TryLookupExact(text, out string exact))
        {
            translatedBlocks++;
            return (exact, true, true);
        }

        string current = text;
        bool changed = false;
        foreach (FragmentEntry fragment in fragments)
        {
            if (current.Contains(fragment.From, StringComparison.Ordinal))
            {
                current = current.Replace(fragment.From, fragment.To, StringComparison.Ordinal);
                if (fragment.Source == "page") { usedKeys.Add(fragment.From); }
                changed = true;
            }
        }

        if (changed)
        {
            translatedBlocks++;
            return (current, false, true);
        }

        if (IsLikelyProse(text)) { untranslatedBlocks++; }
        return (text, false, false);
    }

    private bool TryLookupExact(string text, out string translation)
    {
        if (page.Strings.TryGetValue(text, out translation!))
        {
            usedKeys.Add(text);
            return true;
        }

        if (common.Strings.TryGetValue(text, out translation!))
        {
            return true;
        }

        translation = string.Empty;
        return false;
    }

    private static bool IsLikelyProse(string text)
    {
        if (text.Length == 0) { return false; }
        return text.Contains(' ');
    }
}
