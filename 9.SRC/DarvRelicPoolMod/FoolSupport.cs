namespace DarvRelicPoolMod;

/// <summary>
/// 愚者（The Fool）只在 0.113 及之后的游戏版本存在。
/// 107/111 构建不定义 STS2_FOOL，因此不会编译愚者专属内容；
/// 113/114 构建定义 STS2_FOOL，设置页显示愚者开关。
/// </summary>
internal static class FoolSupport
{
#if STS2_FOOL
    public const bool IsAvailable = true;
#else
    public const bool IsAvailable = false;
#endif
}
