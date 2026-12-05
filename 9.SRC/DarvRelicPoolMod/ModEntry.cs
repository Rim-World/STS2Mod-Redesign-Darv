using System.Reflection;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Core;

namespace DarvRelicPoolMod;

/// <summary>
/// Mod 入口：注册程序集、注册设置数据、注册设置页、应用达弗选项 patch。
/// 生效语义（用户设计）：无快照；只有点击"保存并退出"才落盘生效；
/// 未保存的改动仅 UI 暂存，不生效、退出设置界面即丢弃（SettingsPendingResetPatcher）。
/// </summary>
[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "DarvRelicPoolMod";

    /// <summary>必选玩法补丁是否全部启用。设置页与四个玩法入口读取同一值。</summary>
    public static bool CustomBehaviorEnabled => CustomBehaviorGate.Enabled;

    public static void Initialize()
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);
            FoolSupport.Initialize(assembly);

            // 设置数据存储（设置页与运行期读取共用）
            using (RitsuLibFramework.BeginModDataRegistration(ModId))
            {
                RitsuLibFramework.GetDataStore(ModId).Register(
                    key: "settings",
                    fileName: "settings.json",
                    scope: STS2RitsuLib.Utils.Persistence.SaveScope.Global,
                    defaultFactory: () => new DarvSettings(),
                    autoCreateIfMissing: true);
            }

            // 启动期一次性读取设置，之后补丁只读静态缓存（避开 0.113 的 MonoMod JIT 钩子问题）
            DarvSettings.ReloadCurrent();

            // 先应用必选补丁，再注册设置页：失败时设置页只显示禁用说明，不提供可操作开关。
            ApplyRequiredPatches();

            // 设置页（含多语言、保存并退出、联机说明）
            try
            {
                DarvSettingsUi.Register();
            }
            catch (Exception e)
            {
                DisableCustomBehavior();
                Log.Error($"{ModId}: settings page registration failed; custom behavior disabled: {e}");
            }

            // 图鉴外观 + 设置暂存清理 + 先古图标渲染层翻转/事件/hover（可选：失败不影响玩法）
            ApplyCosmeticPatches();

            Log.Info($"{ModId}: initialized.");
        }
        catch (Exception e)
        {
            Log.Error($"{ModId}: failed to initialize: {e}");
        }
    }

    private static void ApplyRequiredPatches()
    {
        try
        {
            var patcher = RitsuLibFramework.CreatePatcher(ModId, "darv");
            patcher.RegisterPatch<Patches.DarvOptionsPatcher>();
            patcher.RegisterPatch<Patches.DarvAllPossibleOptionsPatcher>();
            patcher.RegisterPatch<Patches.WristBladeCompatPatcher>();
            var applied = RitsuLibFramework.ApplyRequiredPatcher(patcher, DisableCustomBehavior);
            if (applied && patcher.AppliedPatchCount != patcher.RegisteredPatchCount)
            {
                DisableCustomBehavior();
                Log.Error(
                    $"{ModId}: required patch targets incomplete ({patcher.AppliedPatchCount}/{patcher.RegisteredPatchCount}); custom behavior disabled.");
            }
        }
        catch (Exception e)
        {
            DisableCustomBehavior();
            Log.Error($"{ModId}: required Darv patcher setup failed; custom behavior disabled: {e}");
        }
    }

    private static void ApplyCosmeticPatches()
    {
        try
        {
            var cosmeticPatcher = RitsuLibFramework.CreatePatcher(ModId, "darv_cosmetic");
            cosmeticPatcher.RegisterPatch<Patches.RelicCollectionOutlinePatcher>();
            cosmeticPatcher.RegisterPatch<Patches.SettingsPendingResetPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.SettingsVisualRefreshPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicMirrorPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NEventOptionIconPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicAcquiredPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicInventoryHoverPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicBasicHoverPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicInventoryUnfocusPatcher>();
            cosmeticPatcher.RegisterPatch<Patches.NRelicBasicUnfocusPatcher>();
            cosmeticPatcher.PatchAll();
        }
        catch (Exception e)
        {
            Log.Error($"{ModId}: optional cosmetic patches failed; gameplay remains available: {e}");
        }
    }

    private static void DisableCustomBehavior()
    {
        CustomBehaviorGate.Disable();
        Log.Error($"{ModId}: required Darv patches failed to apply; disabling custom gameplay behavior.");
    }
}
