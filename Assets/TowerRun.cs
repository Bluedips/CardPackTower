using System;
using System.Collections.Generic;
using static TowerCards;

public sealed class TowerRun
{
    public enum Upgrade { AutoOpen, AutoFlip, Carton, RemovalChoices }
    public enum ExpeditionEnd { None, SuppliesSpent, Defeat, Victory }

    public readonly struct MarketSale
    {
        public readonly Card Card;
        public readonly int Gold;

        public MarketSale(Card card, int gold)
        {
            Card = card;
            Gold = gold;
        }
    }

    public readonly struct Card
    {
        public readonly Definition Definition;
        public readonly Rarity Rarity;
        public readonly int Amount;
        public string Rule => string.Format(Definition.Rule, Amount);

        public Card(Definition definition, int floor, Rarity? rarity = null)
        {
            Definition = definition;
            Rarity = rarity ?? definition.BaseRarity;
            Amount = definition.ScaledAmount(floor, Rarity);
        }
    }

    public struct Resolution
    {
        public int Damage;
        public int ShieldGained;
        public int ShieldSpent;
        public int HealthSpent;
        public int Healed;
        public int PoisonApplied;
        public int BleedApplied;
        public int StatusDamage;
        public int Retaliation;
        public int Blocked;
        public bool EnemyDefeated;
        public bool EnemyActed;
    }

    public const int MaxHealth = 50;
    public const int CartonPacks = 4;
    public const int CardsPerPack = 5;
    public const int ExpandedRemovalChoices = 3;
    public const int FloorsPerArea = 15;
    public const int AreaCount = 3;
    public const int LastFloor = FloorsPerArea * AreaCount;
    public const int PackPrice = 20;
    public const int SortingPay = 30;
    public const int SortingCards = 6;
    private const int LegendaryRewardPerThousand = 5;

    private readonly Random random;
    private readonly List<Card> cards = new List<Card>(CardsPerPack * CartonPacks);
    private readonly bool[] revealed = new bool[CardsPerPack * CartonPacks];
    private readonly bool[] upgrades = new bool[(int)Upgrade.RemovalChoices + 1];
    private readonly List<Definition> pool = new List<Definition>(StarterCards());
    private readonly List<Definition> catalog = new List<Definition>(Catalog());
    private readonly List<Definition> offers = new List<Definition>(3);
    private readonly List<Card> removalChoices = new List<Card>(ExpandedRemovalChoices);
    private readonly List<Definition> sortingJob = new List<Definition>(SortingCards);
    private readonly bool[] sorted = new bool[SortingCards];
    private readonly List<MarketSale> marketSales = new List<MarketSale>(CardsPerPack);
    private readonly bool[] marketRevealed = new bool[CardsPerPack];
    private readonly Dictionary<Artwork, int> marketDemand = new Dictionary<Artwork, int>();
    private int poolSize = 3;
    public IReadOnlyList<Card> Cards => cards;
    public IReadOnlyList<Definition> RewardChoices => offers;
    public IReadOnlyList<Card> RemovalChoices => offers.Count == 0 ? removalChoices : Array.Empty<Card>();
    public bool ChoosingCards => offers.Count > 0 || removalChoices.Count > 0;
    public int PoolSize => poolSize;
    public IReadOnlyList<Definition> MarketCards => catalog;
    public bool HasMarketLegendary => catalog.Exists(card => card.IsLegendary);
    public int ClearedFloor => Cleared ? LastFloor : Floor - 1;
    public int NextCard { get; private set; }
    public int RemainingCards { get; private set; }
    public int Floor { get; private set; } = 1;
    public int Area => (Floor - 1) / FloorsPerArea + 1;
    public bool IsBossFloor => Floor % FloorsPerArea == 0;
    public int Gold { get; private set; } = 44;
    public int Packs { get; private set; }
    public bool InTower { get; private set; }
    public bool TowerConquered { get; private set; }
    public int BestFloor { get; private set; }
    public int LastExpeditionFloor { get; private set; }
    public ExpeditionEnd LastExpedition { get; private set; }
    public IReadOnlyList<Definition> SortingJob => sortingJob;
    public IReadOnlyList<MarketSale> MarketSales => marketSales;
    public int SortingRemaining { get; private set; }
    public int MarketPayout { get; private set; }
    public int MarketRemaining { get; private set; }
    public int Health { get; private set; } = MaxHealth;
    public int Shield { get; private set; }
    public int EnemyPoison { get; private set; }
    public int EnemyBleed { get; private set; }
    public int EnemyHealth { get; private set; } = 22;
    public int EnemyMaxHealth => 22 + 5 * (Floor - 1) + 12 * (Area - 1) +
        (IsBossFloor ? 12 * (Area + 1) : 0);
    public int EnemyDamage => 2 + 3 * Math.Min(Floor - 1, FloorsPerArea - 1) / 13 +
        (Area - 1) + (IsBossFloor ? (Area + 1) / 2 : 0);
    public bool Defeated => Health == 0;
    public bool Cleared { get; private set; }
    public ExpeditionEnd EndReason => ExpeditionStatus();
    public bool IsOver => EndReason != ExpeditionEnd.None;
    public bool AutoOpenEnabled { get; private set; }
    public bool AutoFlipEnabled { get; private set; }
    public bool HasCards => RemainingCards > 0;
    public bool IsRevealed(int index) => revealed[index];

    public TowerRun(Random random = null)
    {
        this.random = random ?? new Random();
        RefreshMarket();
    }

    private ExpeditionEnd ExpeditionStatus()
    {
        if (!InTower)
            return ExpeditionEnd.None;
        if (Cleared)
            return ExpeditionEnd.Victory;
        if (Defeated)
            return ExpeditionEnd.Defeat;
        return Packs == 0 && !HasCards && !ChoosingCards ? ExpeditionEnd.SuppliesSpent : ExpeditionEnd.None;
    }

    public bool BuyPacks(int quantity)
    {
        if (InTower || quantity <= 0 || quantity > Gold / PackPrice || Packs > int.MaxValue - quantity)
            return false;

        Gold -= quantity * PackPrice;
        Packs += quantity;
        return true;
    }

    public bool StartExpedition()
    {
        if (InTower || Packs == 0 || MarketRemaining > 0)
            return false;

        InTower = true;
        Floor = 1;
        BestFloor = Math.Max(BestFloor, Floor);
        Health = MaxHealth;
        Shield = EnemyPoison = EnemyBleed = 0;
        EnemyHealth = EnemyMaxHealth;
        Cleared = false;
        cards.Clear();
        Array.Clear(revealed, 0, revealed.Length);
        NextCard = RemainingCards = 0;
        return true;
    }

    public bool ReturnToPreparation()
    {
        ExpeditionEnd reason = EndReason;
        if (reason == ExpeditionEnd.None)
            return false;

        LastExpedition = reason;
        LastExpeditionFloor = Floor;
        InTower = false;
        offers.Clear();
        removalChoices.Clear();
        RefreshMarket();
        return true;
    }

    public bool OpenForMarket()
    {
        if (InTower || Packs == 0 || MarketRemaining > 0)
            return false;

        var opened = new List<Card>(CardsPerPack);
        DrawPacks(opened, catalog, 1, 1);
        marketSales.Clear();
        Array.Clear(marketRevealed, 0, marketRevealed.Length);
        MarketPayout = 0;
        foreach (var card in opened)
            marketSales.Add(new MarketSale(card, MarketPrice(card.Rarity, marketDemand[card.Definition.Art])));

        Packs--;
        MarketRemaining = marketSales.Count;
        return true;
    }

    internal static int MarketPrice(Rarity rarity, int demand)
    {
        switch (rarity)
        {
            case Rarity.Common: return 1;
            case Rarity.Rare: return 3 + demand;
            case Rarity.Epic: return 5 + demand;
            case Rarity.Legendary: return 100 + demand;
            default: throw new ArgumentOutOfRangeException(nameof(rarity));
        }
    }

    public bool IsMarketRevealed(int index) => marketRevealed[index];

    public bool SellMarketCard(int index)
    {
        if (InTower || index < 0 || index >= marketSales.Count || marketRevealed[index])
            return false;

        marketRevealed[index] = true;
        MarketRemaining--;
        int price = marketSales[index].Gold;
        MarketPayout += price;
        Gold += price;
        return true;
    }

    private void RefreshMarket()
    {
        foreach (Definition card in catalog)
            marketDemand[card.Art] = random.Next(3) - 1;
    }

    public bool BeginSortingJob()
    {
        if (InTower || SortingRemaining > 0)
            return false;

        sortingJob.Clear();
        Array.Clear(sorted, 0, sorted.Length);
        for (int index = 0; index < SortingCards; index++)
        {
            Theme theme = (Theme)(index < 4 ? index : random.Next(4));
            var candidates = catalog.FindAll(card => card.Theme == theme);
            sortingJob.Add(candidates[random.Next(candidates.Count)]);
        }
        for (int index = sortingJob.Count - 1; index > 0; index--)
        {
            int other = random.Next(index + 1);
            var card = sortingJob[index];
            sortingJob[index] = sortingJob[other];
            sortingJob[other] = card;
        }

        SortingRemaining = SortingCards;
        return true;
    }

    public bool IsSorted(int index) => sorted[index];

    public bool SortCard(int index, Theme theme)
    {
        if (InTower || index < 0 || index >= sortingJob.Count || sorted[index] || sortingJob[index].Theme != theme)
            return false;

        sorted[index] = true;
        if (--SortingRemaining == 0)
            Gold += SortingPay;
        return true;
    }

    public bool Has(Upgrade upgrade) => upgrades[(int)upgrade];

    public static int Cost(Upgrade upgrade)
    {
        switch (upgrade)
        {
            case Upgrade.AutoOpen: return 20;
            case Upgrade.AutoFlip: return 35;
            case Upgrade.Carton: return 55;
            case Upgrade.RemovalChoices: return 30;
            default: throw new ArgumentOutOfRangeException(nameof(upgrade));
        }
    }

    public bool Buy(Upgrade upgrade)
    {
        int cost = Cost(upgrade);
        if (IsOver || ChoosingCards || Has(upgrade) || Gold < cost)
            return false;

        Gold -= cost;
        upgrades[(int)upgrade] = true;
        SetAutomation(upgrade, true);
        return true;
    }

    public bool SetAutomation(Upgrade upgrade, bool enabled)
    {
        switch (upgrade)
        {
            case Upgrade.AutoOpen when Has(upgrade):
                AutoOpenEnabled = enabled;
                return true;
            case Upgrade.AutoFlip when Has(upgrade):
                AutoFlipEnabled = enabled;
                return true;
            default:
                return false;
        }
    }

    public bool Open()
    {
        if (!InTower || IsOver || ChoosingCards || HasCards || Packs == 0)
            return false;

        cards.Clear();
        Array.Clear(revealed, 0, revealed.Length);
        NextCard = 0;
        int packs = Has(Upgrade.Carton) ? Math.Min(Packs, CartonPacks) : 1;
        DrawPacks(cards, pool, packs, Floor, ensureDamage: true);
        Packs -= packs;
        RemainingCards = cards.Count;
        return true;
    }

    private void DrawPacks(List<Card> target, List<Definition> drawPool, int packs, int floor, bool ensureDamage = false)
    {
        List<Definition> firstSlot = ensureDamage ? drawPool.FindAll(card => card.DealsDamage) : drawPool;
        bool hasLegendary = drawPool.Exists(card => card.IsLegendary);
        for (int pack = 0; pack < packs; pack++)
        {
            for (int slot = 0; slot < CardsPerPack; slot++)
            {
                Rarity rarity = RollPackRarity(random.Next(100), slot == CardsPerPack - 1, hasLegendary);
                target.Add(DrawPackCard(slot == 0 ? firstSlot : drawPool, rarity, floor));
            }
        }

    }

    internal static Rarity RollPackRarity(int roll, bool guaranteedRare, bool hasLegendary)
    {
        if (roll == 99)
            return hasLegendary ? Rarity.Legendary : guaranteedRare ? Rarity.Rare : Rarity.Common;
        if (roll < 70 && !guaranteedRare)
            return Rarity.Common;
        return roll < 90 ? Rarity.Rare : Rarity.Epic;
    }

    private Card DrawPackCard(List<Definition> candidates, Rarity rarity, int floor)
    {
        var eligible = candidates.FindAll(card => card.Allows(rarity));
        return new Card(eligible[random.Next(eligible.Count)], floor, rarity);
    }

    public bool Flip(int index, out Card card, out Resolution result)
    {
        card = default;
        result = default;
        if (!InTower || IsOver || ChoosingCards || index < 0 || index >= cards.Count || revealed[index])
            return false;

        card = cards[index];
        revealed[index] = true;
        RemainingCards--;
        while (NextCard < cards.Count && revealed[NextCard])
            NextCard++;

        ApplyCard(card, ref result);
        if (EnemyHealth > 0)
            ResolveEnemyTurn(ref result);

        if (EnemyHealth == 0)
        {
            result.EnemyDefeated = true;
            EnemyPoison = EnemyBleed = 0;
            if (Floor == LastFloor)
            {
                Cleared = true;
                TowerConquered = true;
                return true;
            }

            bool clearedArea = IsBossFloor;
            Floor++;
            BestFloor = Math.Max(BestFloor, Floor);
            EnemyHealth = EnemyMaxHealth;
            Health = clearedArea ? MaxHealth : Math.Min(MaxHealth, Health + 8 + 5 * (Area - 1));
            PrepareReward();
        }

        return true;
    }

    public bool OwnsCard(Definition card) => pool.Contains(card);

    public IEnumerable<Definition> AvailableCards()
    {
        foreach (Definition card in catalog)
            if (pool.Contains(card))
                yield return card;
    }

    public bool ClaimReward(int index)
    {
        if (index < 0 || index >= offers.Count)
            return false;

        Definition choice = offers[index];
        if (!pool.Contains(choice))
            poolSize++;
        pool.Add(choice);
        offers.Clear();
        return true;
    }

    public bool RemoveCard(int index)
    {
        if (offers.Count > 0 || index < 0 || index >= removalChoices.Count)
            return false;

        Definition choice = removalChoices[index].Definition;
        pool.RemoveAll(card => card.Equals(choice));
        poolSize--;
        removalChoices.Clear();
        return true;
    }

    private void PrepareReward()
    {
        for (int index = 0; index < 3; index++)
        {
            bool legendary = random.Next(1000) < LegendaryRewardPerThousand;
            var candidates = catalog.FindAll(card => card.IsLegendary == legendary && !offers.Contains(card));
            if (candidates.Count == 0)
                candidates = catalog.FindAll(card => !card.IsLegendary && !offers.Contains(card));

            var unowned = candidates.FindAll(card => !pool.Contains(card));
            if (unowned.Count > 0)
                candidates = unowned;
            int pick = WeightedIndex(candidates);
            offers.Add(candidates[pick]);
        }

        if (ClearedFloor % 2 == 0)
            PrepareRemovalChoices();
    }

    private void PrepareRemovalChoices()
    {
        var removable = catalog.FindAll(card => pool.Contains(card) && CanRemove(card));
        int count = Math.Min(removable.Count, Has(Upgrade.RemovalChoices) ? ExpandedRemovalChoices : 1);
        for (int index = 0; index < count; index++)
        {
            int pick = random.Next(removable.Count);
            removalChoices.Add(new Card(removable[pick], Floor));
            removable.RemoveAt(pick);
        }
    }

    private bool CanRemove(Definition candidate)
    {
        if (!candidate.DealsDamage || candidate.IsLegendary)
            return true;

        // Keep a damaging card eligible for every guaranteed pack rarity.
        for (Rarity rarity = Rarity.Common; rarity < Rarity.Legendary; rarity++)
            if (candidate.Allows(rarity) && !pool.Exists(card =>
                    !card.Equals(candidate) && card.DealsDamage && card.Allows(rarity)))
                return false;

        return true;
    }

    private int WeightedIndex(List<Definition> candidates)
    {
        int total = 0;
        foreach (Definition card in candidates)
            total += card.Weight;

        int roll = random.Next(total);
        for (int index = 0; index < candidates.Count; index++)
        {
            roll -= candidates[index].Weight;
            if (roll < 0)
                return index;
        }

        throw new InvalidOperationException("Card selection requires a non-empty pool.");
    }

    private void ApplyCard(Card card, ref Resolution result)
    {
        int amount = card.Amount;
        int missingHealth = MaxHealth - Health;
        int damage = 0;
        switch (card.Definition.Effect)
        {
            case Effect.Guard:
                result.ShieldGained = amount;
                break;
            case Effect.GuardAttack:
                result.ShieldGained = 4;
                damage = amount;
                break;
            case Effect.ShieldBash:
            case Effect.Fortress:
                result.ShieldSpent = Shield;
                damage = amount + Shield * (card.Definition.Effect == Effect.Fortress ? 2 : 1);
                break;
            case Effect.ShieldVolley:
                damage = amount + Shield / 2;
                break;
            case Effect.Sacrifice:
                result.HealthSpent = Math.Min(amount, Health - 1);
                result.ShieldGained = result.HealthSpent;
                break;
            case Effect.BleedingBlade:
                result.HealthSpent = Math.Min(3, Health - 1);
                damage = amount + result.HealthSpent;
                break;
            case Effect.MissingHealth:
                damage = amount + missingHealth / 2;
                break;
            case Effect.LastStand:
                damage = amount + missingHealth;
                result.ShieldGained = Health <= MaxHealth / 2 ? 6 : 0;
                break;
            case Effect.CrimsonPact:
                damage = amount + missingHealth;
                result.Healed = missingHealth / 2;
                break;
            case Effect.Poison:
                result.PoisonApplied = amount;
                break;
            case Effect.Bleed:
                result.BleedApplied = amount;
                break;
            case Effect.CountDebuffs:
                damage = amount + 5 * ((EnemyPoison > 0 ? 1 : 0) + (EnemyBleed > 0 ? 1 : 0));
                break;
            case Effect.CountStacks:
                damage = amount + EnemyPoison + EnemyBleed;
                break;
            case Effect.Epidemic:
                result.PoisonApplied = result.BleedApplied = amount;
                damage = 2 * (EnemyPoison + EnemyBleed + 2 * amount);
                break;
            case Effect.EternalAegis:
                result.ShieldGained = amount;
                damage = 2 * (Shield + amount);
                break;
            case Effect.BloodOath:
                damage = amount + 2 * missingHealth;
                result.Healed = missingHealth / 2;
                break;
            case Effect.PlagueCrown:
                result.PoisonApplied = EnemyPoison + amount;
                result.BleedApplied = EnemyBleed + amount;
                damage = 2 * (EnemyPoison + result.PoisonApplied + EnemyBleed + result.BleedApplied);
                break;
            case Effect.Attack:
                damage = amount;
                break;
            case Effect.Heal:
                result.Healed = Math.Min(missingHealth, amount);
                break;
        }

        Shield += result.ShieldGained - result.ShieldSpent;
        Health += result.Healed - result.HealthSpent;
        EnemyPoison += result.PoisonApplied;
        EnemyBleed += result.BleedApplied;
        result.Damage = DealDamage(damage);
    }

    private void ResolveEnemyTurn(ref Resolution result)
    {
        result.StatusDamage = DealDamage(EnemyPoison + EnemyBleed * 2);
        EnemyPoison = Math.Max(0, EnemyPoison - 1);
        EnemyBleed = Math.Max(0, EnemyBleed - 2);
        if (EnemyHealth == 0)
            return;

        result.EnemyActed = true;
        result.Blocked = Math.Min(Shield, EnemyDamage);
        Shield -= result.Blocked;
        result.Retaliation = Math.Min(Health, EnemyDamage - result.Blocked);
        Health -= result.Retaliation;
    }

    private int DealDamage(int damage)
    {
        int dealt = Math.Min(EnemyHealth, damage);
        EnemyHealth -= dealt;
        return dealt;
    }
}
