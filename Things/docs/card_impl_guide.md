# 女王琐事卡 · 批量实现指南（给子代理）

工程：`D:\My Projects\GodotProjects\the-queen`（Queen 本体 + `Things/` 子工程，同一 DLL：`TheQueen.Things.dll`）
规格表：`Things/docs/cards_spec.json`（每张卡的 class / entry / monster_id / type / rarity / cost / effect_zh 都在里面）

## 必读样例（先读再写）

- 基类：`Things/Scripts/Cards/QueenThingsCardModel.cs`
- 最简单的成品：`Things/Scripts/Cards/QueenThingsGift.cs`
- 带 tip / 特殊逻辑的成品：`Things/Scripts/Cards/QueenThingsIllusionSpore.cs`
- 卡池：`Things/Scripts/ThingsCardPool.cs`
- 原版「敌方意图卡」参考：`Scripts/Cards/EnemyCards/*.cs`（尤其 `Goop.cs`、`AcidGoop.cs`、`LearnIntentCardModel.cs`、`EnemyCardPool.cs`）
- 聚合体操作：`Scripts/Minion/FriendlyAmalgamCmd.cs`（`Summon(choiceContext, owner, amount, source)` 等）
- 卡牌命令：`Scripts/QueenCardCmd.cs`；能量/抽牌用基类 `PlayerCmd`/`CardCmd` 现成 API

## 硬性规则

1. 新文件只放在 `Things/Scripts/Cards/Generated/`，一卡一文件，类名与文件名都与 spec 的 `class` 完全一致。
2. 命名空间：`ComicChess.TheQueen.Things.Cards`。
3. 每个类必须：
   - `[RegisterCard(typeof(ThingsCardPool))]`
   - `public sealed class Xxx : QueenThingsCardModel`
   - 构造函数调用基类 `base(费用, CardType.X, CardRarity.Y, TargetType.Z, true)`，费用/类型/稀有度严格按 spec（费用可能是 "X"，此时用 0 并在注释里写 TODO）。
   - `TargetType`：攻击牌用 `AnyEnemy`；技能/能力用 `Self`；状态牌用 `None`。
   - 关键词用 `CanonicalKeywords => [CardKeyword.Exhaust]` 等（消耗/虚无/固有/保留）。
4. `召唤N` 一律用 `FriendlyAmalgamCmd.Summon(choiceContext, owner, N, this)`，在 `OnPlay` 里 `await`。
5. 「学习意图：……」= 这张卡打出的同时让玩家/聚合体执行该动作（不是真的写意图）。能映射到现有 API 的直接实现：造成伤害用 `DamageCmd.Attack(...).FromCard(this)` / `CreatureCmd.Damage`；格挡/抽牌/能量/力量等用 `PlayerCmd`/`CardCmd`/`PowerCmd`。映射不了的写 `// TODO(mechanic): <说明>` 并只保留可编译部分。
6. 绝对不要编造不存在的 API。所有调用都必须在仓库源码里 `grep` 到同类用法（`Scripts/` 下已有 400+ 卡牌可抄）。
7. 不要修改任何共享文件（`QueenThingsCardModel.cs`、`ThingsCardPool.cs`、`TheQueen.csproj`、localization 主表、`Entry.cs` 等）。
8. 不要执行 `dotnet build`/`godot`/打包——统一由主代理编译修复。

## 本地化（必做）

每张卡写两个 JSON 片段：
- `Things/loc_parts/<entry>.zhs.json`
- `Things/loc_parts/<entry>.eng.json`

格式（注意 entry 全大写）：
```json
{
  "THE_QUEEN_CARD_<ENTRY大写>.title": "中文名",
  "THE_QUEEN_CARD_<ENTRY大写>.description": "中文描述（按本体规范：能量用 {Energy:energyIcons()}，数值用 {X:diff()}，关键词 [gold]词[/gold]）"
}
```
描述直接改写 spec 的 `effect_zh`，「学习意图：」保留；英文描述参照 spec 的英文名自译，保持术语一致（Amalgam/Summon/Gift/Soul Lamp 等）。

## 卡图

卡图由主代理批量生成（文件名 = entry 小写），**不要**自己画/复制图片。

## 交付

最后回复一份清单：
- 写入的 .cs 文件列表
- 写入的 loc_parts 文件数
- 每张卡里所有 `// TODO(mechanic): ...` 的汇总（卡名 + 缺什么 API）
