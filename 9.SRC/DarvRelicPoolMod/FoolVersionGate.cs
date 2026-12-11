namespace DarvRelicPoolMod;

/// <summary>
/// 愚者可选程序集的版本门：只接受数字版本 &gt;= 0.115.0。
/// 预发布后缀（-beta/+build）不参与比较；0.115.0-beta 仍视为 0.115.0。
/// </summary>
internal static class FoolVersionGate
{
    private const int MinimumMajor = 0;
    private const int MinimumMinor = 115;
    private const int MinimumPatch = 0;

    public static bool IsAtLeastSupportedVersion(string? rawVersion)
    {
        return TryParse(rawVersion, out var major, out var minor, out var patch)
            && Compare(major, minor, patch, MinimumMajor, MinimumMinor, MinimumPatch) >= 0;
    }

    private static bool TryParse(string? rawVersion, out int major, out int minor, out int patch)
    {
        major = 0;
        minor = 0;
        patch = 0;

        if (string.IsNullOrWhiteSpace(rawVersion))
        {
            return false;
        }

        var span = rawVersion.AsSpan().Trim();
        if (span.Length > 0 && (span[0] == 'v' || span[0] == 'V'))
        {
            span = span[1..];
        }

        var suffix = span.IndexOfAny('-', '+');
        if (suffix >= 0)
        {
            span = span[..suffix];
        }

        var parts = span.ToString().Split('.');
        if (parts.Length is < 2 or > 3)
        {
            return false;
        }

        if (!int.TryParse(parts[0], out major)
            || !int.TryParse(parts[1], out minor)
            || major < 0
            || minor < 0)
        {
            return false;
        }

        if (parts.Length == 3
            && (!int.TryParse(parts[2], out patch) || patch < 0))
        {
            return false;
        }

        return true;
    }

    private static int Compare(
        int major,
        int minor,
        int patch,
        int otherMajor,
        int otherMinor,
        int otherPatch)
    {
        var result = major.CompareTo(otherMajor);
        if (result != 0)
        {
            return result;
        }

        result = minor.CompareTo(otherMinor);
        return result != 0 ? result : patch.CompareTo(otherPatch);
    }
}
