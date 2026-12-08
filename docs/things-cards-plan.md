# 琐事怪物主题女王卡牌 —— 实施规划（草案 v1）

目标：在女王 mod 里新增一批「《尖塔：琐事》怪物」主题的卡牌，做到**代码与美术资源全部放在独立目录、与本体互不干扰**；本体（Scripts 现有文件）尽量零改动。

状态：仅规划，尚未写卡。

---

## 0. 三个结论（先看这里）

| 维度 | 能不能独立 | 结论 |
|---|---|---|
| 卡牌代码 | ✅ 能，零改动本体 | `Scripts/Things/` 新目录，靠 `[RegisterCard(typeof(QueenCardPool))]` 自动注册（本体 `Entry.Init` 已调 `ModTypeDiscoveryHub.RegisterModAssembly`） |
| 卡图资源 | ✅ 能，零改动本体 | 新增 `ThingsCardModel : QueenCardModel`，重写 4 个资产属性指向 `res://TheQueen/things/card_portraits/` |
| buff 效果 | ✅ 全部自建 | `Scripts/Things/Powers/` 下写自己的 `QueenPowerModel` 子类（图标走 `TheQueen/things/powers/`，文案进 `powers.json`），**不引用琐事的 power** |
| 本地化 JSON | ❌ 不能搬 | 卡牌文案必须落在 `localization/<lang>/cards.json`（表名固定为 `cards`）。改为「源文件单独放 + 脚本幂等注入」，键前缀隔离 |

---

## 1. 目录布局

```
the-queen/
  Scripts/
    Things/                        ← 新增，全部琐事卡代码
      ThingsCardModel.cs           ← 卡基类：重写 4 个资产属性到 things/ 目录
      ThingsInterop.cs             ← 琐事探测 + ModelId 只读查询（不施加 buff）
      loc/                         ← 文案源（唯一数据源，脚本注入用）
        zhs.json
        eng.json
        jpn.json
        kor.json
        rus.json
      Cards/                       ← 每卡一文件
        ThingsFossilRemains.cs
        ThingsOriginFogmogEcho.cs
        ...
      Powers/                      ← 新增 buff，自带一套，不依赖琐事
        ThingsPowerBase.cs         ← 只覆盖图标路径（things/powers/...）
        ThingsCaveGodPlatePower.cs
        ...
  TheQueen/                        ← 已有目录
    things/                        ← 新增，全部琐事美术资源
      card_portraits/
        things_fossil_remains.png
        ...
      powers/                      ← 自建 buff 图标（小）
        things_cave_god_plate.png
        big/                       ← 自建 buff 图标（大）
          things_cave_god_plate.png
    localization/                  ← 已有目录；唯一会被改动的本体文件（只在末尾追加键）
      zhs/cards.json
      zhs/powers.json              ← 自建 buff 的文案写这里（powers 表）
      eng/cards.json
      eng/powers.json
      jpn/cards.json
      jpn/powers.json
      kor/cards.json
      kor/powers.json
      rus/cards.json
      rus/powers.json
  tools/
    sync-things-loc.ps1            ← 把 Scripts/Things/loc/*.json 合并进上面 5 个 cards.json
```

打包影响：`export_presets.cfg` 是 `export_filter="all_resources"`，`Scripts/Things` 与 `TheQueen/things` 会自动进 pck；已排除 `TheQueen.json` / `bin/*`，无需改。

---

## 2. 卡图路径怎么改（核心技术点）

`Scripts/Cards/BaseCardModel/QueenCardModel.cs` 现有实现（108 行）已经把这几个成员都声明成 `virtual`，子类可以再覆盖：

```csharp
public override string PortraitPath => ResolvePortraitPath();          // L17
public override string? CustomPortraitPath => ResolvePortraitPath();   // L24
protected override string PortraitPngPath => ResolvePortraitPath();    // L27
public override CardAssetProfile AssetProfile => new() { PortraitPath = ResolvePortraitPath() }; // L30
```

**四个都必须覆盖**，原因已在源码注释里写明：0.113 起「大图」走 `CardModel.BigPortrait`，由 RitsuLib 的资源补丁从 `CustomPortraitPath` 解析，只改 `PortraitPath` 会掉成占位图；`AssetProfile` 是整套资产（边框、能量图标、横幅、beta 图等）的统一入口。

新增基类：

```csharp
namespace ComicChess.TheQueen.Things;

/// <summary>琐事怪物主题卡牌基类：把全部美术资源指向 res://TheQueen/things/。</summary>
public abstract class ThingsCardModel(
    int energyCost,
    CardType type,
    CardRarity rarity,
    TargetType targetType,
    bool shouldShowInCardLibrary = true)
    : QueenCardModel(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
{
    private const string PortraitRoot = "res://TheQueen/things/card_portraits";

    // 卡 id 形如 THE_QUEEN_CARD_THINGS_FOSSIL_REMAINS，取后半作为文件名
    private string Key => Id.Entry.ToLowerInvariant().Replace("the_queen_card_", "");

    protected virtual string PortraitFile => $"{PortraitRoot}/{Key}.png";

    public override string PortraitPath => PortraitFile;
    public override string? CustomPortraitPath => PortraitFile;
    protected override string PortraitPngPath => PortraitFile;
    public override CardAssetProfile AssetProfile => new() { PortraitPath = PortraitFile };
}
```

注意事项：
- `QueenCardModel.ResolvePortraitKey()` 是 `private`，这里重算一遍（逻辑一致，避免改本体）。
- 本体 `QueenCardModel.ResolvePortraitPath()` 会按 `Pool` 分流（`EnemyCardPool` / `TokenCardPool` / 女王池）；琐事卡都进 `QueenCardPool`，不需要这套分流。
- 图尺寸沿用现状：大卡 1000×760、小图 329×250（现有目录里两种都有，Godot 侧缩放）。

---

## 3. 本地化：不搬，改成「源文件独立 + 脚本注入」

已核实的事实（0.114 反编译 + 游戏 `ModManager` 源码）：
- 表集合由**游戏本体**的 `res://localization/<lang>` 决定：`LocManager.LoadTablesFromPath()` 先列本体文件，再对每个文件调 `ModManager.GetModdedLocTables(language, file)`，逐个 `locTable.MergeWith(...)`。
- 单个 mod 的路径固定为 `res://<manifest.id>/localization/<language>/<file>`（`ModManager` 里写死）→ **既不能新建表，也不能用子目录**，`cards.json` 只能按文件名合并进 `cards` 表。
- RitsuLib 的 `I18N` / `I18NLocTableBridge` 只能注册独立虚拟表 ID（`TryRegister(modId, i18N, stem)`），无法把词条并进已有的 `cards` 表。

所以：**卡牌文案必须写进 5 个 `TheQueen/localization/<lang>/cards.json`**（zhs / eng / jpn / kor / rus —— 缺哪个语言，那个语言下就露键名），但可以做到"零冲突"：

1. 文案唯一数据源放 `Scripts/Things/loc/{zhs,eng,jpn,kor,rus}.json`（自由格式，可随意挪动）。
2. `tools/sync-things-loc.ps1` 读源文件 → 只挑 `THE_QUEEN_CARD_THINGS_` 前缀的键 → 幂等合并进 `TheQueen/localization/<lang>/cards.json`（同键覆盖，其它键原样保留，保持原缩进/行尾）。
3. 键名约定（必须与类名 `Slugify` 一致，卡图文件名也用同一串）：
   ```json
   "THE_QUEEN_CARD_THINGS_FOSSIL_REMAINS.title": "化石遗骸",
   "THE_QUEEN_CARD_THINGS_FOSSIL_REMAINS.description": "造成{Damage:diff()}点伤害，{HitCount:diff()}次。"
   ```
   前缀保证不可能与本体键冲突；以后整批下线，跑一次 `-Remove` 即可清干净。
4. 好处：作者只维护一份源；本体 `cards.json` 的 diff 永远只有"末尾多一段"。

---

## 4. 运行时对「琐事」的依赖：buff 全自建，只有「数据」才可选依赖

### 4.1 buff / power：一律自建，不走琐事

理由（对照过项目现状）：

- 女王的聚合体本来就有一套自己的 buff 体系：`Scripts/Powers` 共 92 个 power，其中 `Scripts/Powers/Amalgam/` 下 **42 个**，**85 个直接继承 `QueenPowerModel`**（`ModPowerTemplate` 的薄封装）。
- 图标与文案是**约定式**的，新增一个 buff 的成本就是「一个类 + 一张 png + 一行 json」：
  - 图标：`TheQueen/images/powers/<slug>.png`、`big/<slug>.png`
  - 文案：`TheQueen/localization/<lang>/powers.json` → `"<SLUG>.title"` / `"<SLUG>.description"`（**注意是 powers 表，不是 cards 表**，且键用类名 slug、不带 `THE_QUEEN_POWER_` 前缀）
- 复用琐事 power 反而更贵：要分叉「装了/没装」两条效果路径、两套同名 buff 概念容易撞、非泛型 `PowerCmd.Apply` 还得先 `ToMutable()`。
- 自建还能直接吃聚合体 hook 生态：power 的 `Owner` 就是聚合体这只 pet，`Owner.PetOwner?.Creature` 是女王，`Owner.Monster as FriendlyAmalgam` 是实例本身（见 `Scripts/Powers/Amalgam/AmalgamThornPower.cs` 的 `BeforeDamageReceived` 写法）。

落点与写法：

```
Scripts/Things/Powers/ThingsPowerBase.cs      // 覆盖图标路径到 res://TheQueen/things/powers/...
Scripts/Things/Powers/ThingsXxxPower.cs       // 具体 buff，一个类一只
TheQueen/things/powers/<slug>.png             // 小图标
TheQueen/things/powers/big/<slug>.png         // 大图标
```

```csharp
// 给聚合体挂 buff（泛型重载内部会 ToMutable，不需要自己处理）
Creature amalgam = /* 本卡的聚合体目标 */;
await PowerCmd.Apply<ThingsCaveGodPlatePower>(choiceContext, amalgam, 1m, queenCreature, this);
```

即：**卡牌效果的 buff 全部是我们自己的 `PowerModel`，与琐事装没装无关**；琐事只提供"这个 buff 讲的是哪只怪"的创意与命名。

### 4.2 只有「读怪物数据」才用字符串 id（只读、可选）

```csharp
namespace ComicChess.TheQueen.Things;

internal static class ThingsInterop
{
    private const string ModId = "STS2_Things";

    /// <summary>琐事是否已加载（不区分版本）。</summary>
    public static bool Installed => RitsuModManager.IsModLoaded(ModId);

    /// <summary>按 ModelId 取琐事怪物；未安装/取不到返回 null。</summary>
    public static MonsterModel? TryGetMonster(string entrySlug) =>
        ModelDb.GetByIdOrNull<MonsterModel>(new ModelId("MONSTER", entrySlug));

    /// <summary>取怪物显示名（本地化）；取不到回退写死文案。</summary>
    public static string MonsterNameOr(string entrySlug, string fallback);
}
```

- 不引用 `STS2_Things.dll`、不加任何 `PackageReference`、不改 `csproj` → 两工程编译期彻底解耦。
- 数据依赖只用于**展示/文本**（卡名致敬的那只怪叫什么、图鉴里指向谁），以及极少数"按目标怪物 HP 取整"的展示性数值；**不用于施加 buff、不用于判定战斗结果**，数值一律写死成设计值。
- 不做 `[ModInterop]`：琐事侧没有调用 `ModTypeDiscoveryHub.RegisterModAssembly`，interop 桩永远不会被绑定（只会跑默认实现），等于白写。等琐事补上再升级。
- 未装琐事时：卡照样出现、效果完整（因为 buff 是自己的），只是文案里"某某怪"退化成通用描述。

### 4.3 子 dll（`TheQueen.Things.dll`）只在「装了琐事」时加载

子工程要随女王一起分发，但**不能无条件加载**——没装琐事时那批卡没有意义，还会往图鉴里塞一堆致敬物。判定放在 loader 里，用游戏本体 API，不依赖 RitsuLib：

```csharp
// TheQueenLoader\Bootstrap.cs
private const string ThingsModId = "STS2_Things";

private static bool IsThingsModPresent()
{
    try
    {
        foreach (Mod mod in ModManager.Mods)
        {
            if (mod.manifest?.id is not { } id ||
                !string.Equals(id, ThingsModId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            // 注意：用「不是 Disabled/DisabledDuplicate」而不是 state == Loaded。
            // Mods 在 discovery 阶段就填满；若琐事排在我们后面加载，此刻它还是 None，
            // 用 Loaded 会把「装了」误判成「没装」。
            return mod.state is not (ModLoadState.Disabled or ModLoadState.DisabledDuplicate);
        }
    }
    catch (Exception ex)
    {
        Log.Warn($"[TheQueen.Loader] Could not query mod list ({ex.Message}); assuming {ThingsModId} is absent.");
    }

    return false;
}
```

- 调用点：`Initialize` 里 `TryInvokeImplementationEntry(implementation)` 成功之后、`TryAssociateAssemblyWithMod(implementation)` 之前，`if (IsThingsModPresent()) TryLoadSiblingAssembly(_variantDirectory, "TheQueen.Things.dll");`。
- **必须早于** RitsuLib 的启动期扫描（`ModTypeDiscoveryHub.RunOnce` 挂在 `LocManager.Initialize` 的 Prefix 上），否则子程序集里的 `[RegisterCard]` 扫不到。
- 相关本体 API（0.114 反编译 `MegaCrit.Sts2.Core.Modding`）：`ModManager.Mods`（全部已发现，含禁用）、`ModManager.GetLoadedMods()`、`ModManager.AssociateAssemblyWithMod(string, Assembly)`、`ModManager.GetModdedLocTables`；`Mod(path, state, manifest, version, assemblies, workshopId, modSource)`；`ModManifest { id, name, author, description, version, hasPck, hasDll, dependencies, affectsGameplay, minGameVersion }`；`ModLoadState { None, Loaded, Failed, Disabled, DisabledDuplicate }`。
- 该判定只决定「要不要加载子 dll」，不决定卡是否出现——卡注册是启动期一次性扫描，没有运行时开关。

---

## 5. 注册方式与「开关」

- 自动注册：卡类上加 `[RegisterCard(typeof(QueenCardPool))]`（`STS2RitsuLib.Interop.AutoRegistration`），由 `Entry.Init` 里的 `ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly)` 扫描 → **`Entry.cs` 不需要改**。
- 想"未装琐事就不出现这些卡"：
  - 扫描是整程序集级别的，没有按类过滤的公开入口；要么给 RitsuLib 写 `IModTypeDiscoveryContributor`（重），要么把 Things 拆成独立子 mod（见 §8）。
  - 推荐做法：卡始终存在，**效果不降级**（buff 全自建，数值写死，与装没装琐事无关），只是文案里的"某某怪"退化成通用描述，不会出现"图鉴里有但拿不到"的诡异状态。
- 可选的一行本体改动：如果想让图鉴里多一个「琐事」筛选页签，需要在 `Entry.Init` 的 ContentPack 链上加 `RegisterCardLibraryCompendiumSharedPoolFilter<...>`（本体已用同类 API 注册过 `EnemyCardPool`）。不做也不影响游戏。

---

## 6. 卡池与图鉴影响

- 卡进 `QueenCardPool` → 自动出现在女王卡池/卡牌图鉴/奖励里，无需额外注册。
- 图鉴里会与本体卡混在一起；如需分组，见 §5 的可选改动。

---

## 7. 数值与设计约定（建议）

- 命名：类名 `ThingsXxx`，卡 id `THE_QUEEN_CARD_THINGS_XXX`，文件名 `things_xxx.png`，三者严格对应（`Slugify` 由类名自动推导）。
- 主题分组建议按怪物阵营各出 1 张：密林（雾蟾/齿眼）、蜡潮（蜡蛞蝓/尸蛞蝓）、蜂巢（碗虫母体）、深根（菌根先锋）、绒光（绒光蛾/大绒光蛾）、巨岩（洞神本体/左右手）。
- 每张卡必须能用「未装琐事」的 fallback 跑通，且不引用琐事的本地化文本（否则没装时显示成键名）。

---

## 8. 备选：拆成独立子 mod（暂不建议）

- 形态：`TheQueenThings` 独立 mod，依赖 RitsuLib，`[RegisterCard(typeof(QueenCardPool))]` 指向女王池（该类型 `public`，跨程序集可用）。
- 优点：卸载即彻底消失，本体零侵入。
- 代价：多一个 zip / 一条依赖声明 / 卡牌 `ModelId` 归属变成另一个 mod（存档、旧 id 迁移要处理）；联机时双方 mod 集合必须一致。
- 结论：先按"同一 mod 内的独立目录"做，等这批卡稳定了再评估。

---

## 9. 里程碑

| 阶段 | 内容 | 验收 |
|---|---|---|
| M0 | 目录 + `ThingsCardModel` + `ThingsInterop` + loc 脚本 + 1 张试点卡 | 编译 0 错误；pck 里能查到新图；游戏内卡面/大图/图鉴都正常 |
| M1 | 5 张卡（各阵营 1 张） | 装/不装琐事各测一遍：效果正确、不报错 |
| M2 | 10 张 + 图鉴筛选（可选）+ 平衡 | 联机双人实测不炸 |
| M3 | 发布 | 版本号 +0.0.1，zip 含 `lib/0.114.0`，脚本注入后 3 语言文案齐全 |

---

## 10. 待拍板

1. 卡池归属：进 `QueenCardPool`（默认）还是单独一个池/图鉴筛选？
2. 未装琐事时：卡仍在、效果不变（buff 自建，推荐）——文案是否退化？还是完全不出现？
3. 卡图：直接用怪物立绘裁切，还是重画卡框背景？（尺寸沿用 1000×760）
4. 首批数量与对象：先做 5 张（巨岩 / 蜡潮 / 蜂巢 / 深根 / 绒光各一）？
5. 是否需要我建 `feature/things-cards` 分支再开工？

## 命名约定（踩过坑，务必遵守）

- **聚合体独立写的 Power 必须以 `Amalgam` 开头**：如 `AmalgamSporeBurstPower`。
  锁魂匣给的 buff 也要走这条规则，不要用 `Things...Power`。
- 卡牌类用 `Things` 开头（`ThingsGift`、`ThingsIllusionSpore`），因为这些是女王侧的卡。
- 本地化键跟随类名 slug：`AMALGAM_SPORE_BURST_POWER.title/.description`；
  图标键去掉 `_power` 后缀：`images/powers/amalgam_spore_burst.png`。
- 卡图按 `card_portraits/monsters/<entry>.png`，小图加 `_small`。
---

## 批量产卡：硬性规范与踩坑清单

> 以下每条都是 2026-12-08 实际踩过的，按条执行可避免「注册失败 / 卡进不了池 / 捕获给无名之魂 / 卡图不显示 / 游戏崩溃」。

### 1. id 全大写 slug（大小写敏感）

- `ModelId.Entry` = `StringHelper.Slugify(类名)` → CamelCase 转下划线 + **ToUpperInvariant**。
- 卡：`QueenThingsGift` → `QUEEN_THINGS_GIFT`（完整 id 是 `CARD.QUEEN_THINGS_GIFT`）。
- 怪：`ThingsOriginEyeWithTeeth` → `THINGS_ORIGIN_EYE_WITH_TEETH`。
- `[CaptureRewardFor("...")]` 的字符串必须和怪的 `Id.Entry` **完全一致（全大写）**，字典比较区分大小写；写小写会静默掉进「无名之魂」兜底，不报错。

### 2. 一张卡只能有一个 `[RegisterCard]`

- `RegisterCardAttribute` 是单槽位特性，同一类挂两个（哪怕池不同）会触发：
  `AutoRegister ... declares multiple auto-registration attributes for the same logical inheritance slot`
  结果不是「进两个池」，而是**整类注册失败** → 卡不属于任何池 → 拖卡时
  `System.InvalidProgramException: Card CARD.XXX is not in any card pool!` 直接崩游戏。
- 想换池就换那一个参数；要同时进两池请走别的机制（例如池的 `AllCards` 扩展），别加第二个特性。

### 3. 自建牌池必须 `[RegisterSharedCardPool]`

```csharp
[RegisterSharedCardPool]
public class ThingsCardPool : TypeListCardPoolModel { ... }
```

没有这个特性，池子不进 `ModelDb`，卡引用它会失败。

### 4. 素材路径一律由基类解析，卡里不写路径

- 卡：`QueenThingsCardModel` → `res://Things/Art/card_portraits/big/{entry 去掉 the_queen_card_ 并小写}.png`
- 能力：`QueenThingsPowerModel` → `res://Things/Art/powers/{key}.png` 与 `Art/powers/big/{key}.png`
- 所以**文件名的唯一真源是类名**；改名就要同步改图名。

### 5. 本地化

- key：`THE_QUEEN_CARD_<ENTRY>.title` / `.description`（entry 全大写）。
- 写进 `TheQueen/localization/{zhs,eng}/cards.json`；`Things/localization/*.json` 只是源文件，被 `export_presets.cfg` 排除，不进 pck。
- `[gold]…[/gold]` 是关键词高亮标记，别用中文全角括号。

### 6. 改 .cs 文件不许用 PowerShell 双引号拼串

- 2026-12-08 事故：`"...png`"` 这类写法被 PowerShell 解析后，整份文件里所有 `p` 变成 `u`（`public`→`uublic`、`.png`→`.ung`），三个文件报废。
- 规则：批量改 C# 一律用 `edit` 工具，或 PowerShell **单引号 here-string**（`@'...'@`），不要用双引号 + 反引号转义。

### 7. 编译 / 打包 / 部署顺序

1. `dotnet build Things\TheQueen.Things.csproj -c Release -p:_Sts2GameVersion=0.114.0`
2. 只有改了资源（图/本地化/场景）才需要重导 pck；纯代码只换 dll。
3. 导出必须用 **Godot 4.5.1**（`D:\Program Files\Godot_v4.5.1-stable_mono_win64\`），4.5.0 会因 RitsuLib 0.6.16 的 GodotSharp 要求触发 NU1605。
4. **部署前先退出游戏**：运行中的游戏锁住 `lib\0.114.0\TheQueen.Things.dll`，复制会报「文件正由另一进程使用」。

### 8. 每张新卡的验收清单

- [ ] 编译 0 错误
- [ ] 卡牌库筛选里能在「怪物卡牌-琐事」看到
- [ ] 卡图显示正常（不是白块/占位图）
- [ ] 描述文案与效果一致，关键词能高亮
- [ ] 对应琐事怪被捕获时给的是这张卡，不是无名之魂
- [ ] 拖进战斗不崩（无 "not in any card pool"）
