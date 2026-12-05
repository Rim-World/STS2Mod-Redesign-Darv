using System.Text.Json;
using STS2RitsuLib.Utils;
using STS2RitsuLib.Utils.Persistence;
using STS2RitsuLib.Utils.Persistence.Context;

namespace DarvRelicPoolMod;

internal enum SettingsSaveStatus
{
    Success,
    ReadbackFailed,
    Mismatch,
    Exception,
}

/// <summary>
/// 设置落盘验证：保存后从实际 Godot 用户路径回读 JSON，并与期望的 13 个布尔项逐项比较。
/// RitsuLib 的 ModDataStore.Save 返回 void，必须自己确认写入结果。
/// </summary>
internal static class DarvSettingsPersistence
{
    private const string FileName = "settings.json";

    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    internal static string FilePath => ProfileManager.GetFilePath(
        FileName,
        SaveScope.Global,
        StorageContext.Empty,
        ModEntry.ModId);

    /// <summary>执行写入、回读、比较；失败时调用 rollback，并报告失败类型。</summary>
    internal static SettingsSaveStatus WriteAndVerify(
        DarvSettings expected,
        Action write,
        Func<DarvSettings?> readBack,
        Action rollback,
        out Exception? error)
    {
        error = null;

        try
        {
            write();
        }
        catch (Exception e)
        {
            error = e;
            TryRollback(rollback);
            return SettingsSaveStatus.Exception;
        }

        DarvSettings? actual;
        try
        {
            actual = readBack();
        }
        catch (Exception e)
        {
            error = e;
            TryRollback(rollback);
            return SettingsSaveStatus.Exception;
        }

        if (actual is null)
        {
            TryRollback(rollback);
            return SettingsSaveStatus.ReadbackFailed;
        }

        if (!Matches(expected, actual))
        {
            TryRollback(rollback);
            return SettingsSaveStatus.Mismatch;
        }

        return SettingsSaveStatus.Success;
    }

    private static void TryRollback(Action rollback)
    {
        try
        {
            rollback();
        }
        catch
        {
            // 回滚失败由调用方的 RestoreSettings 记录；这里只保证返回失败状态。
        }
    }

    /// <summary>回滚时把旧快照写回磁盘并复核；返回 false 时 error 说明失败原因。</summary>
    internal static bool TryRestoreSnapshot(
        DarvSettings snapshot,
        Action write,
        Func<DarvSettings?> readBack,
        out Exception? error)
    {
        error = null;

        try
        {
            write();
        }
        catch (Exception e)
        {
            error = e;
            return false;
        }

        try
        {
            var actual = readBack();
            if (actual is null)
            {
                error = new InvalidOperationException("rollback read-back returned null");
                return false;
            }

            if (!Matches(snapshot, actual))
            {
                error = new InvalidOperationException("rollback read-back differs from snapshot");
                return false;
            }

            return true;
        }
        catch (Exception e)
        {
            error = e;
            return false;
        }
    }

    internal static DarvSettings Clone(DarvSettings source)
    {
        return JsonSerializer.Deserialize<DarvSettings>(
            JsonSerializer.Serialize(source),
            ReadOptions) ?? new DarvSettings();
    }

    internal static DarvSettings? ReadFromDisk()
    {
        var result = FileOperations.ReadText(FilePath);
        if (!result.Success || string.IsNullOrWhiteSpace(result.Content))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<DarvSettings>(result.Content, ReadOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static void Copy(DarvSettings source, DarvSettings target)
    {
        target.IroncladEnabled = source.IroncladEnabled;
        target.SilentEnabled = source.SilentEnabled;
        target.DefectEnabled = source.DefectEnabled;
        target.RegentEnabled = source.RegentEnabled;
        target.NecrobinderEnabled = source.NecrobinderEnabled;
        target.FoolEnabled = source.FoolEnabled;
        target.SwapMarkOfPainNuclearBattery = source.SwapMarkOfPainNuclearBattery;
        target.SneckoIronclad = source.SneckoIronclad;
        target.SneckoSilent = source.SneckoSilent;
        target.SneckoDefect = source.SneckoDefect;
        target.SneckoRegent = source.SneckoRegent;
        target.SneckoNecrobinder = source.SneckoNecrobinder;
        target.SneckoFool = source.SneckoFool;
    }

    internal static bool Matches(DarvSettings expected, DarvSettings actual)
    {
        return expected.IroncladEnabled == actual.IroncladEnabled
            && expected.SilentEnabled == actual.SilentEnabled
            && expected.DefectEnabled == actual.DefectEnabled
            && expected.RegentEnabled == actual.RegentEnabled
            && expected.NecrobinderEnabled == actual.NecrobinderEnabled
            && expected.FoolEnabled == actual.FoolEnabled
            && expected.SwapMarkOfPainNuclearBattery == actual.SwapMarkOfPainNuclearBattery
            && expected.SneckoIronclad == actual.SneckoIronclad
            && expected.SneckoSilent == actual.SneckoSilent
            && expected.SneckoDefect == actual.SneckoDefect
            && expected.SneckoRegent == actual.SneckoRegent
            && expected.SneckoNecrobinder == actual.SneckoNecrobinder
            && expected.SneckoFool == actual.SneckoFool;
    }
}
