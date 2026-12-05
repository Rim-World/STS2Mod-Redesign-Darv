using System.Text.Json;
using DarvRelicPoolMod;

// W3 静态检查：统一开关、四个入口、初始化顺序、禁用页面与 14 语言键。
// 不启动游戏，不加载 sts2/Godot。

var failures = new List<string>();
var root = Directory.GetCurrentDirectory();
while (!Directory.Exists(Path.Combine(root, "9.SRC")))
{
    root = Directory.GetParent(root)?.FullName
        ?? throw new InvalidOperationException("Cannot locate repository root.");
}

void Check(string name, bool condition)
{
    if (!condition)
    {
        failures.Add(name);
    }
}

string Read(string relativePath) => File.ReadAllText(Path.Combine(root, relativePath));

// 开关本身：默认启用，可关闭并恢复。
Check("gate starts enabled", CustomBehaviorGate.Enabled);
CustomBehaviorGate.Disable();
Check("gate disables", !CustomBehaviorGate.Enabled);
CustomBehaviorGate.Enabled = true;
Check("gate restores", CustomBehaviorGate.Enabled);

var optionPool = Read("9.SRC/DarvRelicPoolMod/DarvOptionPool.cs");
Check("option pool gates ShouldUseCustomPool", optionPool.Contains("if (!ModEntry.CustomBehaviorEnabled)"));

var allOptions = Read("9.SRC/DarvRelicPoolMod/Patches/DarvAllPossibleOptionsPatcher.cs");
Check("all-options prefix gates", allOptions.Contains("if (!ModEntry.CustomBehaviorEnabled)"));

var wrist = Read("9.SRC/DarvRelicPoolMod/Patches/WristBladeCompatPatcher.cs");
Check("wrist-blade postfix gates", wrist.Contains("if (!ModEntry.CustomBehaviorEnabled)"));

var settings = Read("9.SRC/DarvRelicPoolMod/DarvSettingsUi.cs");
Check("settings gates controls", settings.Contains("if (!ModEntry.CustomBehaviorEnabled)"));
Check("settings registers disabled page", settings.Contains("RegisterDisabledPage();"));

var modEntry = Read("9.SRC/DarvRelicPoolMod/ModEntry.cs");
var required = modEntry.IndexOf("ApplyRequiredPatches();", StringComparison.Ordinal);
var settingsRegister = modEntry.IndexOf("DarvSettingsUi.Register();", StringComparison.Ordinal);
var cosmetic = modEntry.IndexOf("ApplyCosmeticPatches();", StringComparison.Ordinal);
Check("required patches run before settings page", required >= 0 && required < settingsRegister);
Check("settings page runs before cosmetic patches", settingsRegister >= 0 && settingsRegister < cosmetic);
Check("required failure callback disables gate", modEntry.Contains("ApplyRequiredPatcher(patcher, DisableCustomBehavior)"));
Check("ignored required target disables gate", modEntry.Contains("AppliedPatchCount != patcher.RegisteredPatchCount"));
Check("settings registration failure disables gate", modEntry.Contains("settings page registration failed"));
Check("required exception disables gate", modEntry.Contains("CustomBehaviorGate.Disable();"));

var disabledStart = settings.IndexOf("private static void RegisterDisabledPage", StringComparison.Ordinal);
var disabledEnd = settings.IndexOf("private static Control BuildSneckoRow", disabledStart, StringComparison.Ordinal);
Check("disabled page method exists", disabledStart >= 0 && disabledEnd > disabledStart);
if (disabledStart >= 0 && disabledEnd > disabledStart)
{
    var disabledPage = settings[disabledStart..disabledEnd];
    Check("disabled page shows notice", disabledPage.Contains("section.disabled.notice"));
    Check("disabled page has no toggle", !disabledPage.Contains("AddToggle"));
    Check("disabled page has no custom control", !disabledPage.Contains("AddCustom"));
    Check("disabled page has no save button", !disabledPage.Contains("AddButton"));
}

var localizationDir = Path.Combine(root, "9.SRC/DarvRelicPoolMod/DarvRelicPoolMod/localization/settings");
var localizationFiles = Directory.GetFiles(localizationDir, "*.json");
Check("14 localization files", localizationFiles.Length == 14);
foreach (var file in localizationFiles)
{
    using var document = JsonDocument.Parse(File.ReadAllText(file));
    var keys = document.RootElement.EnumerateObject().Select(property => property.Name).ToHashSet();
    Check($"{Path.GetFileName(file)} has 37 keys", keys.Count == 37);
    Check($"disabled notice in {Path.GetFileName(file)}", keys.Contains("section.disabled.notice"));
}

if (failures.Count > 0)
{
    Console.WriteLine("FAIL");
    foreach (var failure in failures)
    {
        Console.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("PASS: W3 gate and four entry points; disabled page has no controls; 14 locales x 37 keys");
return 0;
