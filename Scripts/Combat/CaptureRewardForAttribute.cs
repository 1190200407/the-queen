using System;

namespace ComicChess.TheQueen;

/// <summary>
/// 声明「这张卡是某只怪物被捕获时给出的奖励牌」。
/// 键使用怪物的 <c>AbstractId.Entry</c>（大写蛇形，或原版已有的特例写法如 <c>gremlin_merc</c>）。
/// 可在一张卡上重复标注多只怪（例如蛞蝓、蜈蚣节、骑士）。
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class CaptureRewardForAttribute : Attribute
{
    public CaptureRewardForAttribute(string monsterEntryId) => MonsterEntryId = monsterEntryId;

    /// <summary>怪物 Id 的 Entry 段（不含 <c>MONSTER.</c> 前缀）。</summary>
    public string MonsterEntryId { get; }
}
