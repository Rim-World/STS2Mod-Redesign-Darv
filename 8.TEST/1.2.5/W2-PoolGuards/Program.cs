using DarvRelicPoolMod;

// 隔离验证 W2 的两个纯逻辑：
// 1. 清空起始牌组时剔除潘多拉；
// 2. 愚者追加器抛异常时回滚部分写入，保住主清单。
// 不启动游戏，不加载 sts2/Godot。

var failures = new List<string>();

void Check(string name, bool condition)
{
    if (!condition)
    {
        failures.Add(name);
    }
}

// 普通模式：五件全保留。
{
    var pool = new List<int> { 1, 2, 3, 4, 5 };
    DarvPoolGuards.RemovePandora(pool, item => item == 2, false);
    Check("normal deck keeps 5 entries", pool.Count == 5);
    Check("normal deck keeps pandora", pool.Contains(2));
}

// 清空起始牌组：只剔除潘多拉，剩四件。
{
    var pool = new List<int> { 1, 2, 3, 4, 5 };
    DarvPoolGuards.RemovePandora(pool, item => item == 2, true);
    Check("cleared deck keeps 4 entries", pool.Count == 4);
    Check("cleared deck removes pandora", !pool.Contains(2));
}

// 失败路径：追加器先写一条，再抛异常。回滚后主 24 件必须保持不变。
{
    var pool = Enumerable.Range(0, 24).ToList();
    bool ok = DarvPoolGuards.TryAppend(
        pool,
        list =>
        {
            list.Add(9001);
            throw new InvalidOperationException("simulated append failure");
        },
        out var error);
    Check("failed append returns false", !ok);
    Check("failed append keeps 24 entries", pool.Count == 24);
    Check("failed append removes partial entry", !pool.Contains(9001));
    Check("failed append captures exception", error is InvalidOperationException);
}

// 成功路径：追加 3 件，主 24 件 + 3 件。
{
    var pool = Enumerable.Range(0, 24).ToList();
    bool ok = DarvPoolGuards.TryAppend(
        pool,
        list =>
        {
            list.Add(9001);
            list.Add(9002);
            list.Add(9003);
        },
        out var error);
    Check("successful append returns true", ok);
    Check("successful append keeps 27 entries", pool.Count == 27);
    Check("successful append has no error", error is null);
}

if (failures.Count > 0)
{
    Console.WriteLine("FAIL");
    foreach (var failure in failures)
    {
        Console.WriteLine(failure);
    }
    return 1;
}

Console.WriteLine("PASS: pandora 5/4; fool append rollback/success");
return 0;
