namespace DarvRelicPoolMod;

/// <summary>
/// 必选玩法补丁的统一开关。
/// 组内任一补丁未应用时置为 false；选项生成、全部可能选项、袖剑加伤与设置页都读取本开关，
/// 避免只启用一半玩法。图鉴外观属于可选组，不受本开关影响。
/// </summary>
public static class CustomBehaviorGate
{
    public static bool Enabled { get; internal set; } = true;

    internal static void Disable()
    {
        Enabled = false;
    }
}
