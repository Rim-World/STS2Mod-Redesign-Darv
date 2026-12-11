using DarvRelicPoolMod;

using System.Reflection;
using System.Runtime.Loader;

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

foreach (var (version, expected) in new (string? Version, bool Expected)[]
{
    ("v0.115.0", true),
    ("0.115.0", true),
    ("0.115.0-beta", true),
    ("v0.116.0", true),
    ("1.0.0", true),
    ("0.115", true),
    ("0.114.9", false),
    ("0.114.0", false),
    ("0.111.1", false),
    ("0.113.0", false),
    ("0.115.0.1", false),
    (null, false),
    ("", false),
    ("not-a-version", false),
})
{
    Assert(
        FoolVersionGate.IsAtLeastSupportedVersion(version) == expected,
        $"version gate mismatch for {version ?? "<null>"}: expected {expected}");
}

Console.WriteLine("version gate: PASS");

if (args.Length == 0)
{
    Console.WriteLine("game preflight: SKIP (no sts2.dll path)");
    return;
}

var gamePath = Path.GetFullPath(args[0]);
var expectedPreflight = args.Length < 2 || !string.Equals(args[1], "fail", StringComparison.OrdinalIgnoreCase);
var gameDirectory = Path.GetDirectoryName(gamePath)!;
var fallbackDirectory = args.Length > 2 ? Path.GetFullPath(args[2]) : null;
var extraDirectories = args.Skip(3).Select(Path.GetFullPath).ToArray();
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    foreach (var directory in new[] { gameDirectory, fallbackDirectory }.Concat(extraDirectories))
    {
        if (directory == null)
        {
            continue;
        }

        var candidate = Path.Combine(directory, name.Name + ".dll");
        if (File.Exists(candidate))
        {
            return context.LoadFromAssemblyPath(candidate);
        }
    }

    return null;
};

var gameAssembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(gamePath);
var passed = FoolGamePreflight.Validate(gameAssembly, out var error);
Console.WriteLine($"game preflight ({gameAssembly.GetName().Name}): {(passed ? "PASS" : "FAIL")}");
if (!string.IsNullOrWhiteSpace(error))
{
    Console.WriteLine(error);
}

Assert(passed == expectedPreflight, $"game preflight expected {expectedPreflight}, got {passed}");

if (args.Length >= 5)
{
    var mainPath = Path.GetFullPath(args[3]);
    var foolPath = Path.GetFullPath(args[4]);
    var mainAssembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(mainPath);
    var foolAssembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(foolPath);
    var preflightType = mainAssembly.GetType("DarvRelicPoolMod.FoolCompanionPreflight", throwOnError: true)!;
    var validate = preflightType.GetMethod("Validate", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("FoolCompanionPreflight.Validate not found");
    var invokeArgs = new object?[] { foolAssembly, null };
    var companionPassed = (bool)validate.Invoke(null, invokeArgs)!;
    var companionError = (string?)invokeArgs[1];
    Console.WriteLine($"companion preflight: {(companionPassed ? "PASS" : "FAIL")}");
    if (!string.IsNullOrWhiteSpace(companionError))
    {
        Console.WriteLine(companionError);
    }

    Assert(companionPassed, "companion preflight failed");
}
