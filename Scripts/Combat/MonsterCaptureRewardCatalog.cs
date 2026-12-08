using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace ComicChess.TheQueen;

/// <summary>
/// 按怪物 <see cref="AbstractId.Entry"/> 决定「捕获」成功时的额外卡牌奖励类型。
/// 未登记的非爪牙主怪返回对应稀有度的 <see cref="UnknownSoul"/> 占位牌；黑名单与爪牙怪返回 <c>null</c>。
/// </summary>
public static class MonsterCaptureRewardCatalog
{
    /// <summary>原版 <see cref="MegaCrit.Sts2.Core.Models.Monsters.Queen"/>。</summary>
    public const string Queen = "QUEEN";

    public const string BattleFriendV1 = "BATTLE_FRIEND_V1";
    public const string BattleFriendV2 = "BATTLE_FRIEND_V2";
    public const string BattleFriendV3 = "BATTLE_FRIEND_V3";
    public const string FakeMerchantMonster = "FAKE_MERCHANT_MONSTER";

    /// <summary>当前战斗遭遇的房间类型（普通 / 精英 / 首领等）。</summary>
    public static RoomType? GetEncounterRoomType(ICombatState? combatState) =>
        combatState?.Encounter?.RoomType;

    public const string Flyconid = "FLYCONID";
    public const string BruteRubyRaider = "BRUTE_RUBY_RAIDER";
    public const string AssassinRubyRaider = "ASSASSIN_RUBY_RAIDER";
    public const string AxeRubyRaider = "AXE_RUBY_RAIDER";
    public const string Axebot = "AXEBOT";
    public const string BowlbugRock = "BOWLBUG_ROCK";
    public const string BowlbugEgg = "BOWLBUG_EGG";
    public const string BowlbugNectar = "BOWLBUG_NECTAR";
    public const string BowlbugSilk = "BOWLBUG_SILK";
    public const string TrackerRubyRaider = "TRACKER_RUBY_RAIDER";
    public const string Byrdonis = "BYRDONIS";
    public const string BygoneEffigy = "BYGONE_EFFIGY";
    public const string Mawler = "MAWLER";
    public const string FuzzyWurmCrawler = "FUZZY_WURM_CRAWLER";
    public const string LeafSlimeS = "LEAF_SLIME_S";
    public const string TwigSlimeS = "TWIG_SLIME_S";
    public const string LeafSlimeM = "LEAF_SLIME_M";
    public const string TwigSlimeM = "TWIG_SLIME_M";
    public const string Inklet = "INKLET";
    public const string SnappingJaxfruit = "SNAPPING_JAXFRUIT";
    public const string CeremonialBeast = "CEREMONIAL_BEAST";
    public const string Vantom = "VANTOM";
    public const string Seapunk = "SEAPUNK";
    public const string Fogmog = "FOGMOG";
    public const string SludgeSpinner = "SLUDGE_SPINNER";
    public const string Nibbit = "NIBBIT";
    public const string CubexConstruct = "CUBEX_CONSTRUCT";
    public const string SlitheringStrangler = "SLITHERING_STRANGLER";
    public const string ShrinkerBeetle = "SHRINKER_BEETLE";
    public const string SewerClam = "SEWER_CLAM";
    public const string TwoTailedRat = "TWO_TAILED_RAT";
    public const string Toadpole = "TOADPOLE";
    public const string CalcifiedCultist = "CALCIFIED_CULTIST";
    public const string DampCultist = "DAMP_CULTIST";
    public const string FossilStalker = "FOSSIL_STALKER";
    public const string HauntedShip = "HAUNTED_SHIP";
    public const string PunchConstruct = "PUNCH_CONSTRUCT";
    public const string SkulkingColony = "SKULKING_COLONY";
    public const string Exoskeleton = "EXOSKELETON";
    public const string WaterfallGiant = "WATERFALL_GIANT";
    public const string SoulFysh = "SOUL_FYSH";
    public const string CorpseSlug = "CORPSE_SLUG";
    public const string LagavulinMatriarch = "LAGAVULIN_MATRIARCH";
    public const string KinPriest = "KIN_PRIEST";
    public const string GremlinMerc = "gremlin_merc";
    public const string SneakyGremlin = "SNEAKY_GREMLIN";
    public const string Wriggler = "WRIGGLER";
    public const string PhrogParasite = "PHROG_PARASITE";
    public const string PhantasmalGardener = "PHANTASMAL_GARDENER";
    public const string CrossbowRubyRaider = "CROSSBOW_RUBY_RAIDER";
    public const string VineShambler = "VINE_SHAMBLER";
    public const string LivingFog = "LIVING_FOG";
    public const string FatGremlin = "FAT_GREMLIN";
    public const string TerrorEel = "TERROR_EEL";
    public const string Tunneler = "TUNNELER";
    public const string Chomper = "CHOMPER";
    public const string HunterKiller = "HUNTER_KILLER";
    public const string ThievingHopper = "THIEVING_HOPPER";
    public const string TheObscura = "THE_OBSCURA";
    public const string SpinyToad = "SPINY_TOAD";
    public const string Myte = "MYTE";
    public const string Ovicopter = "OVICOPTER";
    public const string LouseProgenitor = "LOUSE_PROGENITOR";
    public const string DecimillipedeSegment = "DECIMILLIPEDE_SEGMENT";
    public const string DecimillipedeSegmentBack = "DECIMILLIPEDE_SEGMENT_BACK";
    public const string DecimillipedeSegmentFront = "DECIMILLIPEDE_SEGMENT_FRONT";
    public const string DecimillipedeSegmentMiddle = "DECIMILLIPEDE_SEGMENT_MIDDLE";
    public const string DevotedSculptor = "DEVOTED_SCULPTOR";
    public const string Entomancer = "ENTOMANCER";
    public const string InfestedPrism = "INFESTED_PRISM";
    public const string Doormaker = "DOORMAKER";
    public const string TestSubject = "TEST_SUBJECT";
    public const string Crusher = "CRUSHER";
    public const string Rocket = "ROCKET";
    public const string TheInsatiable = "THE_INSATIABLE";
    public const string Fabricator = "FABRICATOR";
    public const string FlailKnight = "FLAIL_KNIGHT";
    public const string FrogKnight = "FROG_KNIGHT";
    public const string GlobeHead = "GLOBE_HEAD";
    public const string LivingShield = "LIVING_SHIELD";
    public const string MagiKnight = "MAGI_KNIGHT";
    public const string MechaKnight = "MECHA_KNIGHT";
    public const string OwlMagistrate = "OWL_MAGISTRATE";
    public const string ScrollOfBiting = "SCROLL_OF_BITING";
    public const string SlimedBerserker = "SLIMED_BERSERKER";
    public const string SoulNexus = "SOUL_NEXUS";
    public const string SlumberingBeetle = "SLUMBERING_BEETLE";
    public const string SpectralKnight = "SPECTRAL_KNIGHT";
    public const string TheForgotten = "THE_FORGOTTEN";
    public const string TheLost = "THE_LOST";
    public const string TurretOperator = "TURRET_OPERATOR";
    public const string KnowledgeDemon = "KNOWLEDGE_DEMON";
    public const string Aeonglass = "AEONGLASS";
    public const string MYSTERIOUS_KNIGHT = "MYSTERIOUS_KNIGHT";

    private const string LogPrefix = "[MonsterCaptureRewardCatalog]";

    private static Dictionary<string, Type>? rewardCardTypesByMonster;

    /// <summary>
    /// 怪物 <see cref="AbstractId.Entry"/> → 奖励卡的类型。
    /// 由各卡类上的 <see cref="CaptureRewardForAttribute"/> 扫描生成。这里只缓存「类型」，
    /// canonical 模板每次调用时从 <see cref="ModelDb"/> 现取，避免跨局持有过期的模型实例。
    /// </summary>
    private static Dictionary<string, Type> RewardCardTypesByMonster =>
        rewardCardTypesByMonster ??= BuildRewardCardTypesByMonster();

    private static Dictionary<string, Type> BuildRewardCardTypesByMonster()
    {
        var map = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name is not { } assemblyName ||
                !assemblyName.StartsWith("TheQueen", StringComparison.Ordinal))
            {
                continue;
            }

            foreach (Type type in GetLoadableTypes(assembly))
            {
                if (!typeof(CardModel).IsAssignableFrom(type) || type.IsAbstract)
                {
                    continue;
                }

                foreach (CaptureRewardForAttribute attribute in type
                             .GetCustomAttributes<CaptureRewardForAttribute>(inherit: false))
                {
                    if (map.TryAdd(attribute.MonsterEntryId, type))
                    {
                        continue;
                    }

                    Entry.Logger.Warn(
                        $"{LogPrefix} monster {attribute.MonsterEntryId} is declared by both " +
                        $"{map[attribute.MonsterEntryId].Name} and {type.Name}; keeping the first.");
                }
            }
        }

        return map;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.OfType<Type>();
        }
    }

    /// <summary>为捕获预览或斩杀捕获创建奖励牌；每名玩家对每个 <see cref="Creature"/> 实例仅一次。无配置时返回 <c>null</c>。</summary>
    public static CardModel? TryCreateCaptureRewardCard(Player owner, Creature enemy)
    {
        if (enemy.Monster?.Id.Entry is not { } monsterId)
        {
            return null;
        }
        if (owner.Creature.CombatState is not { } combatState)
        {
            return null;
        }

        if (CaptureOnceRegistry.HasCaptured(owner, enemy, combatState))
        {
            return null;
        }

        // 预览（敌人仍存活）只查配额，不写入；真实捕获时再占用该玩家对该实例的名额。
        if (!enemy.IsAlive && !CaptureOnceRegistry.TryMarkCaptured(owner, enemy, combatState))
        {
            return null;
        }

        return CreateCaptureRewardCard(owner, monsterId, enemy, allowUnknownSoulFallback: true);
    }

    /// <summary>按怪物 Id 创建对应敌怪卡，不占用捕获去重（如提线木偶、偷窃）。</summary>
    public static CardModel? CreateCaptureRewardCard(
        Player owner,
        string monsterId,
        Creature? enemy = null,
        bool allowUnknownSoulFallback = true) =>
        TryCreateRegisteredOrFallbackReward(owner, monsterId, enemy, allowUnknownSoulFallback);

    private static CardModel? TryCreateRegisteredOrFallbackReward(
        Player owner,
        string monsterId,
        Creature? enemy,
        bool allowUnknownSoulFallback)
    {
        if (owner.RunState is null || IsCaptureBlacklisted(monsterId))
        {
            return null;
        }

        if (RewardCardTypesByMonster.TryGetValue(monsterId, out Type? cardType) &&
            ModelDb.GetByIdOrNull<CardModel>(ModelDb.GetId(cardType)) is { } canonicalCard)
        {
            return owner.RunState.CreateCard(canonicalCard, owner);
        }

        if (!allowUnknownSoulFallback || !IsEligibleForUnknownSoulFallback(enemy))
        {
            return null;
        }

        return CreateUnknownSoulReward(owner, GetEncounterRoomType(owner.Creature.CombatState));
    }

    /// <summary>
    /// 该怪物是否刻意不给捕获奖励卡。
    ///
    /// 判定依据仍然收在这一个函数里，只是内部改成「看卡侧的 attribute 声明」：
    /// 怪物映射到的卡类型是 <see cref="BlackListCard"/> 就算作黑名单。
    /// 以后要增减黑名单怪，只改 <see cref="BlackListCard"/> 上的 <c>[CaptureRewardFor(…)]</c> 即可。
    /// </summary>
    private static bool IsCaptureBlacklisted(string monsterId) =>
        RewardCardTypesByMonster.TryGetValue(monsterId, out Type? cardType) &&
        cardType == typeof(BlackListCard);

    internal static bool CanReceiveUnknownSoulFallback(Creature enemy)
    {
        if (!IsEligibleForUnknownSoulFallback(enemy))
        {
            return false;
        }

        // 挂到 BlackListCard 上的怪物刻意不给奖励，后续也不会补占位牌。
        return enemy.Monster?.Id.Entry is not { } monsterId || !IsCaptureBlacklisted(monsterId);
    }

    /// <summary>爪牙（二级敌人 / 友方仆从怪）与无战斗上下文时不发占位牌。</summary>
    private static bool IsEligibleForUnknownSoulFallback(Creature? enemy)
    {
        if (enemy is { IsSecondaryEnemy: true })
        {
            return false;
        }

        if (enemy?.Monster is QueenMinionModel)
        {
            return false;
        }

        return true;
    }

    private static CardModel CreateUnknownSoulReward(Player owner, RoomType? roomType) =>
        roomType switch
        {
            RoomType.Elite => owner.RunState!.CreateCard<UnknownSoulUncommon>(owner),
            RoomType.Boss => owner.RunState!.CreateCard<UnknownSoulRare>(owner),
            _ => owner.RunState!.CreateCard<UnknownSoul>(owner),
        };
}
