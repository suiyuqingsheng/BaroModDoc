using System.Text;
using BaroAutoDocZh;

const string DefaultDocsDir = "docs";
const string DefaultTranslationsDir = "translations";

string docsDir = DefaultDocsDir;
string translationsDir = DefaultTranslationsDir;
string? outputDir = null;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--docs":
            docsDir = RequireValue(args, ref i);
            break;
        case "--translations":
            translationsDir = RequireValue(args, ref i);
            break;
        case "--output":
            outputDir = RequireValue(args, ref i);
            break;
        case "--help":
        case "-h":
            PrintUsage();
            return 0;
        default:
            Console.Error.WriteLine($"未知参数：{args[i]}");
            PrintUsage();
            return 1;
    }
}

docsDir = Path.GetFullPath(docsDir);
translationsDir = Path.GetFullPath(translationsDir);
outputDir = Path.GetFullPath(outputDir ?? Path.Combine(docsDir, "zh"));

if (!Directory.Exists(docsDir))
{
    Console.Error.WriteLine($"找不到文档目录：{docsDir}");
    return 1;
}

string commonTranslationPath = Path.Combine(translationsDir, "_common.json");
TranslationTable common = TranslationTable.Load(commonTranslationPath);
if (!File.Exists(commonTranslationPath))
{
    Console.WriteLine($"提示：未找到公共译文文件 {commonTranslationPath}，仅使用逐页译文。");
}

List<string> sourceFiles = CollectGeneratedSources(docsDir);
sourceFiles.Sort(StringComparer.Ordinal);

int pagesWritten = 0;
int totalTranslated = 0;
int totalUntranslated = 0;
int totalStale = 0;
Encoding utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

foreach (string sourceFile in sourceFiles)
{
    string relativePath = Path.GetRelativePath(docsDir, sourceFile).Replace('\\', '/');
    string translationPath = Path.Combine(
        translationsDir,
        Path.ChangeExtension(relativePath, null) + ".json");

    TranslationTable pageTable = TranslationTable.Load(translationPath);
    string source = File.ReadAllText(sourceFile, Encoding.UTF8);
    MarkdownTranslator translator = new(common, pageTable, relativePath);
    PageTranslationResult result = translator.Translate(source);

    string destinationFile = Path.Combine(outputDir, relativePath.Replace('/', Path.DirectorySeparatorChar));
    Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);
    File.WriteAllText(destinationFile, result.Markdown, utf8NoBom);

    pagesWritten++;
    totalTranslated += result.TranslatedBlocks;
    totalUntranslated += result.UntranslatedBlocks;

    if (result.TranslatedBlocks > 0 || result.UntranslatedBlocks > 0)
    {
        Console.WriteLine($"  {relativePath}: 已翻译 {result.TranslatedBlocks} 块，回退英文 {result.UntranslatedBlocks} 块");
    }

    if (result.StaleKeys.Count > 0)
    {
        totalStale += result.StaleKeys.Count;
        string displayPath = Path.GetRelativePath(translationsDir, translationPath).Replace('\\', '/');
        Console.WriteLine($"警告：{displayPath} 中有 {result.StaleKeys.Count} 条译文未在源文档中出现（可能需要同步上游后更新）：");
        foreach (string key in result.StaleKeys)
        {
            Console.WriteLine($"    - {key}");
        }
    }
}

Console.WriteLine($"已生成 {pagesWritten} 个页面到 {outputDir}");
Console.WriteLine($"共翻译 {totalTranslated} 个文本块，回退英文 {totalUntranslated} 个文本块。");
if (totalStale > 0)
{
    Console.WriteLine($"存在 {totalStale} 条过期译文，请检查上面的警告。");
}

return 0;

static string RequireValue(string[] args, ref int index)
{
    if (index + 1 >= args.Length)
    {
        throw new ArgumentException($"参数 {args[index]} 缺少值。");
    }
    return args[++index];
}

static void PrintUsage()
{
    Console.WriteLine("""
        用法：BaroAutoDocZh [选项]

        根据英文文档和译文映射生成中文文档。

        选项：
          --docs <目录>          英文文档目录（默认：docs）
          --translations <目录>  译文映射目录（默认：translations）
          --output <目录>        中文文档输出目录（默认：docs/zh）
          -h, --help             显示此帮助
        """);
}

static List<string> CollectGeneratedSources(string docsDir)
{
    string[] generatedDirs = { "ContentTypes", "EventActions", "ItemComponents", "Plugins/Services" };
    string[] generatedMiscFiles =
    {
        "Misc/Attack.md",
        "Misc/Explosion.md",
        "Misc/RelatedItem.md",
        "Misc/ScriptedEvents.md",
        "Misc/StatTypes.md",
        "Misc/StatusEffect.md"
    };
    HashSet<string> manualPages = new(StringComparer.OrdinalIgnoreCase)
    {
        "ContentTypes/Character.md",
        "ContentTypes/Item.md"
    };

    List<string> files = new();
    foreach (string dir in generatedDirs)
    {
        string fullDir = Path.Combine(docsDir, dir.Replace('/', Path.DirectorySeparatorChar));
        if (!Directory.Exists(fullDir)) { continue; }

        foreach (string file in Directory.EnumerateFiles(fullDir, "*.md", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(docsDir, file).Replace('\\', '/');
            if (manualPages.Contains(relative)) { continue; }
            files.Add(file);
        }
    }

    foreach (string misc in generatedMiscFiles)
    {
        string fullPath = Path.Combine(docsDir, misc.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath)) { files.Add(fullPath); }
    }

    return files;
}
