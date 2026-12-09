using System;
using System.Collections.Generic;

public static class TowerCards
{
    public enum Theme { Shield, Blood, Blight, Supply }
    public enum Rarity { Common, Rare, Epic, Legendary }

    [Flags]
    public enum RarityBands { None = 0, Common = 1, Rare = 2, Epic = 4, Legendary = 8 }

    private static readonly Rarity[] AllRarities = { Rarity.Common, Rarity.Rare, Rarity.Epic, Rarity.Legendary };
    public enum Effect
    {
        Guard, GuardAttack, ShieldBash, ShieldVolley, Fortress,
        Sacrifice, BleedingBlade, MissingHealth, LastStand, CrimsonPact,
        Poison, Bleed, CountDebuffs, CountStacks, Epidemic,
        Attack, Heal, EternalAegis, BloodOath, PlagueCrown
    }

    public readonly struct Definition
    {
        public readonly Theme Theme;
        public readonly RarityBands AllowedRarities;
        public readonly Effect Effect;
        public readonly string Name;
        public readonly string Rule;
        public readonly int Amount;

        public bool IsPayoff => Effect == Effect.ShieldBash || Effect == Effect.ShieldVolley ||
            Effect == Effect.Fortress || Effect == Effect.MissingHealth || Effect == Effect.LastStand ||
            Effect == Effect.CrimsonPact || Effect == Effect.CountDebuffs || Effect == Effect.CountStacks ||
            Effect == Effect.Epidemic || Effect == Effect.EternalAegis || Effect == Effect.BloodOath ||
            Effect == Effect.PlagueCrown;

        public bool DealsDamage => Effect != Effect.Guard && Effect != Effect.Heal && Effect != Effect.Sacrifice;

        public int DrawOrder => IsPayoff ? 1 : Theme == Theme.Supply ? 2 : 0;

        public bool IsLegendary => AllowedRarities == RarityBands.Legendary;
        public Rarity BaseRarity => Allows(Rarity.Common) ? Rarity.Common :
            Allows(Rarity.Rare) ? Rarity.Rare : Allows(Rarity.Epic) ? Rarity.Epic : Rarity.Legendary;
        public int Weight => BaseRarity == Rarity.Common ? 6 : BaseRarity == Rarity.Rare ? 4 : 3;

        public Definition(Theme theme, RarityBands rarities, Effect effect, string name, string rule, int amount)
        {
            if (rarities == RarityBands.None ||
                ((rarities & RarityBands.Legendary) != 0 && rarities != RarityBands.Legendary))
                throw new ArgumentException("Legendary cards must be legendary-only.", nameof(rarities));

            Theme = theme;
            AllowedRarities = rarities;
            Effect = effect;
            Name = name;
            Rule = rule;
            Amount = amount;
        }

        public bool Allows(Rarity rarity) => (AllowedRarities & (RarityBands)(1 << (int)rarity)) != 0;

        public Rarity RollRarity(Random random)
        {
            int total = 0;
            foreach (Rarity rarity in AllRarities)
                if (Allows(rarity))
                    total += RollWeight(rarity);

            int roll = random.Next(total);
            foreach (Rarity rarity in AllRarities)
            {
                if (!Allows(rarity))
                    continue;
                roll -= RollWeight(rarity);
                if (roll < 0)
                    return rarity;
            }

            throw new InvalidOperationException("Card has no allowed rarity.");
        }

        private static int RollWeight(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common: return 78;
                case Rarity.Rare: return 18;
                case Rarity.Epic: return 4;
                default: return 1;
            }
        }

        public int ScaledAmount(int floor, Rarity rarity)
        {
            int offset = floor - 1;
            int bonus = (int)rarity - (int)BaseRarity;
            switch (Effect)
            {
                case Effect.Poison:
                case Effect.Bleed:
                case Effect.Epidemic:
                case Effect.PlagueCrown:
                    return Amount + offset / 5 + bonus;
                case Effect.Heal:
                case Effect.Guard:
                case Effect.Sacrifice:
                    return Amount + offset / 3 + 2 * bonus;
                default:
                    return Amount + offset + 3 * bonus;
            }
        }
    }

    private static readonly Definition[,] Setup = {
        { new Definition(Theme.Shield, RarityBands.Common | RarityBands.Rare, Effect.Guard, "성벽 구축", "보호막 {0} 획득", 9),
          new Definition(Theme.Shield, RarityBands.Common, Effect.Guard, "철벽 자세", "보호막 {0} 획득", 6),
          new Definition(Theme.Shield, RarityBands.Common | RarityBands.Rare | RarityBands.Epic, Effect.GuardAttack, "전진 방어", "피해 {0}, 보호막 4", 7) },
        { new Definition(Theme.Blood, RarityBands.Common, Effect.Sacrifice, "피의 갑옷", "체력 최대 {0} 소모\n같은 양의 보호막", 8),
          new Definition(Theme.Blood, RarityBands.Common, Effect.Sacrifice, "핏빛 맹세", "체력 최대 {0} 소모\n같은 양의 보호막", 5),
          new Definition(Theme.Blood, RarityBands.Common, Effect.BleedingBlade, "피벼린 칼", "체력 최대 3 소모\n피해 {0} + 소모량", 8) },
        { new Definition(Theme.Blight, RarityBands.Common | RarityBands.Rare, Effect.Poison, "맹독 침", "독 {0} 부여", 5),
          new Definition(Theme.Blight, RarityBands.Common, Effect.Bleed, "찢긴 상처", "출혈 {0} 부여", 4),
          new Definition(Theme.Blight, RarityBands.Common, Effect.Bleed, "피 묻은 단검", "출혈 {0} 부여", 3) }
    };

    private static readonly Definition[,] Payoffs = {
        { new Definition(Theme.Shield, RarityBands.Common, Effect.ShieldBash, "방패 가격", "보호막 전부 소모\n피해 {0} + 소모량", 5),
          new Definition(Theme.Shield, RarityBands.Rare, Effect.ShieldVolley, "철갑 반격", "피해 {0} + 보호막의 절반\n보호막 유지", 11),
          new Definition(Theme.Shield, RarityBands.Epic, Effect.Fortress, "성채 붕괴", "보호막 전부 소모\n피해 {0} + 소모량 ×2", 10) },
        { new Definition(Theme.Blood, RarityBands.Common | RarityBands.Rare, Effect.MissingHealth, "필사의 일격", "피해 {0} + 잃은 체력의 절반", 8),
          new Definition(Theme.Blood, RarityBands.Rare, Effect.LastStand, "최후의 저항", "잃은 체력만큼 피해 +{0}\n체력 절반 이하면 보호막 6", 10),
          new Definition(Theme.Blood, RarityBands.Epic, Effect.CrimsonPact, "핏빛 역전", "잃은 체력만큼 피해 +{0}\n잃은 체력의 절반 회복", 12) },
        { new Definition(Theme.Blight, RarityBands.Common, Effect.CountDebuffs, "오염 폭발", "피해 {0} + 상태이상 종류 ×5", 7),
          new Definition(Theme.Blight, RarityBands.Rare | RarityBands.Epic, Effect.CountStacks, "상처 후벼파기", "피해 {0} + 독·출혈 중첩 합계", 10),
          new Definition(Theme.Blight, RarityBands.Epic, Effect.Epidemic, "전염의 낫", "독과 출혈 각각 {0}\n피해 = 총 중첩 ×2", 3) }
    };

    public static IEnumerable<Definition> StarterCards()
    {
        yield return new Definition(Theme.Supply, RarityBands.Common, Effect.Attack, "틈새 찌르기", "피해 {0}", 9);
        yield return new Definition(Theme.Supply, RarityBands.Common, Effect.Guard, "기본 방어", "보호막 {0} 획득", 6);
        yield return new Definition(Theme.Supply, RarityBands.Common, Effect.Heal, "응급 처치", "체력 {0} 회복", 6);
    }

    public static IEnumerable<Definition> Catalog()
    {
        foreach (Definition card in StarterCards())
            yield return card;
        foreach (Definition card in Setup)
            yield return card;
        foreach (Definition card in Payoffs)
            yield return card;
        yield return new Definition(Theme.Shield, RarityBands.Legendary, Effect.EternalAegis,
            "영원의 아이기스", "보호막 {0} 획득\n획득 후 보호막 ×2 피해", 12);
        yield return new Definition(Theme.Blood, RarityBands.Legendary, Effect.BloodOath,
            "불사왕의 맹세", "피해 {0} + 잃은 체력 ×2\n잃은 체력의 절반 회복", 16);
        yield return new Definition(Theme.Blight, RarityBands.Legendary, Effect.PlagueCrown,
            "역병 군주의 왕관", "기존 독·출혈 2배, 각각 +{0}\n피해 = 새 총 중첩 ×2", 5);
    }
}
