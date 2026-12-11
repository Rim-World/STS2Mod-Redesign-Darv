using Godot;
using MegaCrit.Sts2.Core.Nodes;
using STS2RitsuLib;
using STS2RitsuLib.Data;
using STS2RitsuLib.Settings;
using STS2RitsuLib.Utils;
using STS2RitsuLib.Utils.Persistence;

namespace DarvRelicPoolMod;

/// <summary>
/// 设置页（ritsulib ModSettings）：5 个基础职业开关 + 0.115.0 及以上愚者开关 + 交换开关 + 蛇眼按钮行 + 联机说明 + 保存并退出。
/// 文案经 I18N（14 种语言）按游戏语言自动切换。
/// 保存语义（用户设计）：**只有点击"保存并退出"才落盘；未保存的改动不生效、不保留**——
/// 开关改动仅暂存（DeferredSaveBinding._pending），达弗选项始终按磁盘值生成；
/// 退出设置界面（SettingsPendingResetPatcher）丢弃未保存改动，重进显示修改前状态。
/// 蛇眼开关：五个基础职业按钮并排一行；0.115.0 及以上加载愚者程序集并通过预检后追加第六个按钮。
/// （AddCustom + HBoxContainer + ModSettingsToggleControl，官方开关样式）。
/// </summary>
public static class DarvSettingsUi
{
    private static I18N _i18n = null!;
    private static DeferredSaveBinding? _ironcladBinding;
    private static DeferredSaveBinding? _silentBinding;
    private static DeferredSaveBinding? _defectBinding;
    private static DeferredSaveBinding? _regentBinding;
    private static DeferredSaveBinding? _necrobinderBinding;
    private static DeferredSaveBinding? _foolBinding;
    private static DeferredSaveBinding? _swapBinding;
    private static DeferredSaveBinding? _sneckoIroncladBinding;
    private static DeferredSaveBinding? _sneckoSilentBinding;
    private static DeferredSaveBinding? _sneckoDefectBinding;
    private static DeferredSaveBinding? _sneckoRegentBinding;
    private static DeferredSaveBinding? _sneckoNecrobinderBinding;
    private static DeferredSaveBinding? _sneckoFoolBinding;

    /// <summary>
    /// 已构建的蛇眼行。每次 BuildSneckoRow 创建一个独立对象，行对象自己持有 Label、
    /// Toggle 与 Binding；不再用静态控件列表跨页面缓存共享引用。
    /// ritsulib 自定义条目（AddCustom）不注册刷新回调，打开页面或语言变更时由
    /// SettingsVisualRefreshPatcher 调用 RefreshSneckoRows。
    /// </summary>
    private static readonly List<SneckoRow> _sneckoRows = [];

    private sealed class SneckoRow(
        Control root,
        string[] names,
        Label[] labels,
        (ModSettingsToggleControl Toggle, DeferredSaveBinding Binding)[] toggles)
    {
        public bool IsAlive()
        {
            return root != null && GodotObject.IsInstanceValid(root);
        }

        public void Refresh()
        {
            if (!IsAlive())
            {
                return;
            }

            for (var i = 0; i < labels.Length; i++)
            {
                if (GodotObject.IsInstanceValid(labels[i]))
                {
                    labels[i].Text = CharacterName(names[i]);
                }
            }

            foreach (var (toggle, binding) in toggles)
            {
                if (GodotObject.IsInstanceValid(toggle))
                {
                    toggle.SetValue(binding.Read());
                }
            }
        }
    }

    public static void Register()
    {
        _i18n = RitsuLibFramework.CreateModLocalization(
            ModEntry.ModId,
            "settings",
            pckFolders: ["res://DarvRelicPoolMod/localization/settings"]);

        if (!ModEntry.CustomBehaviorEnabled)
        {
            RegisterDisabledPage();
            return;
        }

        _ironcladBinding = new DeferredSaveBinding(true, s => s.IroncladEnabled, (s, v) => s.IroncladEnabled = v);
        _silentBinding = new DeferredSaveBinding(true, s => s.SilentEnabled, (s, v) => s.SilentEnabled = v);
        _defectBinding = new DeferredSaveBinding(true, s => s.DefectEnabled, (s, v) => s.DefectEnabled = v);
        _regentBinding = new DeferredSaveBinding(true, s => s.RegentEnabled, (s, v) => s.RegentEnabled = v);
        _necrobinderBinding = new DeferredSaveBinding(true, s => s.NecrobinderEnabled, (s, v) => s.NecrobinderEnabled = v);
        _foolBinding = new DeferredSaveBinding(true, s => s.FoolEnabled, (s, v) => s.FoolEnabled = v);
        _swapBinding = new DeferredSaveBinding(false, s => s.SwapMarkOfPainNuclearBattery, (s, v) => s.SwapMarkOfPainNuclearBattery = v);
        _sneckoIroncladBinding = new DeferredSaveBinding(true, s => s.SneckoIronclad, (s, v) => s.SneckoIronclad = v);
        _sneckoSilentBinding = new DeferredSaveBinding(true, s => s.SneckoSilent, (s, v) => s.SneckoSilent = v);
        _sneckoDefectBinding = new DeferredSaveBinding(true, s => s.SneckoDefect, (s, v) => s.SneckoDefect = v);
        _sneckoRegentBinding = new DeferredSaveBinding(true, s => s.SneckoRegent, (s, v) => s.SneckoRegent = v);
        _sneckoNecrobinderBinding = new DeferredSaveBinding(true, s => s.SneckoNecrobinder, (s, v) => s.SneckoNecrobinder = v);
        _sneckoFoolBinding = new DeferredSaveBinding(true, s => s.SneckoFool, (s, v) => s.SneckoFool = v);

        RitsuLibFramework.RegisterModSettings(ModEntry.ModId, page => page
            .WithTitle(T("page.title"))
            .WithModDisplayName(T("page.title"))
            .AddSection("top", section => section
                .WithTitle(T("section.top.title"))
                .AddParagraph("topNotice", T(FoolSupport.IsAvailable
                    ? "section.top.notice.fool"
                    : "section.top.notice")))
            .AddSection("per_character", section =>
            {
                section.WithTitle(T("section.perCharacter.title"))
                    .WithDescription(T("section.perCharacter.description"))
                    .AddToggle("ironclad", T("toggle.ironclad.label"), _ironcladBinding!, T("toggle.ironclad.description"))
                    .AddToggle("silent", T("toggle.silent.label"), _silentBinding!, T("toggle.silent.description"))
                    .AddToggle("defect", T("toggle.defect.label"), _defectBinding!, T("toggle.defect.description"))
                    .AddToggle("regent", T("toggle.regent.label"), _regentBinding!, T("toggle.regent.description"))
                    .AddToggle("necrobinder", T("toggle.necrobinder.label"), _necrobinderBinding!, T("toggle.necrobinder.description"));

                if (FoolSupport.IsAvailable)
                {
                    section.AddToggle("fool", T("toggle.fool.label"), _foolBinding!, T("toggle.fool.description"));
                }
            })
            .AddSection("snecko", section => section
                .WithTitle(T("section.snecko.title"))
                .WithDescription(T("section.snecko.description"))
                .AddCustom("sneckoRow", T("section.snecko.title"), BuildSneckoRow))
            .AddSection("swap", section => section
                .WithTitle(T("section.swap.title"))
                .AddToggle("swapPainInserter", T("toggle.swap.label"), _swapBinding!, T("toggle.swap.description")))
            .AddSection("multiplayer", section => section
                .WithTitle(T("section.multiplayer.title"))
                .AddParagraph("multiplayerNotice", T("section.multiplayer.notice")))
            .AddSection("save", section => section
                .WithTitle(T("section.save.title"))
                .AddParagraph("saveNotice", T("section.save.notice"))
                .AddButton("saveAndQuit", T("button.saveAndQuit.label"), T("button.saveAndQuit.text"),
                    SaveAndQuit,
                    description: T("button.saveAndQuit.description"))));
    }

    /// <summary>
    /// 必选补丁失败时的只读页面：只显示禁用说明，不创建任何开关、保存按钮或暂存绑定。
    /// </summary>
    private static void RegisterDisabledPage()
    {
        RitsuLibFramework.RegisterModSettings(ModEntry.ModId, page => page
            .WithTitle(T("page.title"))
            .WithModDisplayName(T("page.title"))
            .AddSection("disabled", section => section
                .WithTitle(T("section.top.title"))
                .AddParagraph("disabledNotice", T("section.disabled.notice"))));
    }

    /// <summary>
    /// 蛇眼按钮行（两行结构）：第一行职业名文本（与下方按钮列对齐），
    /// 第二行官方开关控件（设置页其余开关同款：关闭深墨绿 / 开启荧光绿，双色与 On/Off 文字均为官方样式）。
    /// 0.115.0 及以上通过预检后显示六个开关（含愚者），0.111.1 显示五个。
    /// 开关状态 = binding.Read()（暂存 ?? 磁盘）；点击仅暂存（Write），不落盘；
    /// 退出设置界面后暂存被清（SettingsPendingResetPatcher → ResetPendingBindings），
    /// 重进时 SettingsVisualRefreshPatcher 在页面刷新后同步视觉，显示修改前状态。
    /// </summary>
    private static Control BuildSneckoRow(IModSettingsUiActionHost host)
    {
        List<string> names = ["ironclad", "silent", "defect", "regent", "necrobinder"];
        List<DeferredSaveBinding> bindings =
        [
            _sneckoIroncladBinding!,
            _sneckoSilentBinding!,
            _sneckoDefectBinding!,
            _sneckoRegentBinding!,
            _sneckoNecrobinderBinding!,
        ];
        if (FoolSupport.IsAvailable)
        {
            names.Add("fool");
            bindings.Add(_sneckoFoolBinding!);
        }

        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        column.AddThemeConstantOverride("separation", 4);

        // 第一行：职业名（每个与下方开关等宽对齐，水平居中）
        var labelRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        labelRow.AddThemeConstantOverride("separation", 8);
        var labels = new Label[names.Count];
        for (var i = 0; i < names.Count; i++)
        {
            var label = new Label
            {
                Text = CharacterName(names[i]),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            labels[i] = label;
            labelRow.AddChild(label);
        }
        column.AddChild(labelRow);

        // 第二行：五个官方开关（双色由 ritsulib 主题管理）
        var buttonRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        buttonRow.AddThemeConstantOverride("separation", 8);

        var toggles = new (ModSettingsToggleControl Toggle, DeferredSaveBinding Binding)[bindings.Count];
        for (var i = 0; i < bindings.Count; i++)
        {
            var binding = bindings[i];
            var toggle = new ModSettingsToggleControl(binding.Read(), on => OnSneckoToggleChanged(host, binding, on))
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(0f, 44f),
            };
            buttonRow.AddChild(toggle);
            toggles[i] = (toggle, binding);
        }

        column.AddChild(buttonRow);
        _sneckoRows.RemoveAll(row => !row.IsAlive());
        _sneckoRows.Add(new SneckoRow(column, names.ToArray(), labels, toggles));
        return column;
    }

    /// <summary>官方开关点击回调（控件内部已翻转并切换双色视觉）：仅写入暂存（不落盘、不影响当前局），并标记脏。</summary>
    private static void OnSneckoToggleChanged(IModSettingsUiActionHost host, DeferredSaveBinding binding, bool on)
    {
        binding.Write(on);
        host.MarkDirty(binding);
    }

    /// <summary>
    /// 刷新所有仍存活的蛇眼行：职业名按当前语言重设，开关按 Read() 重设。
    /// 由 SettingsVisualRefreshPatcher 在设置子菜单打开后、或语言变更后调用。
    /// AddCustom 条目不在 ritsulib 的常规刷新回调内，因此不能依赖页面帧刷新。
    /// </summary>
    public static void RefreshSneckoRows()
    {
        _sneckoRows.RemoveAll(row => !row.IsAlive());
        foreach (var row in _sneckoRows)
        {
            row.Refresh();
        }
    }

    /// <summary>
    /// 清空全部开关的本会话暂存值（SettingsPendingResetPatcher 在设置界面打开/关闭时调用）。
    /// 只清暂存，不操作任何 Godot 控件；视觉同步由 SettingsVisualRefreshPatcher 在
    /// OnSubmenuOpened 的 UI 刷新之后执行，避免操作已释放节点。
    /// 之后 UI 刷新回调 Read() 返回磁盘值 → 未保存的改动不再显示
    /// （重进显示修改前状态，与 ritsulib 默认开关行为一致）。
    /// </summary>
    public static void ResetPendingBindings()
    {
        _ironcladBinding?.ClearPending();
        _silentBinding?.ClearPending();
        _defectBinding?.ClearPending();
        _regentBinding?.ClearPending();
        _necrobinderBinding?.ClearPending();
        _foolBinding?.ClearPending();
        _swapBinding?.ClearPending();
        _sneckoIroncladBinding?.ClearPending();
        _sneckoSilentBinding?.ClearPending();
        _sneckoDefectBinding?.ClearPending();
        _sneckoRegentBinding?.ClearPending();
        _sneckoNecrobinderBinding?.ClearPending();
        _sneckoFoolBinding?.ClearPending();
    }

    /// <summary>
    /// 唯一落盘途径：以磁盘值为基础、用各绑定本会话暂存改动（PendingValue）覆盖后保存，然后退出游戏。
    /// RitsuLib 的 Save 返回 void，失败不抛异常；保存后必须从实际路径回读并比较全部 13 个字段。
    /// </summary>
    private static void SaveAndQuit()
    {
        try
        {
            if (!TrySaveSettings())
            {
                return;
            }

            DarvSettings.ReloadCurrent();
            ResetPendingBindings();

            MegaCrit.Sts2.Core.Logging.Log.Info($"{ModEntry.ModId}: settings saved and game quitting.");
            NGame.Instance.Quit();
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: failed to save settings: {e}");
        }
    }

    /// <summary>保存并验证；失败时回滚 store 内存对象，保留 UI 暂存值，不退出。</summary>
    private static bool TrySaveSettings()
    {
        var store = RitsuLibFramework.GetDataStore(ModEntry.ModId);
        DarvSettings snapshot;
        DarvSettings expected;
        try
        {
            snapshot = DarvSettingsPersistence.Clone(store.Get<DarvSettings>("settings"));
            expected = DarvSettingsPersistence.Clone(snapshot);
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: failed to snapshot settings: {e}");
            return false;
        }

        ApplyPendingValues(expected);

        var status = DarvSettingsPersistence.WriteAndVerify(
            expected,
            () =>
            {
                store.Modify<DarvSettings>("settings", s => DarvSettingsPersistence.Copy(expected, s));
                store.Save("settings");
            },
            DarvSettingsPersistence.ReadFromDisk,
            () => RestoreSettings(store, snapshot),
            out var error);

        switch (status)
        {
            case SettingsSaveStatus.Success:
                return true;
            case SettingsSaveStatus.ReadbackFailed:
                MegaCrit.Sts2.Core.Logging.Log.Error(
                    $"{ModEntry.ModId}: settings save verification failed: cannot read back {DarvSettingsPersistence.FilePath}");
                return false;
            case SettingsSaveStatus.Mismatch:
                MegaCrit.Sts2.Core.Logging.Log.Error(
                    $"{ModEntry.ModId}: settings save verification failed: disk values differ from expected; pending values kept.");
                return false;
            default:
                MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: failed to save settings: {error}");
                return false;
        }
    }

    private static void RestoreSettings(ModDataStore store, DarvSettings snapshot)
    {
        try
        {
            store.Modify<DarvSettings>("settings", s => DarvSettingsPersistence.Copy(snapshot, s));
            if (!DarvSettingsPersistence.TryRestoreSnapshot(
                    snapshot,
                    () => store.Save("settings"),
                    DarvSettingsPersistence.ReadFromDisk,
                    out var rollbackError))
            {
                MegaCrit.Sts2.Core.Logging.Log.Error(
                    $"{ModEntry.ModId}: settings rollback disk verification failed: {rollbackError}");
            }
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: failed to roll back settings: {e}");
        }
    }

    private static void ApplyPendingValues(DarvSettings s)
    {
        if (_ironcladBinding!.PendingValue is bool v) s.IroncladEnabled = v;
        if (_silentBinding!.PendingValue is bool v2) s.SilentEnabled = v2;
        if (_defectBinding!.PendingValue is bool v3) s.DefectEnabled = v3;
        if (_regentBinding!.PendingValue is bool v4) s.RegentEnabled = v4;
        if (_necrobinderBinding!.PendingValue is bool v5) s.NecrobinderEnabled = v5;
        if (_foolBinding!.PendingValue is bool v6) s.FoolEnabled = v6;
        if (_swapBinding!.PendingValue is bool v7) s.SwapMarkOfPainNuclearBattery = v7;
        if (_sneckoIroncladBinding!.PendingValue is bool v8) s.SneckoIronclad = v8;
        if (_sneckoSilentBinding!.PendingValue is bool v9) s.SneckoSilent = v9;
        if (_sneckoDefectBinding!.PendingValue is bool v10) s.SneckoDefect = v10;
        if (_sneckoRegentBinding!.PendingValue is bool v11) s.SneckoRegent = v11;
        if (_sneckoNecrobinderBinding!.PendingValue is bool v12) s.SneckoNecrobinder = v12;
        if (_sneckoFoolBinding!.PendingValue is bool v13) s.SneckoFool = v13;
    }

    private static string CharacterName(string name)
    {
        return _i18n == null ? name : _i18n.Get("character." + name, name);
    }

    private static ModSettingsText T(string key)
    {
        return ModSettingsText.I18N(_i18n, key, key);
    }
}
