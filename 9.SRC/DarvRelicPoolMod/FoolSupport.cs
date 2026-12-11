using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using MegaCrit.Sts2.Core.Debug;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop;

namespace DarvRelicPoolMod;

/// <summary>
/// 愚者集成接口由主程序集定义，愚者可选程序集实现。
/// 接口签名只使用 111/114 共有的游戏类型，因此主程序集加载时不会解析愚者类型。
/// </summary>
public interface IFoolIntegration
{
    void AddSlot3Relics(Player owner, List<RelicModel> pool);

    void AddAllPossibleRelics(List<RelicModel> pool);
}

/// <summary>
/// 单包体运行时装配：
/// 0.111.1 没有愚者类型，也不会自动加载 DarvRelicPoolMod.Fool.dll；
/// 游戏版本 &gt;= 0.115.0 且游戏 API 预检通过后，优先复用 extra_dlls 已加载的同一程序集，
/// 可选程序集预检通过并实例化集成接口后，才交给 RitsuLib 自动注册。
/// 主程序集不得静态引用愚者专属游戏类型，否则 0.111.1 会在类型加载阶段失败。
/// </summary>
internal static class FoolSupport
{
    private const string CompanionAssemblyName = "DarvRelicPoolMod.Fool.dll";
    private const string CompanionAssemblySimpleName = "DarvRelicPoolMod.Fool";
    private const string CompanionTypeName = "DarvRelicPoolMod.Fool.FoolIntegration";

    public static bool IsAvailable { get; private set; }

    public static IFoolIntegration? Integration { get; private set; }

    public static void Initialize(Assembly mainAssembly)
    {
        try
        {
            var gameVersion = ReleaseInfoManager.Instance.ReleaseInfo?.Version;
            if (!FoolVersionGate.IsAtLeastSupportedVersion(gameVersion))
            {
                Log.Info(
                    $"{ModEntry.ModId}: game {gameVersion ?? "<unknown>"} is below 0.115.0 or not parseable; " +
                    "Fool companion not loaded.");
                return;
            }

            var gameAssembly = typeof(Player).Assembly;
            if (!FoolGamePreflight.Validate(gameAssembly, out var gameError))
            {
                Log.Error(
                    $"{ModEntry.ModId}: Fool game API preflight failed; companion not loaded: {gameError}");
                return;
            }

            var context = AssemblyLoadContext.GetLoadContext(mainAssembly) ?? AssemblyLoadContext.Default;
            var companion = context.Assemblies.FirstOrDefault(assembly =>
                string.Equals(assembly.GetName().Name, CompanionAssemblySimpleName, StringComparison.Ordinal));

            if (companion == null)
            {
                var mainPath = mainAssembly.Location;
                if (string.IsNullOrWhiteSpace(mainPath))
                {
                    Log.Error($"{ModEntry.ModId}: main assembly has no location; Fool companion not loaded.");
                    return;
                }

                var companionPath = Path.Combine(Path.GetDirectoryName(mainPath)!, CompanionAssemblyName);
                if (!File.Exists(companionPath))
                {
                    Log.Error($"{ModEntry.ModId}: Fool companion missing at {companionPath}.");
                    return;
                }

                companion = context.LoadFromAssemblyPath(companionPath);
                if (!string.Equals(companion.GetName().Name, CompanionAssemblySimpleName, StringComparison.Ordinal))
                {
                    Log.Error(
                        $"{ModEntry.ModId}: Fool companion has unexpected assembly name {companion.GetName().Name}; " +
                        "not registered.");
                    return;
                }
            }
            else
            {
                Log.Info($"{ModEntry.ModId}: reusing companion assembly loaded from extra_dlls.");
            }

            if (!FoolCompanionPreflight.Validate(companion, out var companionError))
            {
                Log.Error(
                    $"{ModEntry.ModId}: Fool companion preflight failed; companion not registered: {companionError}");
                return;
            }

            var type = companion.GetType(CompanionTypeName, throwOnError: false);
            if (type == null || Activator.CreateInstance(type) is not IFoolIntegration integration)
            {
                Log.Error($"{ModEntry.ModId}: Fool companion has no usable integration type; not registered.");
                return;
            }

            ModTypeDiscoveryHub.RegisterModAssembly(ModEntry.ModId, companion);
            Integration = integration;
            IsAvailable = true;
            Log.Info(
                $"{ModEntry.ModId}: Fool companion loaded and preflight passed (game {gameVersion}); " +
                $"assembly={companion.Location}.");
        }
        catch (Exception e)
        {
            Integration = null;
            IsAvailable = false;
            Log.Error($"{ModEntry.ModId}: Fool companion load failed; Fool content disabled: {e}");
        }
    }
}
