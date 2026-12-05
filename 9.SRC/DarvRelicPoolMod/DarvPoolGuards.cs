namespace DarvRelicPoolMod;

/// <summary>
/// 选项池的可测试纯逻辑。这里不引用游戏模型，避免测试启动 Godot。
/// </summary>
internal static class DarvPoolGuards
{
    /// <summary>
    /// 原版达弗在“清空起始牌组”修饰下剔除潘多拉魔盒。
    /// 自定义池只补这一条；幕数限制仍按用户设计保留。
    /// </summary>
    internal static void RemovePandora<T>(List<T> target, Func<T, bool> isPandora, bool clearsPlayerDeck)
    {
        if (clearsPlayerDeck)
        {
            target.RemoveAll(item => isPandora(item));
        }
    }

    /// <summary>
    /// 追加器失败时回滚它已经写入的条目，保住调用方原有清单。
    /// 返回 false 并把异常交给调用方记录。
    /// </summary>
    internal static bool TryAppend<T>(List<T> target, Action<List<T>> append, out Exception? error)
    {
        int before = target.Count;
        try
        {
            append(target);
            error = null;
            return true;
        }
        catch (Exception e)
        {
            if (target.Count > before)
            {
                target.RemoveRange(before, target.Count - before);
            }
            error = e;
            return false;
        }
    }
}
