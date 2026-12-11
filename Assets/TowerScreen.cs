using System.Collections.Generic;
using UnityEngine;

public sealed class TowerScreen : MonoBehaviour
{
    private const int Width = 1140;
    private const int Height = 640;
    private static readonly Color Ink = Hex(0x100e19);
    private static readonly Color Panel = Hex(0x201c2d);
    private static readonly Color Edge = Hex(0x493854);
    private static readonly Color White = Hex(0xffefde);
    private static readonly Color Muted = Hex(0xbca9c9);
    private static readonly Color Gold = Hex(0xffca79);
    private static readonly Color Rose = Hex(0xf88094);
    private static readonly Color Mint = Hex(0x85d4ac);
    private static readonly Color Blue = Hex(0x7ec8fc);
    private static readonly Color Violet = Hex(0xd5a0ff);

    private static readonly string[] Themes = { "철벽", "혈투", "역병", "보급" };
    private static readonly Color[] ThemeColors = { Blue, Rose, Mint, Gold };
    private static readonly Color[] ArtShadows = {
        Hex(0x3d68a0), Hex(0xa83a60), Hex(0x38816e), Hex(0xa9764a)
    };
    private static readonly string[] Rarities = { "일반", "희귀", "영웅", "전설" };
    private static readonly Color[] RarityColors = { White, Blue, Violet, Gold };
    private static readonly Color[] LogInkColors = { Hex(0x53362e), Hex(0x214d69), Hex(0x613660), Hex(0x80501f) };
    private static readonly float[] RevealDurations = { 0.26f, 0.40f, 0.57f, 0.86f };
    private static readonly string[] UpgradeNames = { "자동 개봉", "자동 뒤집기", "카톤 개봉", "제거 후보 확장" };
    private static readonly Color[] UpgradeColors = { Gold, Blue, Violet, Mint };
    private static readonly string[] UpgradeDetails = {
        "카드가 모두 사용되면 새 팩을 엽니다.",
        "왼쪽 카드부터 차례로 뒤집습니다.",
        "한 번에 4팩, 총 20장을 펼칩니다.",
        "제거 후보가 1장에서 최대 3장으로 늘어납니다."
    };
    private const int EnemiesPerArea = 2;
    private static readonly string[] Enemies = {
        "동굴 고블린", "동굴 쥐", "납골당 해골병", "저주받은 박쥐", "타락한 기사", "탑의 망령"
    };
    private static readonly string[] BossNames = { "동굴의 왕", "핏빛 날개의 여왕", "탑의 지배자" };
    private static readonly Color[] AreaColors = { Mint, Violet, Rose };

    private readonly List<LogEntry> history = new List<LogEntry>(6);
    private readonly Dictionary<(int, Color, TextAnchor, bool), GUIStyle> styles =
        new Dictionary<(int, Color, TextAnchor, bool), GUIStyle>();
    private TowerRun run;
    private TowerAudio sound;
    private int dealSoundCount;
    private int dealSoundsPlayed;
    private float dealSoundStart;
    private bool tearSoundPending;
    private bool revealSoundPending;
    private bool counterSoundPending;
    private bool marketSoundPending;
    private TowerRun.Resolution battleSounds;
    private Font font;
    private Texture2D hero;
    private Texture2D[] monsters;
    private Texture2D[] bosses;
    private readonly Texture2D[,] arenas = new Texture2D[TowerRun.AreaCount, 2];
    private Texture2D cardBack;
    private Texture2D legendaryFoil;
    private Texture2D openingCloth;
    private Texture2D logParchment;
    private Texture2D supplyBackdrop;
    private readonly Texture2D[] rarityFrames = new Texture2D[Rarities.Length];
    private readonly Texture2D[,] packages = new Texture2D[2, 3];
    private readonly Texture2D[] upgradeIcons = new Texture2D[UpgradeNames.Length];
    private readonly Dictionary<TowerCards.Artwork, Texture2D> cardArt =
        new Dictionary<TowerCards.Artwork, Texture2D>();
    private GUIStyle click;
    private enum Menu { None, Upgrades, CardPool, MarketOdds }
    private Menu openMenu;
    private float menuOpenedAt;
    private float pausedTime;
    private int poolPage;
    private bool showingMarketPool;
    private const int PoolPageSize = 6;
    private readonly List<TowerCards.Definition> shownPool = new List<TowerCards.Definition>();
    private readonly int[] marketFirstOdds = new int[Rarities.Length];
    private readonly int[] marketLastOdds = new int[Rarities.Length];
    private float nextAction;
    private float lastFlip = -10;
    private float lastOpen = -10;
    private float lastMarketOpen = -10;
    private float lastMarketFlip = -10;
    private int marketRevealIndex = -1;
    private float marketRevealDuration;
    private string battleText = "";
    private Color battleColor = White;
    private bool battleHit;
    private bool enemyActed;
    private string enemyActionText = "";
    private TowerRun.Card? hoveredCard;
    private int revealedIndex = -1;
    private float revealDuration;
    private static readonly Rect SortingMat = new Rect(28, 150, 624, 354);
    private static readonly Vector2[] SortingAnchors =
    {
        new Vector2(112, 232), new Vector2(304, 267), new Vector2(524, 234),
        new Vector2(160, 416), new Vector2(372, 392), new Vector2(545, 420)
    };
    private readonly Rect[] sortingCardRects = new Rect[TowerRun.SortingCards];
    private readonly float[] sortingCardAngles = new float[TowerRun.SortingCards];
    private int draggedSortingCard = -1;
    private Vector2 sortingDragOffset;
    private Vector2 sortingDragPosition;
    private string sortingNotice = "";
    private float BattleTime => (openMenu == Menu.None ? Time.unscaledTime : menuOpenedAt) - pausedTime;
    private bool IsRevealing => BattleTime < lastFlip + revealDuration;
    private const float TearDuration = 0.24f;
    private const float CardFlightDuration = 0.28f;
    private const float FlipHalfway = 0.11f;
    private float OpeningElapsed => BattleTime - lastOpen;
    private bool IsOpening => run.HasCards && OpeningElapsed < DealEnd(run.Cards.Count);
    private float MarketOpeningElapsed => BattleTime - lastMarketOpen;
    private bool IsMarketOpening => run.MarketSales.Count > 0 && MarketOpeningElapsed < DealEnd(TowerRun.CardsPerPack);
    private bool IsMarketRevealing => marketRevealIndex >= 0 && BattleTime < lastMarketFlip + marketRevealDuration;

    private readonly struct LogEntry
    {
        public readonly string Title;
        public readonly string Detail;
        public readonly Color Color;

        public LogEntry(string title, string detail, Color color)
        {
            Title = title;
            Detail = detail;
            Color = color;
        }
    }

    private void Awake()
    {
        var camera = gameObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Ink;
        camera.cullingMask = 0;
        gameObject.AddComponent<AudioListener>();
        sound = gameObject.AddComponent<TowerAudio>();
        font = Font.CreateDynamicFontFromOSFont(new[] {
            "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "NanumGothic", "Arial"
        }, 18);
        hero = TowerCharacterArt.CreateHero();
        monsters = TowerCharacterArt.CreateMonsters(false);
        bosses = TowerCharacterArt.CreateMonsters(true);
        cardBack = TowerCardArt.CreateBack();
        legendaryFoil = TowerCardArt.CreateLegendaryFoil();
        openingCloth = TowerCardArt.CreateOpeningCloth();
        logParchment = TowerCardArt.CreateLogParchment();
        supplyBackdrop = TowerCardArt.CreateSupplyBackdrop();
        for (int index = 0; index < upgradeIcons.Length; index++)
            upgradeIcons[index] = TowerCardArt.CreateUpgradeIcon((TowerRun.Upgrade)index, UpgradeColors[index]);
        for (int format = 0; format < 2; format++)
        for (int part = 0; part < packages.GetLength(1); part++)
            packages[format, part] = TowerCardArt.CreatePackage(format == 1, (TowerCardArt.PackagePart)part);
        for (int rarity = 0; rarity < Rarities.Length; rarity++)
            rarityFrames[rarity] = TowerCardArt.CreateRarityFrame((TowerCards.Rarity)rarity);
        for (int area = 0; area < TowerRun.AreaCount; area++)
        {
            arenas[area, 0] = TowerBattleArt.Create(area, false);
            arenas[area, 1] = TowerBattleArt.Create(area, true);
        }
        foreach (var definition in TowerCards.Catalog())
        {
            int theme = (int)definition.Theme;
            cardArt.Add(definition.Art, TowerCardArt.CreateFront(definition.Art, ThemeColors[theme], ArtShadows[theme]));
        }
        run = new TowerRun();
        StartSortingJob();
        ResetBattleDisplay();
    }

    private void OnDestroy()
    {
        Destroy(hero);
        if (monsters != null)
            foreach (Texture2D monster in monsters)
                Destroy(monster);
        if (bosses != null)
            foreach (Texture2D boss in bosses)
                Destroy(boss);
        foreach (Texture2D art in cardArt.Values)
            Destroy(art);
        foreach (Texture2D arena in arenas)
            Destroy(arena);
        Destroy(cardBack);
        Destroy(legendaryFoil);
        Destroy(openingCloth);
        Destroy(logParchment);
        Destroy(supplyBackdrop);
        foreach (Texture2D icon in upgradeIcons)
            Destroy(icon);
        foreach (Texture2D package in packages)
            Destroy(package);
        foreach (Texture2D frame in rarityFrames)
            Destroy(frame);
        Destroy(font);
    }

    private void ResetBattleDisplay()
    {
        history.Clear();
        openMenu = Menu.None;
        pausedTime = 0;
        revealedIndex = -1;
        lastFlip = lastOpen = -10;
        dealSoundCount = dealSoundsPlayed = 0;
        tearSoundPending = revealSoundPending = counterSoundPending = marketSoundPending = false;
        nextAction = BattleTime;
    }

    private void Update()
    {
        if (openMenu == Menu.None)
            UpdateSound();
        if (!run.InTower || openMenu != Menu.None || run.ChoosingCards || BattleTime < nextAction)
            return;

        if (run.EndReason == TowerRun.ExpeditionEnd.SuppliesSpent)
        {
            run.ReturnToPreparation();
            return;
        }
        if (run.IsOver)
            return;

        if (!run.HasCards && run.AutoOpenEnabled)
            OpenPack();
        else if (run.HasCards && run.AutoFlipEnabled)
            FlipCard(run.NextCard);
    }

    private void OpenPack()
    {
        if (!IsRevealing && !IsOpening && run.Open())
        {
            revealedIndex = -1;
            lastOpen = BattleTime;
            ScheduleOpeningSound(run.Cards.Count);
            nextAction = lastOpen + DealEnd(run.Cards.Count) + 0.15f;
        }
    }

    private void FlipCard(int index)
    {
        if (IsOpening || IsRevealing || !run.Flip(index, out var card, out var result))
            return;

        var effects = new List<string>(10);
        if (result.Damage > 0) effects.Add("피해 " + result.Damage);
        if (result.HealthSpent > 0) effects.Add("체력 -" + result.HealthSpent);
        if (result.ShieldGained > 0) effects.Add("보호막 +" + result.ShieldGained);
        if (result.ShieldSpent > 0) effects.Add("보호막 -" + result.ShieldSpent);
        if (result.Healed > 0) effects.Add("회복 +" + result.Healed);
        if (result.PoisonApplied > 0) effects.Add("독 +" + result.PoisonApplied);
        if (result.BleedApplied > 0) effects.Add("출혈 +" + result.BleedApplied);
        if (result.StatusDamage > 0) effects.Add("지속 피해 " + result.StatusDamage);
        if (result.Blocked > 0) effects.Add("방어 " + result.Blocked);
        if (result.Retaliation > 0) effects.Add("반격 -" + result.Retaliation);
        if (result.EnemyDefeated) effects.Add("처치");
        if (effects.Count == 0) effects.Add("변화 없음");

        battleText = result.EnemyDefeated ? "처치" : effects[0];
        battleColor = result.EnemyDefeated || card.Rarity == TowerCards.Rarity.Legendary ? Gold : ThemeColors[(int)card.Definition.Theme];
        battleHit = result.Damage + result.StatusDamage > 0;
        enemyActed = result.EnemyActed;
        enemyActionText = result.Retaliation > 0 ? "반격  -" + result.Retaliation : "반격 방어  " + result.Blocked;
        history.Insert(0, new LogEntry(card.Definition.Name, string.Join("  ·  ", effects),
            LogInkColors[(int)card.Rarity]));
        if (history.Count > 6)
            history.RemoveAt(6);

        lastFlip = BattleTime;
        sound.Play(TowerAudio.Cue.Turn);
        battleSounds = result;
        revealSoundPending = counterSoundPending = true;
        revealedIndex = index;
        revealDuration = RevealDurations[(int)card.Rarity];
        nextAction = lastFlip + (run.HasCards ? revealDuration + 0.16f : 1.0f);
    }

    private void ScheduleOpeningSound(int count)
    {
        dealSoundStart = BattleTime;
        dealSoundCount = count;
        dealSoundsPlayed = 0;
        tearSoundPending = true;
    }

    private void UpdateSound()
    {
        float dealAge = BattleTime - dealSoundStart;
        if (tearSoundPending && dealAge >= 0.09f)
        {
            sound.Play(TowerAudio.Cue.Tear);
            tearSoundPending = false;
        }
        int landed = dealSoundsPlayed;
        while (dealSoundsPlayed < dealSoundCount &&
               dealAge >= DealStart(dealSoundsPlayed, dealSoundCount) + CardFlightDuration)
            dealSoundsPlayed++;
        if (dealSoundsPlayed > landed)
            sound.Play(TowerAudio.Cue.Deal);

        if (marketSoundPending && BattleTime - lastMarketFlip >= FlipHalfway)
        {
            marketSoundPending = false;
            sound.PlayRarity(run.MarketSales[marketRevealIndex].Card.Rarity);
            sound.Play(TowerAudio.Cue.Coin);
        }
        if (revealSoundPending && BattleTime - lastFlip >= FlipHalfway)
        {
            revealSoundPending = false;
            sound.PlayRarity(run.Cards[revealedIndex].Rarity);
            if (battleSounds.Damage + battleSounds.StatusDamage > 0)
                sound.Play(TowerAudio.Cue.Strike);
            else if (battleSounds.ShieldGained > 0)
                sound.Play(TowerAudio.Cue.Guard);
            else if (battleSounds.Healed > 0)
                sound.Play(TowerAudio.Cue.Heal);
        }
        if (counterSoundPending && BattleTime - lastFlip >= 0.22f)
        {
            counterSoundPending = false;
            if (run.Defeated)
                sound.Play(TowerAudio.Cue.Defeat);
            else if (battleSounds.EnemyDefeated)
                sound.Play(TowerAudio.Cue.Clear);
            else if (battleSounds.EnemyActed)
                sound.Play(battleSounds.Retaliation > 0 ? TowerAudio.Cue.Counter : TowerAudio.Cue.Guard);
        }
    }

    private void DrawSoundToggle(Rect rect)
    {
        if (DrawMetalButton(rect, sound.Muted ? "소리 OFF" : "소리 ON", sound.Muted ? Muted : Gold))
            sound.Toggle();
    }

    private void OnGUI()
    {
        if (click == null)
            click = new GUIStyle(GUIStyle.none);
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && openMenu != Menu.None)
        {
            CloseMenu();
            Event.current.Use();
        }

        Fill(new Rect(0, 0, Screen.width, Screen.height), Ink);
        float scale = Mathf.Min(Screen.width / (float)Width, Screen.height / (float)Height);
        GUI.matrix = Matrix4x4.TRS(
            new Vector3((Screen.width - Width * scale) / 2, (Screen.height - Height * scale) / 2, 0),
            Quaternion.identity, new Vector3(scale, scale, 1));
        if (!run.InTower)
        {
            GUI.enabled = openMenu == Menu.None;
            DrawPreparation();
            GUI.enabled = true;
            if (openMenu != Menu.None)
                DrawOverlay();
            GUI.matrix = Matrix4x4.identity;
            return;
        }

        GUI.enabled = openMenu == Menu.None && !run.IsOver && !run.ChoosingCards;
        // Register the menu buttons before the card controls, whose count changes during automatic play.
        DrawSidebar();
        GUI.enabled &= openMenu == Menu.None;
        hoveredCard = null;
        DrawBattle();
        DrawCards();
        if (GUI.enabled && hoveredCard.HasValue)
            DrawCardTooltip(hoveredCard.Value);
        GUI.enabled = true;
        bool showEnd = run.IsOver && run.EndReason != TowerRun.ExpeditionEnd.SuppliesSpent;
        if (openMenu != Menu.None || ((showEnd || run.ChoosingCards) && !IsRevealing))
            DrawOverlay();
        GUI.matrix = Matrix4x4.identity;
    }

    private void DrawPreparation()
    {
        DrawFaceFrame(new Rect(12, 12, 1116, 75), Hex(0xbd8961), Hex(0x663b63), 14);
        DrawSoundToggle(new Rect(718, 33, 99, 31));
        DrawDiamond(47, 49, 13, Gold);
        DrawDiamond(47, 49, 7, Hex(0x824e6f));
        Label(new Rect(72, 21, 455, 32), "탑 앞의 준비 거점", 24, Gold);
        Label(new Rect(73, 53, 490, 21), "골드를 벌고 가져갈 카드팩을 준비하세요.", 14, Muted);
        DrawResourcePlaque(new Rect(833, 18, 129, 62), true, "보유 골드", run.Gold + " G", Gold);
        DrawResourcePlaque(new Rect(971, 18, 142, 62), false, "최고 도달", run.BestFloor == 0 ? "—" : run.BestFloor + "F", Violet);

        DrawSortingTable();
        DrawMarket();
    }

    private void StartSortingJob()
    {
        if (!run.BeginSortingJob())
            return;

        const float CardWidth = 98;
        const float CardHeight = 137;
        for (int index = 0; index < sortingCardRects.Length; index++)
        {
            Vector2 anchor = SortingAnchors[index];
            float angle = UnityEngine.Random.Range(-20f, 20f);
            float radians = angle * Mathf.Deg2Rad;
            float halfWidth = (CardWidth * Mathf.Abs(Mathf.Cos(radians)) +
                CardHeight * Mathf.Abs(Mathf.Sin(radians))) / 2;
            float halfHeight = (CardWidth * Mathf.Abs(Mathf.Sin(radians)) +
                CardHeight * Mathf.Abs(Mathf.Cos(radians))) / 2;
            float x = Mathf.Clamp(anchor.x + UnityEngine.Random.Range(-15f, 15f),
                SortingMat.xMin + halfWidth + 5, SortingMat.xMax - halfWidth - 5);
            float y = Mathf.Clamp(anchor.y + UnityEngine.Random.Range(-15f, 15f),
                SortingMat.yMin + halfHeight + 5, SortingMat.yMax - halfHeight - 5);
            sortingCardRects[index] = new Rect(x - CardWidth / 2, y - CardHeight / 2, CardWidth, CardHeight);
            sortingCardAngles[index] = angle;
        }

        draggedSortingCard = -1;
        sortingNotice = "";
    }

    private void DrawSortingTable()
    {
        GUI.DrawTexture(new Rect(12, 101, 656, 527), supplyBackdrop);
        GUI.DrawTexture(SortingMat, openingCloth);
        Label(new Rect(32, 110, 360, 32), "카드 정리 일감", 21, Gold);
        Label(new Rect(430, 111, 211, 30), "완료 보수  " + TowerRun.SortingPay + " G", 16, Gold, TextAnchor.MiddleRight);

        HandleSortingDrag();
        if (run.SortingRemaining == 0)
        {
            Label(new Rect(50, 257, 580, 40), "정리 완료  +" + TowerRun.SortingPay + " G", 24, Mint, TextAnchor.MiddleCenter);
            if (DrawMetalButton(new Rect(241, 316, 194, 43), "새 일감 받기", Gold, true))
                StartSortingJob();
        }
        else
        {
            for (int index = 0; index < run.SortingJob.Count; index++)
                if (!run.IsSorted(index) && index != draggedSortingCard)
                    DrawSortingCard(sortingCardRects[index], sortingCardAngles[index], run.SortingJob[index], false);
        }

        for (int theme = 0; theme < Themes.Length; theme++)
            DrawSortingBox(SortingBox(theme), theme);

        if (draggedSortingCard >= 0)
        {
            Rect card = sortingCardRects[draggedSortingCard];
            card.center = sortingDragPosition;
            DrawSortingCard(card, 0, run.SortingJob[draggedSortingCard], true);
        }

        if (run.SortingRemaining > 0)
        {
            string hint = sortingNotice.Length > 0 ? sortingNotice : "카드를 같은 테마의 상자로 끌어다 놓으세요.";
            Label(new Rect(35, 592, 470, 26), hint, 14, sortingNotice.Length > 0 ? Gold : White);
            Label(new Rect(517, 592, 124, 26), "남은 카드 " + run.SortingRemaining + "장", 14, Gold, TextAnchor.MiddleRight);
        }
    }

    private void HandleSortingDrag()
    {
        int control = GUIUtility.GetControlID(FocusType.Passive);
        if (!GUI.enabled)
            return;

        Event input = Event.current;
        Vector2 mouse = input.mousePosition;
        if (draggedSortingCard >= 0 && GUIUtility.hotControl != control)
            draggedSortingCard = -1;

        switch (input.GetTypeForControl(control))
        {
            case EventType.MouseDown when input.button == 0 && GUIUtility.hotControl == 0:
                for (int index = run.SortingJob.Count - 1; index >= 0; index--)
                {
                    if (run.IsSorted(index) || !ContainsRotatedCard(sortingCardRects[index], sortingCardAngles[index], mouse))
                        continue;

                    draggedSortingCard = index;
                    sortingDragPosition = sortingCardRects[index].center;
                    sortingDragOffset = sortingDragPosition - mouse;
                    sortingNotice = "";
                    GUIUtility.hotControl = control;
                    input.Use();
                    break;
                }
                break;
            case EventType.MouseDrag when draggedSortingCard >= 0 && GUIUtility.hotControl == control:
                sortingDragPosition = mouse + sortingDragOffset;
                input.Use();
                break;
            case EventType.MouseUp when input.button == 0 && draggedSortingCard >= 0 && GUIUtility.hotControl == control:
                for (int theme = 0; theme < Themes.Length; theme++)
                {
                    if (!SortingBox(theme).Contains(mouse))
                        continue;
                    if (!run.SortCard(draggedSortingCard, (TowerCards.Theme)theme))
                        sortingNotice = "카드에 표시된 테마와 같은 상자에 넣어주세요.";
                    else
                        sound.Play(run.SortingRemaining == 0 ? TowerAudio.Cue.Coin : TowerAudio.Cue.Deal);
                    break;
                }
                draggedSortingCard = -1;
                GUIUtility.hotControl = 0;
                input.Use();
                break;
        }
    }

    private static bool ContainsRotatedCard(Rect card, float angle, Vector2 position)
    {
        Vector2 offset = position - card.center;
        float radians = -angle * Mathf.Deg2Rad;
        float cosine = Mathf.Cos(radians);
        float sine = Mathf.Sin(radians);
        var local = new Vector2(offset.x * cosine - offset.y * sine, offset.x * sine + offset.y * cosine);
        return card.Contains(card.center + local);
    }

    private static Rect SortingBox(int theme) => new Rect(35 + theme * 154, 516, 146, 67);

    private void DrawSortingBox(Rect rect, int theme)
    {
        Color tint = ThemeColors[theme];
        bool hovered = draggedSortingCard >= 0 && rect.Contains(Event.current.mousePosition);
        Color rim = hovered ? tint : Hex(0xaa765c);
        Frame(rect, Hex(0x4d303b), rim);
        var opening = new Rect(rect.x + 9, rect.y + 7, rect.width - 18, 28);
        Frame(opening, hovered ? Color.Lerp(Ink, tint, 0.28f) : Ink, Hex(0x885747));
        Fill(new Rect(rect.x + 5, rect.y + 38, rect.width - 10, 3), Hex(0x916149));
        Fill(new Rect(rect.x + 7, rect.yMax - 7, rect.width - 14, 2), Hex(0x704a42));
        DrawCardCorners(rect, rim, 8);
        DrawDiamond(rect.x + 19, rect.y + 50, 5, tint);
        Label(new Rect(rect.x + 25, rect.y + 42, rect.width - 40, 20), Themes[theme] + " 상자",
            14, tint, TextAnchor.MiddleCenter);
    }

    private void DrawSortingCard(Rect rect, float angle, TowerCards.Definition definition, bool held)
    {
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, rect.center);

        int theme = (int)definition.Theme;
        Color tint = ThemeColors[theme];
        if (held)
            Fill(new Rect(rect.x + 6, rect.y + 7, rect.width, rect.height), new Color(0.08f, 0.02f, 0.09f, 0.58f));
        DrawRarityFrame(rect, (int)definition.BaseRarity, tint);
        if (held)
            DrawCardCorners(rect, Gold, 9);
        Label(new Rect(rect.x + 6, rect.y + 9, rect.width - 12, 19), Themes[theme], 13, tint, TextAnchor.MiddleCenter);
        DrawArtwork(new Rect(rect.x + 9, rect.y + 33, rect.width - 18, 51), definition);
        Label(new Rect(rect.x + 6, rect.y + 91, rect.width - 12, 34),
            definition.Name, 12, White, TextAnchor.MiddleCenter, true);

        GUI.matrix = matrix;
    }

    private void DrawMarket()
    {
        DrawFaceFrame(new Rect(682, 101, 446, 527), Hex(0xb58061), Hex(0x62445c), 12);
        Label(new Rect(706, 115, 251, 33), "카드팩 상점", 21, Gold);
        Label(new Rect(958, 115, 145, 33), "미개봉 " + run.Packs + "팩", 18, White, TextAnchor.MiddleRight);
        Label(new Rect(706, 152, 398, 23), "카드팩 1개  " + TowerRun.PackPrice + " G", 14, Muted);
        DrawPackPurchase(new Rect(703, 181, 123, 37), 1);
        DrawPackPurchase(new Rect(834, 181, 123, 37), 5);
        DrawPackPurchase(new Rect(965, 181, 141, 37), 10);

        var pack = new Rect(705, 220, 53, 59);
        bool canOpen = run.Packs > 0 && run.MarketRemaining == 0 && !IsMarketRevealing;
        if (DrawMetalButton(new Rect(766, 230, 294, 39), "판매용 카드팩 1개 열기", Rose, available: canOpen) &&
            run.OpenForMarket())
        {
            lastMarketOpen = BattleTime;
            marketRevealIndex = -1;
            ScheduleOpeningSound(TowerRun.CardsPerPack);
        }
        if (DrawMetalButton(new Rect(1068, 230, 38, 39), "?", Gold))
            OpenMarketOdds();

        bool ready = run.Packs > 0 && run.MarketRemaining == 0 && !IsMarketRevealing;
        if (DrawMetalButton(new Rect(702, 414, 405, 46), "탑으로 출발  ·  " + run.Packs + "팩", Gold,
                true, ready) && run.StartExpedition())
        {
            ResetBattleDisplay();
            return;
        }

        if (DrawMetalButton(new Rect(703, 476, 403, 39), "업그레이드", Gold, true))
            OpenMenu(Menu.Upgrades);
        if (DrawMetalButton(new Rect(703, 523, 196, 39), "전투 카드 목록  ·  " + run.PoolSize + "종", Violet))
            OpenPool();
        if (DrawMetalButton(new Rect(909, 523, 197, 39), "판매 카드 목록  ·  " + run.MarketCards.Count + "종", Rose))
            OpenPool(market: true);
        Label(new Rect(705, 575, 397, 27), "전투용 팩은 현재 풀, 판매용 팩은 전체 카드를 사용합니다.",
            13, Muted, TextAnchor.MiddleCenter);

        DrawPackage(pack, false, run.MarketRemaining > 0 || IsMarketRevealing, MarketOpeningElapsed);
        if (run.MarketSales.Count == 0)
            Label(new Rect(706, 300, 396, 63), "판매용 팩을 열고 카드를 뒤집어 판매하세요.", 14, Muted, TextAnchor.MiddleCenter);
        else
        {
            GUI.DrawTexture(new Rect(702, 278, 405, 103), openingCloth);
            DrawMarketReceipt(new Vector2(pack.center.x + 8, pack.y + pack.height * 0.26f));
        }
    }

    private void DrawPackPurchase(Rect rect, int quantity)
    {
        int price = quantity * TowerRun.PackPrice;
        if (DrawMetalButton(rect, quantity + "팩 · " + price + " G", Gold, available: run.Gold >= price))
            run.BuyPacks(quantity);
    }

    private void DrawMarketReceipt(Vector2 origin)
    {
        for (int index = 0; index < run.MarketSales.Count; index++)
        {
            var sale = run.MarketSales[index];
            int rarity = (int)sale.Card.Rarity;
            var slot = new Rect(708 + index * 80, 281, 70, 98);
            if (IsMarketOpening)
            {
                DrawDealingCard(slot, origin, index, TowerRun.CardsPerPack, MarketOpeningElapsed, true);
                continue;
            }
            if (!run.IsMarketRevealed(index))
            {
                DrawCardBack(slot);
                if (GUI.enabled && openMenu == Menu.None && !IsMarketRevealing)
                {
                    if (slot.Contains(Event.current.mousePosition))
                        DrawCardCorners(slot, Hex(0xffedbc), 6);
                    if (GUI.Button(slot, GUIContent.none, click) && run.SellMarketCard(index))
                    {
                        marketRevealIndex = index;
                        lastMarketFlip = BattleTime;
                        marketRevealDuration = RevealDurations[rarity];
                        marketSoundPending = true;
                        sound.Play(TowerAudio.Cue.Turn);
                    }
                }
                continue;
            }
            if (index == marketRevealIndex && IsMarketRevealing)
            {
                float elapsed = BattleTime - lastMarketFlip;
                var previous = GUI.matrix;
                bool face = TransformCardFlip(slot, elapsed);
                if (face)
                    DrawMarketCardFace(slot, sale);
                else
                    DrawCardBack(slot);
                GUI.matrix = previous;
                if (face)
                    DrawRevealBurst(slot, rarity, RevealBurstProgress(elapsed, marketRevealDuration));
            }
            else
                DrawMarketCardFace(slot, sale);
        }

        float sinceFlip = BattleTime - lastMarketFlip;
        if (marketRevealIndex >= 0 && sinceFlip >= FlipHalfway && sinceFlip < marketRevealDuration + 0.65f)
        {
            var sale = run.MarketSales[marketRevealIndex];
            int rarity = (int)sale.Card.Rarity;
            var payout = new Rect(707, 383, 176, 27);
            DrawFaceFrame(payout, RarityColors[rarity], Gold, 6);
            Label(payout, Rarities[rarity] + "  +" + sale.Gold + " G", 14, RarityColors[rarity], TextAnchor.MiddleCenter);
        }
        else if (run.MarketRemaining > 0 && !IsMarketOpening)
            Label(new Rect(708, 383, 229, 27), "카드를 뒤집어 판매 · " + run.MarketRemaining + "장", 13, Muted);

        Label(new Rect(889, 383, 215, 27), "판매 합계  +" + run.MarketPayout + " G", 15, Gold, TextAnchor.MiddleRight);
    }

    private void DrawMarketCardFace(Rect rect, TowerRun.MarketSale sale)
    {
        var definition = sale.Card.Definition;
        int rarity = (int)sale.Card.Rarity;
        DrawRarityFrame(rect, rarity, ThemeColors[(int)definition.Theme]);
        Label(new Rect(rect.x + 4, rect.y + 6, rect.width - 8, 14), Rarities[rarity], 10,
            RarityColors[rarity], TextAnchor.MiddleCenter);
        DrawArtwork(new Rect(rect.center.x - 16, rect.y + 22, 32, 32), definition, true);
        Label(new Rect(rect.x + 4, rect.y + 56, rect.width - 8, 22), definition.Name,
            10, White, TextAnchor.MiddleCenter, true);
        Label(new Rect(rect.x + 4, rect.y + 77, rect.width - 8, 15), "+" + sale.Gold + " G",
            12, Gold, TextAnchor.MiddleCenter);
    }

    private void DrawBattle()
    {
        int area = run.Area - 1;
        bool boss = run.IsBossFloor;
        Color areaTint = AreaColors[area];
        var battleFrame = new Rect(12, 12, 818, 317);
        GUI.DrawTexture(battleFrame, arenas[area, boss ? 1 : 0]);
        DrawCardCorners(battleFrame, boss ? Gold : areaTint, 14);
        DrawDiamond(48, 39, 11, Hex(0xa86c60));
        DrawDiamond(48, 39, 8, Gold);
        DrawDiamond(48, 39, 4, Hex(0x74496a));
        Label(new Rect(65, 22, 319, 38), "CARD PACK TOWER", 21, Gold);
        DrawSoundToggle(new Rect(389, 25, 92, 30));
        Label(new Rect(475, 22, 326, 38),
            run.Area + "구역  /  " + run.Floor + "층" + (boss ? "  /  보스전" : ""),
            17, boss ? Gold : areaTint, TextAnchor.MiddleRight);

        var footnote = new Rect(206, 287, 430, 20);
        Frame(footnote, Ink, Hex(0x754c58));
        Label(footnote, "카드마다 상태이상 피해  ·  독: 중첩 피해 후 −1  ·  출혈: 중첩 ×2 피해 후 −2",
            12, Muted, TextAnchor.MiddleCenter);

        int areaFloor = (run.Floor - 1) % TowerRun.FloorsPerArea;
        int enemy = area * EnemiesPerArea + areaFloor % EnemiesPerArea;
        DrawFaceFrame(new Rect(76, 81, 215, 79), Mint, areaTint, 6);
        DrawFaceFrame(new Rect(554, 81, 215, 96), boss ? Gold : Rose, areaTint, 6);
        DrawHealth(92, "탐험가", run.Health, TowerRun.MaxHealth, Mint);
        DrawHealth(570, boss ? BossNames[area] : Enemies[enemy], run.EnemyHealth, run.EnemyMaxHealth, boss ? Gold : Rose);
        Label(new Rect(92, 131, 165, 23), "보호막 " + run.Shield, 14, Blue);
        Label(new Rect(570, 131, 184, 23), "카드마다 반격  " + run.EnemyDamage, 13, Rose, TextAnchor.MiddleRight);
        Label(new Rect(570, 151, 184, 21), "독 " + run.EnemyPoison + "    출혈 " + run.EnemyBleed,
            13, Mint, TextAnchor.MiddleRight);

        float elapsed = BattleTime - lastFlip;
        float strike = elapsed < 0.25f && battleHit ? Mathf.Sin(elapsed / 0.25f * Mathf.PI) * 30 : 0;
        float heroOffset = Mathf.Round(strike);
        float counter = enemyActed && elapsed >= 0.12f && elapsed < 0.34f
            ? Mathf.Sin((elapsed - 0.12f) / 0.22f * Mathf.PI) * 21 : 0;
        float enemyOffset = Mathf.Round(strike / 2 - counter);
        Rect enemyRect = boss ? new Rect(588 + enemyOffset, 172, 154, 108)
            : new Rect(602 + enemyOffset, 172, 126, 108);
        DrawGroundShadow(187 + heroOffset, 279, 42);
        DrawGroundShadow(enemyRect.center.x, 279, boss ? 62 : 47);
        GUI.DrawTexture(new Rect(124 + heroOffset, 172, 126, 108), hero);
        GUI.DrawTexture(enemyRect, boss ? bosses[area] : monsters[enemy]);
        if (elapsed < 0.30f && battleHit)
            DrawImpact(enemyRect.x + 12, 221, battleColor, elapsed / 0.30f);
        if (counter > 0)
            DrawImpact(255 + heroOffset, 227, Rose, (elapsed - 0.12f) / 0.22f);
        if (elapsed < 1.15f)
        {
            var notice = new Rect(335, 164 - Mathf.Round(elapsed * 15), 172, 36);
            DrawFaceFrame(notice, battleColor, areaTint, 6);
            Label(notice, battleText, 18, battleColor, TextAnchor.MiddleCenter);
        }
        if (enemyActed && elapsed >= 0.12f && elapsed < 1.15f)
            Label(new Rect(303, 198, 236, 20), enemyActionText, 14, Rose, TextAnchor.MiddleCenter);
        if (IsRevealing && revealedIndex >= 0)
        {
            int rarity = (int)run.Cards[revealedIndex].Rarity;
            if (rarity >= (int)TowerCards.Rarity.Epic && elapsed >= revealDuration * 0.40f)
            {
                var banner = new Rect(359, 221, 124, 31);
                Frame(banner, Ink, RarityColors[rarity]);
                Label(banner, Rarities[rarity], 19, RarityColors[rarity], TextAnchor.MiddleCenter);
            }
        }
    }

    private void DrawHealth(int x, string name, int health, int maxHealth, Color color)
    {
        Label(new Rect(x, 87, 184, 24), name, 16, White);
        Label(new Rect(x, 87, 184, 24), health + " / " + maxHealth, 13, color, TextAnchor.MiddleRight);
        Frame(new Rect(x, 114, 184, 13), Ink, Hex(0x74516a));
        int fill = Mathf.RoundToInt(178f * health / maxHealth);
        Fill(new Rect(x + 3, 117, fill, 7), Color.Lerp(Ink, color, 0.75f));
        Fill(new Rect(x + 3, 117, fill, 2), color);
        for (int position = 22; position < fill; position += 22)
            Fill(new Rect(x + 3 + position, 119, 1, 5), Color.Lerp(Ink, color, 0.45f));
    }

    private static void DrawGroundShadow(float x, float y, int width)
    {
        Color shadow = new Color(0.04f, 0.02f, 0.09f, 0.78f);
        Fill(new Rect(x - width / 2f, y - 2, width, 5), shadow);
        Fill(new Rect(x - width / 2f + 7, y - 5, width - 14, 11), shadow);
    }

    private static void DrawImpact(float x, float y, Color color, float progress)
    {
        color.a = 1 - progress;
        float spread = Mathf.Round(8 + 18 * progress);
        DrawDiamond(x, y, 8, color);
        Fill(new Rect(x - spread, y + 8, 5, 5), color);
        Fill(new Rect(x + spread, y - 13, 5, 5), color);
        Fill(new Rect(x + 2, y - spread, 4, 4), color);
    }

    private void DrawCards()
    {
        GUI.DrawTexture(new Rect(12, 341, 818, 287), supplyBackdrop);
        DrawAutomationToggle(new Rect(27, 554, 153, 29), TowerRun.Upgrade.AutoOpen, run.AutoOpenEnabled);
        DrawAutomationToggle(new Rect(27, 587, 153, 29), TowerRun.Upgrade.AutoFlip, run.AutoFlipEnabled);

        var pack = new Rect(31, 347, 146, 204);
        bool canOpen = GUI.enabled && run.Packs > 0 && !run.HasCards && !IsRevealing;
        bool hovered = canOpen && pack.Contains(Event.current.mousePosition);
        if (canOpen && GUI.Button(pack, GUIContent.none, click))
            OpenPack();

        bool carton = run.HasCards ? run.Cards.Count > TowerRun.CardsPerPack :
            run.Has(TowerRun.Upgrade.Carton) && run.Packs > 1;
        var art = new Rect(pack.x, pack.y - (hovered && !run.HasCards ? 3 : 0), pack.width, pack.height);
        DrawPackage(art, carton, run.HasCards, OpeningElapsed);
        var stock = new Rect(pack.x + 3, pack.y + 5, 94, 20);
        Frame(stock, Ink, Hex(0xa37155));
        Label(stock, "미개봉 " + run.Packs + "팩", 12, Gold, TextAnchor.MiddleCenter);

        var mat = new Rect(189, 348, 633, 271);
        Fill(mat, new Color(0.11f, 0.063f, 0.09f, 0.38f));
        GUI.DrawTexture(mat, openingCloth);

        bool compact = run.Cards.Count > TowerRun.CardsPerPack;
        int columns = compact ? TowerRun.CardsPerPack * 2 : TowerRun.CardsPerPack;
        int rows = Mathf.Max(1, (run.Cards.Count + columns - 1) / columns);
        float cardWidth = compact ? 56 : 116;
        float cardHeight = Mathf.Round(cardWidth * pack.height / pack.width);
        float horizontalGap = compact ? 6 : 7;
        const float RowGap = 12;
        float gridWidth = columns * cardWidth + (columns - 1) * horizontalGap;
        float gridHeight = rows * cardHeight + (rows - 1) * RowGap;
        float left = Mathf.Round(mat.center.x - gridWidth / 2);
        float top = Mathf.Round(mat.center.y - gridHeight / 2);
        bool opening = IsOpening;
        float elapsed = OpeningElapsed;
        var origin = new Vector2(art.center.x + 17, art.y + art.height * 0.26f);
        for (int index = 0; index < run.Cards.Count; index++)
        {
            int row = index / columns;
            int column = index % columns;
            var slot = new Rect(left + column * (cardWidth + horizontalGap),
                top + row * (cardHeight + RowGap), cardWidth, cardHeight);
            if (opening)
                DrawDealingCard(slot, origin, index, run.Cards.Count, elapsed, compact);
            else
                DrawCard(slot, index, compact);
        }
    }

    private static float DealStart(int index, int cardCount) =>
        TearDuration + index * (cardCount > TowerRun.CardsPerPack ? 0.065f : 0.14f);

    private static float DealEnd(int cardCount) => DealStart(cardCount - 1, cardCount) + CardFlightDuration;

    private void DrawPackage(Rect rect, bool carton, bool opened, float elapsed)
    {
        int format = carton ? 1 : 0;
        if (!opened)
        {
            DrawPackageSprite(rect, format, TowerCardArt.PackagePart.Sealed);
            return;
        }

        const float SplitAt = 0.09f;
        if (elapsed < SplitAt)
        {
            rect.x += Mathf.Round(Mathf.Sin(elapsed * 94) * 3);
            DrawPackageSprite(rect, format, TowerCardArt.PackagePart.Sealed);
            return;
        }

        DrawPackageSprite(rect, format, TowerCardArt.PackagePart.Cracked);
        float tear = Mathf.Clamp01((elapsed - SplitAt) / 0.43f);
        if (tear >= 1)
            return;

        Color previous = GUI.color;
        GUI.color = new Color(1, 1, 1, Mathf.Min(1, (1 - tear) * 2));
        rect.x += Mathf.Round(tear * rect.width * 0.17f);
        rect.y -= Mathf.Round(Mathf.Sin(tear * Mathf.PI * 0.75f) * rect.height * 0.065f);
        DrawPackageSprite(rect, format, TowerCardArt.PackagePart.TornStrip);
        GUI.color = previous;
        DrawImpact(rect.center.x - 16, rect.y + rect.height * 0.25f, Gold, tear);
    }

    private void DrawPackageSprite(Rect rect, int format, TowerCardArt.PackagePart part)
    {
        var crop = format == 0 ? new Rect(4f / 32, 0, 24f / 32, 1) : new Rect(2f / 32, 0, 28f / 32, 1);
        GUI.DrawTextureWithTexCoords(rect, packages[format, (int)part], crop);
    }

    private void DrawDealingCard(Rect slot, Vector2 origin, int index, int cardCount, float elapsed, bool compact)
    {
        float age = elapsed - DealStart(index, cardCount);
        if (age < 0)
            return;

        float flight = Mathf.Clamp01(age / CardFlightDuration);
        float approach = 1 - (1 - flight) * (1 - flight);
        Vector2 center = Vector2.Lerp(origin, slot.center, approach);
        center.y -= Mathf.Sin(flight * Mathf.PI) * (compact ? 15 : 21);
        float width = Mathf.Lerp(31, slot.width, approach);
        float height = Mathf.Lerp(43, slot.height, approach);
        var dealt = new Rect(Mathf.Round(center.x - width / 2), Mathf.Round(center.y - height / 2),
            Mathf.Round(width), Mathf.Round(height));
        if (flight < 1)
            Fill(new Rect(dealt.x + 4, dealt.y + 5, dealt.width, dealt.height), new Color(0.08f, 0.03f, 0.09f, 0.58f));
        DrawCardBack(dealt);
    }

    private void DrawAutomationToggle(Rect rect, TowerRun.Upgrade upgrade, bool enabled)
    {
        bool unlocked = run.Has(upgrade);
        bool interactive = GUI.enabled && unlocked;
        bool hovered = interactive && rect.Contains(Event.current.mousePosition);
        Color lamp = enabled ? Mint : unlocked ? Hex(0xe4a771) : Muted;
        Color rim = hovered ? Gold : Hex(0x9b6c60);
        Frame(rect, hovered ? Hex(0x523148) : Hex(0x312035), rim);
        DrawCardCorners(rect, rim, 6);
        GUI.DrawTexture(new Rect(rect.x + 7, rect.y + 4, 21, 21), upgradeIcons[(int)upgrade]);
        Label(new Rect(rect.x + 33, rect.y, 73, rect.height), UpgradeNames[(int)upgrade], 12, unlocked ? White : Muted);
        var status = new Rect(rect.xMax - 43, rect.y + 5, 36, 19);
        Frame(status, Ink, Color.Lerp(Edge, lamp, 0.66f));
        string state = unlocked ? (enabled ? "ON" : "OFF") : "잠김";
        Label(status, state, 10, lamp, TextAnchor.MiddleCenter);
        if (interactive && GUI.Button(rect, GUIContent.none, click))
            run.SetAutomation(upgrade, !enabled);
    }

    private void DrawCard(Rect slot, int index, bool compact)
    {
        if (!run.IsRevealed(index))
        {
            DrawCardBack(slot);
            if (GUI.enabled && !IsRevealing && slot.Contains(Event.current.mousePosition))
                DrawCardCorners(slot, Hex(0xffedbc), compact ? 5 : 8);
            if (GUI.enabled && !IsRevealing && GUI.Button(slot, GUIContent.none, click))
                FlipCard(index);
            return;
        }

        var card = run.Cards[index];
        if (index != revealedIndex || !IsRevealing)
        {
            DrawCardFace(slot, card, compact);
            if (compact && slot.Contains(Event.current.mousePosition))
                hoveredCard = card;
            return;
        }

        float elapsed = BattleTime - lastFlip;
        var previous = GUI.matrix;
        bool showFace = TransformCardFlip(slot, elapsed);
        if (showFace)
            DrawCardFace(slot, card, compact);
        else
            DrawCardBack(slot);
        GUI.matrix = previous;

        if (showFace)
            DrawRevealBurst(slot, (int)card.Rarity, RevealBurstProgress(elapsed, revealDuration));
    }

    private static bool TransformCardFlip(Rect slot, float elapsed)
    {
        float turn = Mathf.Clamp01(elapsed / (FlipHalfway * 2));
        float width = Mathf.Max(0.06f, Mathf.Abs(Mathf.Cos(turn * Mathf.PI)));
        GUI.matrix = GUI.matrix * Matrix4x4.Translate(new Vector3(slot.center.x, 0, 0)) *
            Matrix4x4.Scale(new Vector3(width, 1, 1)) * Matrix4x4.Translate(new Vector3(-slot.center.x, 0, 0));
        return elapsed >= FlipHalfway;
    }

    private static float RevealBurstProgress(float elapsed, float duration) =>
        Mathf.Clamp01((elapsed - FlipHalfway) / (duration - FlipHalfway));

    private void DrawCardBack(Rect slot) => GUI.DrawTexture(slot, cardBack);

    private static void DrawCardCorners(Rect rect, Color color, int length)
    {
        for (int vertical = 0; vertical < 2; vertical++)
        for (int horizontal = 0; horizontal < 2; horizontal++)
        {
            float x = horizontal == 0 ? rect.x + 2 : rect.xMax - 2 - length;
            float y = vertical == 0 ? rect.y + 2 : rect.yMax - 2 - length;
            Fill(new Rect(x, vertical == 0 ? y : y + length - 2, length, 2), color);
            Fill(new Rect(horizontal == 0 ? x : x + length - 2, y, 2, length), color);
        }
    }

    private static void DrawRevealBurst(Rect slot, int rarity, float progress)
    {
        Color light = RarityColors[rarity];
        light.a = 0.20f * (1 - progress);
        Fill(slot, light);
        if (rarity == 0)
            return;

        light.a = 0.9f * (1 - progress);
        float spread = Mathf.Lerp(1, 8, progress);
        int count = 4 * (rarity + 1);
        for (int i = 0; i < count; i++)
        {
            float angle = i * (2 * Mathf.PI / count) + progress * 0.32f;
            float x = Mathf.Round(slot.center.x + Mathf.Cos(angle) * (slot.width / 2 + spread));
            float y = Mathf.Round(slot.center.y + Mathf.Sin(angle) * (slot.height / 2 + spread));
            Fill(new Rect(x, y, 2 + rarity, 2 + rarity), light);
        }

        if (rarity == (int)TowerCards.Rarity.Legendary)
        {
            Fill(new Rect(slot.x - spread, slot.y - spread, slot.width + 2 * spread, 2), light);
            Fill(new Rect(slot.x - spread, slot.yMax + spread, slot.width + 2 * spread, 2), light);
        }
    }

    private void DrawCardFace(Rect slot, TowerRun.Card card, bool compact)
    {
        int theme = (int)card.Definition.Theme;
        var themeColor = ThemeColors[theme];
        int rarity = (int)card.Rarity;
        var tint = RarityColors[rarity];
        DrawRarityFrame(slot, rarity, themeColor);
        if (compact)
        {
            Label(new Rect(slot.x + 5, slot.y + 5, slot.width - 10, 12),
                Rarities[rarity], 10, tint, TextAnchor.MiddleCenter);
            DrawArtwork(new Rect(slot.center.x - 15, slot.y + 19, 30, 30), card.Definition, true);
            Label(new Rect(slot.x + 4, slot.y + 51, slot.width - 8, 23),
                card.Definition.Name, 10, White, TextAnchor.MiddleCenter, true);
            return;
        }

        Label(new Rect(slot.x + 8, slot.y + 9, slot.width - 16, 15),
            Themes[theme] + "  ·  " + Rarities[rarity], 12, tint, TextAnchor.MiddleCenter);
        DrawArtwork(new Rect(slot.center.x - 38, slot.y + 26, 76, 49), card.Definition);
        Label(new Rect(slot.x + 6, slot.y + 77, slot.width - 12, 22),
            card.Definition.Name, 14, White, TextAnchor.MiddleCenter);
        Fill(new Rect(slot.x + 8, slot.y + 102, slot.width - 16, 1), themeColor);
        Label(new Rect(slot.x + 9, slot.y + 107, slot.width - 18, 49),
            card.Rule, 12, White, TextAnchor.UpperCenter, true);
    }

    private void DrawCardTooltip(TowerRun.Card card)
    {
        int theme = (int)card.Definition.Theme;
        var rect = new Rect(238, 234, 368, 88);
        Frame(rect, Ink, ThemeColors[theme]);
        DrawArtwork(new Rect(rect.x + 12, rect.y + 14, 60, 60), card.Definition, true);
        Label(new Rect(rect.x + 84, rect.y + 6, rect.width - 96, 22),
            card.Definition.Name + "  ·  " + Rarities[(int)card.Rarity], 16, ThemeColors[theme]);
        Label(new Rect(rect.x + 84, rect.y + 34, rect.width - 96, 46),
            card.Rule, 15, White, TextAnchor.UpperLeft, true);
    }

    private static void DrawFaceFrame(Rect rect, Color rarity, Color theme, int cornerSize)
    {
        Frame(rect, Hex(0x21182f), rarity);
        Frame(new Rect(rect.x + 4, rect.y + 4, rect.width - 8, rect.height - 8),
            Color.Lerp(Ink, theme, 0.12f), Color.Lerp(Ink, theme, 0.49f));
        DrawCardCorners(rect, Hex(0xe9bb78), cornerSize);
    }

    private void DrawRarityFrame(Rect rect, int rarity, Color theme)
    {
        var interior = new Rect(rect.x + 3, rect.y + 3, rect.width - 6, rect.height - 6);
        Fill(interior, Color.Lerp(Ink, theme, 0.17f));
        GUI.DrawTexture(rect, rarityFrames[rarity]);
        if (rarity == (int)TowerCards.Rarity.Legendary)
            DrawLegendaryFoil(interior, 0.39f);
    }

    private void DrawArtwork(Rect rect, TowerCards.Definition card, bool thumbnail = false)
    {
        if (thumbnail)
            GUI.DrawTextureWithTexCoords(rect, cardArt[card.Art], new Rect(5f / 28, 0, 18f / 28, 1));
        else
            GUI.DrawTexture(rect, cardArt[card.Art]);
        if (card.IsLegendary)
            DrawLegendaryFoil(rect, 0.57f);
    }

    private void DrawLegendaryFoil(Rect rect, float opacity)
    {
        Color previous = GUI.color;
        Color tint = previous;
        tint.a *= opacity;
        GUI.color = tint;
        float slide = Mathf.Repeat(Time.unscaledTime * 0.18f + rect.x * 0.001f, 1f);
        GUI.DrawTextureWithTexCoords(rect, legendaryFoil, new Rect(slide, 0, 1, 1));
        GUI.color = previous;
    }

    private void DrawSidebar()
    {
        GUI.DrawTexture(new Rect(842, 12, 286, 419), logParchment);
        Color ink = Hex(0x49302c);
        Color rule = Hex(0xb28360);
        Label(new Rect(867, 42, 236, 30), "카드 사용 로그", 18, ink, TextAnchor.MiddleCenter);
        DrawDiamond(877, 56, 4, rule);
        DrawDiamond(1093, 56, 4, rule);
        Fill(new Rect(870, 73, 230, 2), rule);
        if (history.Count == 0)
            Label(new Rect(870, 87, 230, 39), "카드를 뒤집으면 기록됩니다.", 14, ink, TextAnchor.MiddleCenter);
        for (int i = 0; i < history.Count; i++)
        {
            var log = history[i];
            var rect = new Rect(870, 79 + 53 * i, 230, 53);
            DrawDiamond(rect.x + 5, rect.y + 13, 3, log.Color);
            Label(new Rect(rect.x + 16, rect.y + 1, 213, 22), log.Title, 15, log.Color);
            Label(new Rect(rect.x + 16, rect.y + 23, 213, 27), log.Detail, 11, ink, TextAnchor.UpperLeft, true);
            Fill(new Rect(rect.x + 1, rect.yMax - 2, rect.width - 2, 1), rule);
        }

        DrawFaceFrame(new Rect(842, 443, 286, 185), Hex(0x9b6556), Hex(0x593151), 10);
        DrawResourcePlaque(new Rect(856, 455, 125, 64), true, "보유 골드", run.Gold + " G", Gold);
        DrawResourcePlaque(new Rect(989, 455, 125, 64), false, "현재 층", run.Floor + "F", AreaColors[run.Area - 1]);

        if (DrawMetalButton(new Rect(856, 531, 258, 42), "업그레이드", Gold, true))
            OpenMenu(Menu.Upgrades);
        if (DrawMetalButton(new Rect(856, 580, 258, 36), "등장 카드 목록  ·  " + run.PoolSize + "종", Violet))
            OpenPool();
    }

    private void DrawResourcePlaque(Rect rect, bool coin, string label, string value, Color accent)
    {
        Frame(rect, Hex(0x281a2d), Color.Lerp(Hex(0x653d4c), accent, 0.46f));
        Fill(new Rect(rect.x + 5, rect.y + 5, rect.width - 10, 2), Color.Lerp(Ink, accent, 0.58f));
        DrawCardCorners(rect, Hex(0xc99161), 6);
        Frame(new Rect(rect.x + 9, rect.y + 17, 30, 30), Hex(0x1a1326), Hex(0x6e4654));
        float x = rect.x + 24;
        float y = rect.y + 32;
        if (coin)
        {
            Fill(new Rect(x - 7, y - 10, 14, 20), Hex(0xa06245));
            Fill(new Rect(x - 10, y - 7, 20, 14), Hex(0xa06245));
            Fill(new Rect(x - 8, y - 7, 16, 12), Gold);
            Fill(new Rect(x - 5, y - 8, 10, 3), Hex(0xffecc0));
            Fill(new Rect(x - 2, y - 4, 4, 7), Hex(0xbd784a));
        }
        else
        {
            for (int step = 0; step < 3; step++)
            {
                var block = new Rect(x - 9 + step * 6, y + 4 - step * 6, 6, 4 + step * 6);
                Fill(block, Color.Lerp(Ink, accent, 0.6f));
                Fill(new Rect(block.x, block.y, block.width, 2), accent);
            }
        }

        Label(new Rect(rect.x + 46, rect.y + 9, 70, 22), label, 12, Muted);
        Label(new Rect(rect.x + 46, rect.y + 29, 72, 26), value, 20, accent);
    }

    private bool DrawMetalButton(Rect rect, string title, Color accent, bool primary = false, bool available = true)
    {
        bool enabled = GUI.enabled && available;
        bool hovered = enabled && rect.Contains(Event.current.mousePosition);
        bool pressed = hovered && GUIUtility.hotControl != 0;
        var rim = enabled ? Color.Lerp(Edge, accent, hovered ? 0.96f : 0.68f) : Edge;
        var face = Color.Lerp(Hex(0x291a32), accent, hovered ? 0.26f : primary ? 0.15f : 0.09f);
        Frame(rect, face, rim);
        Fill(new Rect(rect.x + 5, rect.y + 4, rect.width - 10, 2), Color.Lerp(face, rim, 0.63f));
        Fill(new Rect(rect.x + 4, rect.yMax - 6, rect.width - 8, 3), Hex(0x1b1224));
        DrawCardCorners(rect, rim, primary ? 11 : 7);
        if (primary)
        {
            float y = rect.center.y + (pressed ? 2 : 0);
            DrawDiamond(rect.x + 24, y, 8, rim);
            DrawDiamond(rect.x + 24, y, 4, Hex(0x805144));
            DrawDiamond(rect.xMax - 24, y, 8, rim);
            DrawDiamond(rect.xMax - 24, y, 4, Hex(0x805144));
        }
        var labelRect = new Rect(rect.x, rect.y + (pressed ? 2 : 0), rect.width, rect.height);
        Label(labelRect, title, primary ? 18 : 15, enabled ? accent : Muted, TextAnchor.MiddleCenter);
        return enabled && GUI.Button(rect, GUIContent.none, click);
    }

    private void DrawOverlay()
    {
        Fill(new Rect(0, 0, Width, Height), new Color(0.04f, 0.03f, 0.08f, 0.87f));
        if (openMenu == Menu.MarketOdds)
        {
            DrawMarketOdds();
            return;
        }
        if (openMenu == Menu.CardPool)
        {
            DrawPoolMenu();
            return;
        }

        if (run.ChoosingCards)
        {
            DrawFloorReward();
            return;
        }

        if (run.IsOver)
        {
            Color tint = run.Cleared ? Gold : Rose;
            Frame(new Rect(365, 210, 410, 218), Panel, tint);
            Label(new Rect(365, 231, 410, 54), run.Cleared ? "탑 최종 클리어" : "탐험 종료",
                27, tint, TextAnchor.MiddleCenter);
            string summary = run.Cleared ? "3구역 보스 전원 격파" : "도달한 층  " + run.Floor + "F";
            Label(new Rect(365, 284, 410, 45), summary, 18, White, TextAnchor.MiddleCenter);
            if (DrawMetalButton(new Rect(460, 346, 220, 54), "준비 거점으로", Gold, true))
                run.ReturnToPreparation();
            return;
        }

        DrawUpgradeMenu();
    }

    private void OpenMarketOdds()
    {
        bool hasLegendary = run.HasMarketLegendary;
        System.Array.Clear(marketFirstOdds, 0, marketFirstOdds.Length);
        System.Array.Clear(marketLastOdds, 0, marketLastOdds.Length);
        for (int roll = 0; roll < 100; roll++)
        {
            marketFirstOdds[(int)TowerRun.RollPackRarity(roll, false, hasLegendary)]++;
            marketLastOdds[(int)TowerRun.RollPackRarity(roll, true, hasLegendary)]++;
        }
        OpenMenu(Menu.MarketOdds);
    }

    private void DrawMarketOdds()
    {
        DrawFaceFrame(new Rect(242, 115, 656, 410), Hex(0xc58e66), Hex(0x724457), 14);
        Frame(new Rect(262, 135, 616, 56), Hex(0x38243e), Hex(0x956258));
        DrawDiamond(286, 162, 8, Gold);
        Label(new Rect(305, 141, 322, 43), "판매용 팩 확률과 가격", 22, Gold);
        Label(new Rect(652, 141, 210, 43), "팩 1개  " + TowerRun.PackPrice + " G",
            16, Gold, TextAnchor.MiddleRight);
        Label(new Rect(265, 198, 610, 22), "앞의 네 장은 각 장 기준이며, 마지막 장은 일반 확률이 희귀에 합쳐집니다.",
            13, Muted);

        Frame(new Rect(264, 228, 612, 31), Hex(0x302039), Hex(0x91635d));
        Label(new Rect(276, 228, 100, 31), "등급", 14, White);
        Label(new Rect(374, 228, 116, 31), "첫 4장", 14, White, TextAnchor.MiddleCenter);
        Label(new Rect(494, 228, 116, 31), "마지막 장", 14, Gold, TextAnchor.MiddleCenter);
        Label(new Rect(618, 228, 108, 31), "기본 판매가", 14, White, TextAnchor.MiddleCenter);
        Label(new Rect(733, 228, 128, 31), "시세 범위", 14, White, TextAnchor.MiddleCenter);

        for (int index = 0; index < Rarities.Length; index++)
        {
            var rarity = (TowerCards.Rarity)index;
            int price = TowerRun.MarketPrice(rarity, 0);
            int low = TowerRun.MarketPrice(rarity, -1);
            int high = TowerRun.MarketPrice(rarity, 1);
            int y = 264 + index * 37;
            Frame(new Rect(264, y, 612, 32), Hex(0x21182e), Color.Lerp(Edge, RarityColors[index], 0.32f));
            Label(new Rect(276, y, 100, 32), Rarities[index], 15, RarityColors[index]);
            Label(new Rect(374, y, 116, 32), marketFirstOdds[index] + "%", 15, White, TextAnchor.MiddleCenter);
            Label(new Rect(494, y, 116, 32), marketLastOdds[index] + "%", 15, Gold, TextAnchor.MiddleCenter);
            Label(new Rect(618, y, 108, 32), price + " G", 15, White, TextAnchor.MiddleCenter);
            Label(new Rect(733, y, 128, 32), low == high ? "고정" : low + "–" + high + " G",
                14, Muted, TextAnchor.MiddleCenter);
        }

        string poolNote = run.HasMarketLegendary ? "판매용 팩은 처음부터 전설을 포함한 전체 카드가 등장합니다." :
            "전설이 풀에 없으면 전설 1%는 첫 4장에서 일반, 마지막 장에서 희귀로 바뀝니다.";
        Label(new Rect(266, 417, 606, 27), poolNote, 13, Muted);
        if (DrawMetalButton(new Rect(733, 461, 141, 43), "닫기", Violet))
            CloseMenu();
    }

    private void DrawUpgradeMenu()
    {
        DrawFaceFrame(new Rect(248, 74, 644, 492), Hex(0xc68f63), Hex(0x764367), 16);
        var header = new Rect(268, 94, 604, 54);
        Frame(header, Hex(0x38243e), Hex(0x946256));
        DrawCardCorners(header, Hex(0xe9bb78), 9);
        DrawDiamond(295, 120, 10, Gold);
        DrawDiamond(295, 120, 5, Hex(0x90566d));
        Label(new Rect(317, 95, 256, 50), "업그레이드", 27, Gold);
        Frame(new Rect(715, 104, 142, 34), Ink, Hex(0x975c4e));
        DrawDiamond(732, 120, 6, Gold);
        Label(new Rect(745, 104, 101, 34), run.Gold + " G", 19, Gold, TextAnchor.MiddleRight);

        for (int i = 0; i < UpgradeNames.Length; i++)
        {
            var upgrade = (TowerRun.Upgrade)i;
            Color accent = UpgradeColors[i];
            int cost = TowerRun.Cost(upgrade);
            bool owned = run.Has(upgrade);
            int y = 162 + i * 78;
            var row = new Rect(268, y, 604, 68);
            Frame(row, Color.Lerp(Ink, accent, 0.10f), Hex(0x714b5e));
            Fill(new Rect(row.x + 3, row.y + 3, 3, row.height - 6), accent);
            Frame(new Rect(280, y + 7, 54, 54), Hex(0x21152b), Color.Lerp(Edge, accent, 0.60f));
            GUI.DrawTexture(new Rect(283, y + 10, 48, 48), upgradeIcons[i]);
            Label(new Rect(348, y + 7, 350, 26), UpgradeNames[i], 19, White);
            Label(new Rect(348, y + 33, 350, 26), UpgradeDetails[i], 14, Muted);
            if (DrawMetalButton(new Rect(711, y + 13, 146, 42), owned ? "해금 완료" : cost + " G",
                    owned ? Mint : Gold, available: !owned && run.Gold >= cost))
                run.Buy(upgrade);
        }

        Fill(new Rect(270, 484, 600, 2), Hex(0x81555b));
        if (DrawMetalButton(new Rect(660, 498, 211, 47),
                run.InTower ? "전투로 돌아가기" : "준비로 돌아가기", Violet, true))
            CloseMenu();
    }

    private void OpenPool(bool market = false)
    {
        showingMarketPool = market;
        shownPool.Clear();
        shownPool.AddRange(market ? run.MarketCards : run.AvailableCards());
        poolPage = 0;
        OpenMenu(Menu.CardPool);
    }

    private void OpenMenu(Menu menu)
    {
        menuOpenedAt = Time.unscaledTime;
        openMenu = menu;
    }

    private void CloseMenu()
    {
        pausedTime += Time.unscaledTime - menuOpenedAt;
        openMenu = Menu.None;
    }

    private void DrawPoolMenu()
    {
        DrawFaceFrame(new Rect(104, 23, 932, 594), Hex(0xc48e66), Hex(0x644178), 16);
        var header = new Rect(123, 41, 894, 61);
        Frame(header, Hex(0x392541), Hex(0x966452));
        DrawCardCorners(header, Hex(0xe9bb78), 10);
        DrawDiamond(148, 67, 9, Gold);
        DrawDiamond(148, 67, 4, Hex(0x9a6787));
        string title = showingMarketPool ? "판매 카드 목록" : "전투 카드 목록";
        Label(new Rect(169, 48, 540, 28), title + "  ·  " + shownPool.Count + "종", 24, Gold);
        string detail = showingMarketPool ? "판매용 팩에 나오는 전체 카드와 기본 등급 효과" :
            "다음 전투 팩에 나올 수 있는 카드와 기본 등급 효과";
        Label(new Rect(169, 77, 610, 18), detail, 13, Muted);
        if (DrawMetalButton(new Rect(830, 52, 170, 38),
                run.ChoosingCards ? "선택으로 돌아가기" : "닫기", Violet))
        {
            CloseMenu();
            return;
        }

        int first = poolPage * PoolPageSize;
        int end = Mathf.Min(first + PoolPageSize, shownPool.Count);
        for (int index = first; index < end; index++)
        {
            int slot = index - first;
            var tile = new Rect(126 + slot % 3 * 300, 117 + slot / 3 * 225, 288, 211);
            DrawPoolCard(tile, new TowerRun.Card(shownPool[index], run.InTower ? run.Floor : 1));
        }

        int pageCount = Mathf.Max(1, (shownPool.Count + PoolPageSize - 1) / PoolPageSize);
        if (DrawMetalButton(new Rect(376, 568, 122, 36), "이전", Violet, available: poolPage > 0))
            poolPage--;
        var page = new Rect(516, 568, 108, 36);
        Frame(page, Ink, Hex(0x80535e));
        Label(page, (poolPage + 1) + " / " + pageCount, 15, Gold, TextAnchor.MiddleCenter);
        if (DrawMetalButton(new Rect(642, 568, 122, 36), "다음", Violet, available: poolPage + 1 < pageCount))
            poolPage++;
    }

    private void DrawPoolCard(Rect rect, TowerRun.Card card)
    {
        var definition = card.Definition;
        var theme = (int)definition.Theme;
        Color themeColor = ThemeColors[theme];
        DrawRarityFrame(rect, (int)card.Rarity, themeColor);

        var artWindow = new Rect(rect.x + 13, rect.y + 12, rect.width - 26, 89);
        Frame(artWindow, Color.Lerp(Ink, themeColor, 0.12f), Color.Lerp(Edge, themeColor, 0.45f));
        DrawArtwork(new Rect(rect.center.x - 63, rect.y + 16, 126, 81), definition);
        Label(new Rect(artWindow.x + 8, artWindow.y + 6, 59, 23), Themes[theme], 12, themeColor);
        Label(new Rect(rect.x + 14, rect.y + 103, rect.width - 28, 27),
            definition.Name, 18, White, TextAnchor.MiddleCenter);

        int badgeCount = 0;
        for (int rarity = 0; rarity < Rarities.Length; rarity++)
            if (definition.Allows((TowerCards.Rarity)rarity))
                badgeCount++;

        float badgeX = rect.center.x - (badgeCount * 56 - 6) / 2f;
        for (int rarity = 0; rarity < Rarities.Length; rarity++)
        {
            if (!definition.Allows((TowerCards.Rarity)rarity))
                continue;

            Color tint = RarityColors[rarity];
            var badge = new Rect(badgeX, rect.y + 132, 50, 21);
            Frame(badge, Color.Lerp(Ink, tint, 0.13f), Color.Lerp(Edge, tint, 0.63f));
            Label(badge, Rarities[rarity], 12, tint, TextAnchor.MiddleCenter);
            badgeX += 56;
        }

        Fill(new Rect(rect.x + 16, rect.y + 159, rect.width - 32, 1), Color.Lerp(Edge, themeColor, 0.42f));
        Label(new Rect(rect.x + 15, rect.y + 165, rect.width - 30, 39),
            card.Rule, 14, White, TextAnchor.UpperCenter, true);
    }

    private void DrawFloorReward()
    {
        bool choosingReward = run.RewardChoices.Count > 0;
        Frame(new Rect(245, 106, 650, choosingReward ? 478 : 428), Panel, Gold);
        Label(new Rect(271, 124, 599, 32), run.ClearedFloor + "층 클리어", 19, Gold);

        if (choosingReward)
        {
            Label(new Rect(271, 158, 599, 38), "새 카드 1장 선택", 27, White);
            Label(new Rect(271, 198, 599, 26), "선택한 카드가 다음에 여는 팩부터 등장합니다.", 15, Muted);
            for (int index = 0; index < run.RewardChoices.Count; index++)
            {
                var definition = run.RewardChoices[index];
                var rect = new Rect(271 + 200 * index, 240, 198 - 8, 208);
                DrawRewardCard(rect, new TowerRun.Card(definition, run.Floor));
                string action = run.OwnsCard(definition) ? "등장 확률 높이기" : "카드 획득";
                if (DrawButton(new Rect(rect.x, 459, rect.width, 49), action,
                        RarityColors[(int)definition.BaseRarity]))
                {
                    run.ClaimReward(index);
                    nextAction = BattleTime + 0.6f;
                    return;
                }
            }
            if (DrawButton(new Rect(655, 523, 206, 40), "등장 카드 목록  ·  " + run.PoolSize + "종", Violet))
                OpenPool();
            return;
        }

        var removals = run.RemovalChoices;
        Label(new Rect(271, 158, 599, 38), "제거할 카드 1장 선택", 27, White);
        Label(new Rect(271, 198, 599, 26), "한 장을 제거해야 다음 층으로 갈 수 있습니다.", 15, Muted);
        int startX = (Width - (removals.Count * 200 - 8)) / 2;
        for (int index = 0; index < removals.Count; index++)
        {
            var rect = new Rect(startX + index * 200, 240, 192, 208);
            DrawRewardCard(rect, removals[index]);
            if (DrawButton(new Rect(rect.x, 459, rect.width, 49), "이 카드 제거", Rose) && run.RemoveCard(index))
            {
                nextAction = BattleTime + 0.6f;
                return;
            }
        }
    }

    private void DrawRewardCard(Rect rect, TowerRun.Card card)
    {
        int theme = (int)card.Definition.Theme;
        int rarity = (int)card.Rarity;
        var themeColor = ThemeColors[theme];
        var rarityColor = RarityColors[rarity];
        DrawRarityFrame(rect, rarity, themeColor);
        Label(new Rect(rect.x + 8, rect.y + 13, rect.width - 16, 22),
            Themes[theme] + "  ·  " + AllowedRarityLabel(card.Definition), 14, rarityColor, TextAnchor.MiddleCenter);
        DrawArtwork(new Rect(rect.x + 12, rect.y + 38, rect.width - 24, 77), card.Definition);
        Label(new Rect(rect.x + 8, rect.y + 118, rect.width - 16, 27),
            card.Definition.Name, 20, White, TextAnchor.MiddleCenter);
        Fill(new Rect(rect.x + 14, rect.y + 147, rect.width - 28, 1), themeColor);
        Label(new Rect(rect.x + 11, rect.y + 153, rect.width - 22, 49),
            card.Rule, 14, White, TextAnchor.UpperCenter, true);
    }

    private static string AllowedRarityLabel(TowerCards.Definition card)
    {
        var labels = new List<string>(Rarities.Length);
        for (int index = 0; index < Rarities.Length; index++)
            if (card.Allows((TowerCards.Rarity)index))
                labels.Add(Rarities[index]);

        return string.Join(" / ", labels);
    }

    private bool DrawButton(Rect rect, string title, Color accent, bool available = true)
    {
        bool enabled = available && GUI.enabled;
        bool hovered = enabled && rect.Contains(Event.current.mousePosition);
        Frame(rect, hovered ? Hex(0x493457) : Hex(0x302440), enabled ? accent : Edge);
        if (title.Length > 0)
            Label(rect, title, 16, enabled ? accent : Muted, TextAnchor.MiddleCenter);
        return enabled && GUI.Button(rect, GUIContent.none, click);
    }

    private void Label(Rect rect, string value, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft, bool wrap = false)
    {
        var key = (size, color, anchor, wrap);
        if (!styles.TryGetValue(key, out GUIStyle style))
        {
            style = new GUIStyle(GUIStyle.none) { font = font, fontSize = size, alignment = anchor, wordWrap = wrap };
            style.normal.textColor = color;
            styles.Add(key, style);
        }

        GUI.Label(rect, value, style);
    }

    private static void Frame(Rect rect, Color fill, Color border)
    {
        Fill(rect, border);
        Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4), fill);
    }

    private static void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private static void DrawDiamond(float x, float y, int radius, Color color)
    {
        for (int offset = -radius; offset <= radius; offset += 3)
        {
            int halfWidth = Mathf.Max(2, radius - Mathf.Abs(offset));
            Fill(new Rect(x - halfWidth, y + offset, halfWidth * 2, 3), color);
        }
    }

    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
}
