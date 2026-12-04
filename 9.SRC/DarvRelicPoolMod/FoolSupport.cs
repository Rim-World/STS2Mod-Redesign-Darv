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
/// 111.1 没有愚者类型，主程序集不加载 DarvRelicPoolMod.Fool.dll；
/// 0.114.x 且检测到 ImpaledPower 后，从同目录加载可选程序集并交给 RitsuLib 自动注册。
/// 主程序集不得静态引用愚者专属游戏类型，否则 111.1 会在类型加载阶段失败。
/// </summary>
internal static class FoolSupport
{
    private const string CompanionAssemblyName = "DarvRelicPoolMod.Fool.dll";
    private const string CompanionTypeName = "DarvRelicPoolMod.Fool.FoolIntegration";
    private const string FoolMarkerTypeName = "MegaCrit.Sts2.Core.Models.Powers.ImpaledPower";
    private const string FoolVersionPrefix = "0.114.";

    public static bool IsAvailable { get; private set; }

    public static IFoolIntegration? Integration { get; private set; }

    public static void Initialize(Assembly mainAssembly)
    {
        try
        {
            var gameVersion = ReleaseInfoManager.Instance.ReleaseInfo?.Version;
            var normalizedVersion = gameVersion?.TrimStart('v', 'V');
            if (!string.IsNullOrWhiteSpace(normalizedVersion)
                && !normalizedVersion.StartsWith(FoolVersionPrefix, StringComparison.Ordinal))
            {
                Log.Info($"{ModEntry.ModId}: game {gameVersion} is not 0.114; companion assembly not loaded.");
                return;
            }

            var gameAssembly = typeof(Player).Assembly;
            if (gameAssembly.GetType(FoolMarkerTypeName, throwOnError: false) == null)
            {
                Log.Info($"{ModEntry.ModId}: Fool types not present; companion assembly not loaded.");
                return;
            }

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

            var context = AssemblyLoadContext.GetLoadContext(mainAssembly) ?? AssemblyLoadContext.Default;
            var companion = context.LoadFromAssemblyPath(companionPath);
            ModTypeDiscoveryHub.RegisterModAssembly(ModEntry.ModId, companion);

            var type = companion.GetType(CompanionTypeName, throwOnError: false);
            if (type == null || Activator.CreateInstance(type) is not IFoolIntegration integration)
            {
                Log.Error($"{ModEntry.ModId}: Fool companion has no usable integration type.");
                return;
            }

            Integration = integration;
            IsAvailable = true;
            Log.Info($"{ModEntry.ModId}: Fool companion loaded from {companionPath}.");
        }
        catch (Exception e)
        {
            Integration = null;
            IsAvailable = false;
            Log.Error($"{ModEntry.ModId}: Fool companion load failed; Fool content disabled: {e}");
        }
    }
}
