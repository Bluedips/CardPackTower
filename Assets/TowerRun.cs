using System;
using System.Collections.Generic;
using static TowerCards;

public sealed class TowerRun
{
    public enum Upgrade { AutoOpen, AutoFlip, Carton, RemovalChoices }

    public readonly struct Card
    {
        public readonly Definition Definition;
        public readonly Rarity Rarity;
        public readonly int Amount;
        public bool IsPayoff => Definition.IsPayoff;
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
        public int Reward;
        public bool EnemyActed;
    }

    public const int MaxHealth = 50;
    public const int CartonPacks = 4;
    public const int CardsPerPack = 5;
    public const int ExpandedRemovalChoices = 3;
    private const int LegendaryPackPerThousand = 2;
    private const int LegendaryRewardPerThousand = 5;

    private readonly Random random;
    private readonly List<Card> cards = new List<Card>(CardsPerPack * CartonPacks);
    private readonly bool[] revealed = new bool[CardsPerPack * CartonPacks];
    private readonly bool[] upgrades = new bool[(int)Upgrade.RemovalChoices + 1];
    private readonly List<Definition> pool = new List<Definition>(StarterCards());
    private readonly List<Definition> catalog = new List<Definition>(Catalog());
    private readonly List<Definition> offers = new List<Definition>(3);
    private readonly List<Card> removalChoices = new List<Card>(ExpandedRemovalChoices);
    private int poolSize = 3;
    public IReadOnlyList<Card> Cards => cards;
    public IReadOnlyList<Definition> RewardChoices => offers;
    public IReadOnlyList<Card> RemovalChoices => offers.Count == 0 ? removalChoices : Array.Empty<Card>();
    public bool ChoosingCards => offers.Count > 0 || removalChoices.Count > 0;
    public int PoolSize => poolSize;
    public int ClearedFloor => Floor - 1;
    public int NextCard { get; private set; }
    public int RemainingCards { get; private set; }
    public int Floor { get; private set; } = 1;
    public int Gold { get; private set; }
    public int Health { get; private set; } = MaxHealth;
    public int Shield { get; private set; }
    public int EnemyPoison { get; private set; }
    public int EnemyBleed { get; private set; }
    public int EnemyHealth { get; private set; } = 22;
    public int EnemyMaxHealth => 22 + 5 * (Floor - 1);
    public int EnemyDamage => Math.Min(18, 2 + 3 * (Floor - 1) / 13);
    public bool Defeated => Health == 0;
    public bool HasCards => RemainingCards > 0;
    public bool IsRevealed(int index) => revealed[index];

    public TowerRun(Random random = null)
    {
        this.random = random ?? new Random();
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
        if (Defeated || ChoosingCards || Has(upgrade) || Gold < cost)
            return false;

        Gold -= cost;
        upgrades[(int)upgrade] = true;
        return true;
    }

    public bool Open()
    {
        if (Defeated || ChoosingCards || HasCards)
            return false;

        cards.Clear();
        Array.Clear(revealed, 0, revealed.Length);
        NextCard = 0;
        int packs = Has(Upgrade.Carton) ? CartonPacks : 1;
        var damageCards = pool.FindAll(card => card.DealsDamage);
        for (int pack = 0; pack < packs; pack++)
        {
            int start = cards.Count;
            cards.Add(DrawPackCard(damageCards));
            for (int slot = 1; slot < CardsPerPack; slot++)
                cards.Add(DrawPackCard(pool));
            cards.Sort(start, CardsPerPack, Comparer<Card>.Create(
                (left, right) => left.Definition.DrawOrder.CompareTo(right.Definition.DrawOrder)));
        }

        RemainingCards = cards.Count;
        return true;
    }

    private Card DrawPackCard(List<Definition> candidates)
    {
        bool legendary = random.Next(1000) < LegendaryPackPerThousand;
        var eligible = candidates.FindAll(card => card.IsLegendary == legendary);
        if (eligible.Count == 0)
            eligible = candidates.FindAll(card => !card.IsLegendary);

        Definition definition = eligible[WeightedIndex(eligible)];
        return new Card(definition, Floor, definition.RollRarity(random));
    }

    public bool Flip(int index, out Card card, out Resolution result)
    {
        card = default;
        result = default;
        if (Defeated || ChoosingCards || index < 0 || index >= cards.Count || revealed[index])
            return false;

        card = cards[index];
        revealed[index] = true;
        RemainingCards--;
        while (NextCard < cards.Count && revealed[NextCard])
            NextCard++;

        ApplyCard(card, ref result);
        Gold++;
        if (EnemyHealth > 0)
            ResolveEnemyTurn(ref result);

        if (EnemyHealth == 0)
        {
            result.Reward = 9 + 2 * Floor;
            Gold += result.Reward;
            Floor++;
            EnemyHealth = EnemyMaxHealth;
            EnemyPoison = EnemyBleed = 0;
            Health = Math.Min(MaxHealth, Health + 8);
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
        int damageTypes = catalog.FindAll(card => card.DealsDamage && !card.IsLegendary && pool.Contains(card)).Count;
        var removable = catalog.FindAll(card => pool.Contains(card) &&
            (card.IsLegendary || !card.DealsDamage || damageTypes > 1));
        int count = Math.Min(removable.Count, Has(Upgrade.RemovalChoices) ? ExpandedRemovalChoices : 1);
        for (int index = 0; index < count; index++)
        {
            int pick = random.Next(removable.Count);
            removalChoices.Add(new Card(removable[pick], Floor));
            removable.RemoveAt(pick);
        }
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
