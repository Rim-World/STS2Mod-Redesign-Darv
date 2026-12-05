using System.Linq.Expressions;
using System.Reflection;

// 隔离验证 DarvSettingsPersistence.WriteAndVerify 的四种返回路径。
// 不启动游戏、不加载 Godot；只通过反射调用主程序集里的纯验证方法。

var assemblyPath = args.Length > 0
    ? args[0]
    : Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "../../../../../../9.SRC/DarvRelicPoolMod/.godot/mono/temp/bin/Debug/DarvRelicPoolMod.dll"));

var asm = Assembly.LoadFrom(assemblyPath);
var settingsType = asm.GetType("DarvRelicPoolMod.DarvSettings", throwOnError: true)!;
var helperType = asm.GetType("DarvRelicPoolMod.DarvSettingsPersistence", throwOnError: true)!;
var method = helperType.GetMethod(
    "WriteAndVerify",
    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!;

var failures = new List<string>();

void Check(string name, bool condition)
{
    if (!condition)
    {
        failures.Add(name);
    }
}

object NewSettings() => Activator.CreateInstance(settingsType)!;
object Set(object target, string property, object value)
{
    settingsType.GetProperty(property)!.SetValue(target, value);
    return target;
}

Delegate SettingsReader(Func<object?> read)
{
    var funcType = typeof(Func<>).MakeGenericType(settingsType);
    var invoke = typeof(Func<object?>).GetMethod("Invoke")!;
    var body = Expression.Convert(
        Expression.Call(Expression.Constant(read), invoke),
        settingsType);
    return Expression.Lambda(funcType, body).Compile();
}

(object Status, Exception? Error) Invoke(
    object expected,
    Action write,
    object? readValue,
    bool readThrows,
    Action rollback)
{
    Func<object?> read = () =>
    {
        if (readThrows)
        {
            throw new InvalidOperationException("simulated read failure");
        }
        return readValue;
    };
    var args = new object?[] { expected, write, SettingsReader(read), rollback, null };
    var status = method.Invoke(null, args)!;
    return (status, (Exception?)args[4]);
}

// 成功路径：写入后回读与期望一致，不调用回滚。
{
    var expected = Set(NewSettings(), "SneckoFool", false);
    var actual = Set(NewSettings(), "SneckoFool", false);
    var rolledBack = false;
    var (status, error) = Invoke(expected, () => { }, actual, false, () => rolledBack = true);
    Check("success status", status.ToString() == "Success");
    Check("success no rollback", !rolledBack);
    Check("success no error", error is null);
}

// 回读为空：返回 ReadbackFailed，调用回滚。
{
    var expected = NewSettings();
    var rolledBack = false;
    var (status, error) = Invoke(expected, () => { }, null, false, () => rolledBack = true);
    Check("null status", status.ToString() == "ReadbackFailed");
    Check("null rollback", rolledBack);
    Check("null no error", error is null);
}

// 回读值不一致：返回 Mismatch，调用回滚。
{
    var expected = Set(NewSettings(), "SneckoFool", false);
    var actual = Set(NewSettings(), "SneckoFool", true);
    var rolledBack = false;
    var (status, error) = Invoke(expected, () => { }, actual, false, () => rolledBack = true);
    Check("mismatch status", status.ToString() == "Mismatch");
    Check("mismatch rollback", rolledBack);
    Check("mismatch no error", error is null);
}

// 回读抛异常：返回 Exception，调用回滚，并带回异常。
{
    var expected = NewSettings();
    var rolledBack = false;
    var (status, error) = Invoke(
        expected,
        () => { },
        NewSettings(),
        true,
        () => rolledBack = true);
    Check("read exception status", status.ToString() == "Exception");
    Check("read exception rollback", rolledBack);
    Check("read exception captured", error is InvalidOperationException);
}

// 写入抛异常：返回 Exception，调用回滚，并带回异常。
{
    var expected = NewSettings();
    var rolledBack = false;
    var (status, error) = Invoke(
        expected,
        () => throw new IOException("simulated write failure"),
        NewSettings(),
        false,
        () => rolledBack = true);
    Check("write exception status", status.ToString() == "Exception");
    Check("write exception rollback", rolledBack);
    Check("write exception captured", error is IOException);
}

// SAVE-02：回滚辅助必须把旧快照写回并复核，不能只回滚内存。
var restoreMethod = helperType.GetMethod(
    "TryRestoreSnapshot",
    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!;

(bool Ok, Exception? Error) InvokeRestore(
    object snapshot,
    Action write,
    object? readValue,
    bool readThrows)
{
    Func<object?> read = () =>
    {
        if (readThrows)
        {
            throw new InvalidOperationException("simulated rollback read failure");
        }
        return readValue;
    };
    var args = new object?[] { snapshot, write, SettingsReader(read), null };
    var ok = (bool)restoreMethod.Invoke(null, args)!;
    return (ok, (Exception?)args[3]);
}

// 回滚成功：写入旧快照，回读一致。
{
    var snapshot = Set(NewSettings(), "SneckoFool", false);
    var wrote = false;
    var (ok, error) = InvokeRestore(snapshot, () => wrote = true, snapshot, false);
    Check("rollback success", ok);
    Check("rollback success write", wrote);
    Check("rollback success no error", error is null);
}

// 回滚后仍为空：必须报告失败，不能静默。
{
    var snapshot = NewSettings();
    var (ok, error) = InvokeRestore(snapshot, () => { }, null, false);
    Check("rollback null fails", !ok);
    Check("rollback null error", error is InvalidOperationException);
}

// 回滚后字段不一致：必须报告失败。
{
    var snapshot = Set(NewSettings(), "SneckoFool", false);
    var actual = Set(NewSettings(), "SneckoFool", true);
    var (ok, error) = InvokeRestore(snapshot, () => { }, actual, false);
    Check("rollback mismatch fails", !ok);
    Check("rollback mismatch error", error is InvalidOperationException);
}

// 回滚写盘抛异常：必须报告失败。
{
    var snapshot = NewSettings();
    var (ok, error) = InvokeRestore(
        snapshot,
        () => throw new IOException("simulated rollback write failure"),
        snapshot,
        false);
    Check("rollback write exception fails", !ok);
    Check("rollback write exception captured", error is IOException);
}

// 回滚回读抛异常：必须报告失败。
{
    var snapshot = NewSettings();
    var (ok, error) = InvokeRestore(snapshot, () => { }, snapshot, true);
    Check("rollback read exception fails", !ok);
    Check("rollback read exception captured", error is InvalidOperationException);
}

// UI 接线：保存失败后的回滚必须调用辅助并写回 store。
{
    var repo = Directory.GetCurrentDirectory();
    while (!Directory.Exists(Path.Combine(repo, "9.SRC")))
    {
        repo = Directory.GetParent(repo)?.FullName
            ?? throw new InvalidOperationException("Cannot locate repository root.");
    }
    var ui = File.ReadAllText(Path.Combine(repo, "9.SRC", "DarvRelicPoolMod", "DarvSettingsUi.cs"));
    Check("UI calls disk rollback helper", ui.Contains("TryRestoreSnapshot("));
    Check("UI writes rollback through store", ui.Contains("store.Save(\"settings\")"));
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

Console.WriteLine("PASS: save verification success/null/mismatch/read-exception/write-exception paths; disk rollback helper and UI wiring");
return 0;
