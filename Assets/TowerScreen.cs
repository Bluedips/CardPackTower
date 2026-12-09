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
    private static readonly float[] RevealDurations = { 0.26f, 0.40f, 0.57f, 0.86f };
    private static readonly string[] UpgradeNames = { "자동 개봉", "자동 뒤집기", "카톤 개봉", "제거 후보 확장" };
    private static readonly string[] UpgradeDetails = {
        "카드가 모두 사용되면 새 팩을 엽니다.",
        "왼쪽 카드부터 차례로 뒤집습니다.",
        "한 번에 4팩, 총 20장을 펼칩니다.",
        "제거 후보가 1장에서 최대 3장으로 늘어납니다."
    };
    private static readonly string[] Enemies = { "동굴 슬라임", "탑의 박쥐", "뿔 달린 망령" };
    private static readonly string[] BossNames = { "동굴의 왕", "핏빛 날개의 여왕", "탑의 지배자" };
    private static readonly Color[] AreaColors = { Mint, Violet, Rose };

    private readonly List<LogEntry> history = new List<LogEntry>(6);
    private readonly Dictionary<(int, Color, TextAnchor, bool), GUIStyle> styles =
        new Dictionary<(int, Color, TextAnchor, bool), GUIStyle>();
    private TowerRun run;
    private Font font;
    private Texture2D hero;
    private Texture2D[] monsters;
    private Texture2D[] bosses;
    private readonly Dictionary<TowerCards.Artwork, Texture2D> cardArt =
        new Dictionary<TowerCards.Artwork, Texture2D>();
    private GUIStyle click;
    private bool menu;
    private bool poolMenu;
    private int poolPage;
    private const int PoolPageSize = 6;
    private readonly List<TowerCards.Definition> shownPool = new List<TowerCards.Definition>();
    private float nextAction;
    private float lastFlip = -10;
    private float lastOpen = -10;
    private string battleText = "";
    private Color battleColor = White;
    private bool battleHit;
    private bool enemyActed;
    private string enemyActionText = "";
    private TowerRun.Card? hoveredCard;
    private int revealedIndex = -1;
    private float revealDuration;
    private bool IsRevealing => Time.unscaledTime < lastFlip + revealDuration;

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
        font = Font.CreateDynamicFontFromOSFont(new[] {
            "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "NanumGothic", "Arial"
        }, 18);
        hero = Sprite(new[] {
            "..............", ".....bbbb.....", "....bwwwwb....", "....bwbwbb....",
            "....bssssb..v.", ".....bbbb..vv.", "...bbvvvvbbv..", "..bsvvvvvvsb..",
            "..bbvvvvvbb...", "....bvvvb.....", "....bb.bb.....", "...bbb.bbb...."
        }, Violet, Hex(0x382851), Hex(0xffbf95));
        monsters = new[] {
            Sprite(new[] {
                "..............", "..............", "..............", "....bbbbbb....",
                "...bvvvvvvb...", "..bvwvvvvvvb..", "..bvvbvvbvvb..", ".bvvvvvvvvvvb.",
                ".bvvvbbbbvvvb.", ".bssssssssssb.", "..bbbbbbbbbb..", ".............."
            }, Mint, Hex(0x214944), Hex(0x56a68e)),
            Sprite(new[] {
                "..............", ".b..........b.", "bvb..b..b..bvb", "bvvbbb..bbbvvb",
                "bvsvsvbbvsvsvb", "bsvsvvvvvvsvsb", ".bb.bwbwb.bb..", ".....vvv......",
                ".....bwb......", "......b.......", "..............", ".............."
            }, Violet, Hex(0x392558), Hex(0xaa63b4)),
            Sprite(new[] {
                "..............", "..bb......bb..", "..bvb.bb.bvb..", "...bvvssvvb...",
                "...bvvvvvvb...", "....bwbwbb....", "....bssssb....", "...bvvvvvvb...",
                "..bvvvbbvvvb..", "..bvvb..bvvb..", "...bb....bb...", ".............."
            }, Rose, Hex(0x502541), Hex(0xce536f))
        };
        bosses = new[] {
            Sprite(new[] {
                ".w..w....w..w.", ".bwwb....bwwb.", "..bvvvvvvvvb..", "..bvvbvvbvvb..",
                ".bvvvvvvvvvvb.", ".bvvvbbbbvvvb.", "bvvvwvwwvwvvvb", "bvvvvvvvvvvvvb",
                "bvssssssssssvb", ".bssssssssssb.", "..bbbbbbbbbb..", ".............."
            }, Mint, Hex(0x214944), Hex(0x56a68e)),
            Sprite(new[] {
                "b............b", "vb..w....w..bv", "vvb.bw..wb.bvv", "vsvb.bvvb.bvsv",
                "bsvvbvvvvbvvsb", ".bvvbwvvwbvvb.", "..bsbvbbvbsb..", "...bbvvvvbb...",
                ".....bwwb.....", "....bvvvvb....", "....bb..bb....", ".............."
            }, Violet, Hex(0x392558), Hex(0xaa63b4)),
            Sprite(new[] {
                ".b..........b.", ".vb........bv.", "..vb.w..w.bv..", "..bvvvbbvvvb..",
                "...bvvwwvvb...", "..bvvbvvbvvb..", ".bvvvvvvvvvvb.", ".bvsvssssvsbv.",
                "bvbsbvvvvbsbvb", "bb..bvvvvb..bb", "...bbvbbvbb...", "...bbb..bbb..."
            }, Rose, Hex(0x502541), Hex(0xce536f))
        };
        foreach (var definition in TowerCards.Catalog())
        {
            int theme = (int)definition.Theme;
            var art = Sprite(TowerCardArt.Patterns[definition.Art], ThemeColors[theme], Hex(0x3a2d4a), ArtShadows[theme]);
            art.name = definition.Art.ToString();
            cardArt.Add(definition.Art, art);
        }
        Restart();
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
        Destroy(font);
    }

    private void Restart()
    {
        run = new TowerRun();
        history.Clear();
        menu = false;
        poolMenu = false;
        revealedIndex = -1;
        lastFlip = lastOpen = -10;
        nextAction = Time.unscaledTime;
    }

    private void Update()
    {
        if (menu || poolMenu || run.IsOver || run.ChoosingCards || Time.unscaledTime < nextAction)
            return;

        if (!run.HasCards && run.Has(TowerRun.Upgrade.AutoOpen))
            OpenPack();
        else if (run.HasCards && run.Has(TowerRun.Upgrade.AutoFlip))
            FlipCard(run.NextCard);
    }

    private void OpenPack()
    {
        if (!IsRevealing && run.Open())
        {
            revealedIndex = -1;
            lastOpen = Time.unscaledTime;
            nextAction = lastOpen + 0.7f;
        }
    }

    private void FlipCard(int index)
    {
        if (IsRevealing || !run.Flip(index, out var card, out var result))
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
        if (result.Reward > 0) effects.Add("처치 +" + result.Reward + " G");
        if (effects.Count == 0) effects.Add("변화 없음");

        battleText = result.Reward > 0 ? "처치  +" + result.Reward + " G" : effects[0];
        battleColor = result.Reward > 0 || card.Rarity == TowerCards.Rarity.Legendary ? Gold : ThemeColors[(int)card.Definition.Theme];
        battleHit = result.Damage + result.StatusDamage > 0;
        enemyActed = result.EnemyActed;
        enemyActionText = result.Retaliation > 0 ? "반격  -" + result.Retaliation : "반격 방어  " + result.Blocked;
        history.Insert(0, new LogEntry(card.Definition.Name, string.Join("  ·  ", effects),
            RarityColors[(int)card.Rarity]));
        if (history.Count > 6)
            history.RemoveAt(6);

        lastFlip = Time.unscaledTime;
        revealedIndex = index;
        revealDuration = RevealDurations[(int)card.Rarity];
        nextAction = lastFlip + (run.HasCards ? revealDuration + 0.16f : 1.0f);
    }

    private void OnGUI()
    {
        if (click == null)
            click = new GUIStyle(GUIStyle.none);
        if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && (menu || poolMenu))
        {
            menu = false;
            ClosePool();
            Event.current.Use();
        }

        Fill(new Rect(0, 0, Screen.width, Screen.height), Ink);
        float scale = Mathf.Min(Screen.width / (float)Width, Screen.height / (float)Height);
        GUI.matrix = Matrix4x4.TRS(
            new Vector3((Screen.width - Width * scale) / 2, (Screen.height - Height * scale) / 2, 0),
            Quaternion.identity, new Vector3(scale, scale, 1));
        GUI.enabled = !menu && !poolMenu && !run.IsOver && !run.ChoosingCards;
        hoveredCard = null;
        DrawBattle();
        DrawCards();
        DrawSidebar();
        if (GUI.enabled && hoveredCard.HasValue)
            DrawCardTooltip(hoveredCard.Value);
        GUI.enabled = true;
        if (menu || poolMenu || ((run.IsOver || run.ChoosingCards) && !IsRevealing))
            DrawOverlay();
        GUI.matrix = Matrix4x4.identity;
    }

    private void DrawBattle()
    {
        int area = run.Area - 1;
        bool boss = run.IsBossFloor;
        Color areaTint = AreaColors[area];
        Frame(new Rect(12, 12, 818, 317), Panel, boss ? Gold : areaTint);
        Fill(new Rect(16, 16, 810, 43), Hex(0x2e243e));
        Label(new Rect(31, 16, 350, 43), "CARD PACK TOWER", 21, Gold);
        Label(new Rect(475, 16, 335, 43),
            run.Area + "구역  /  " + run.Floor + "층" + (boss ? "  /  보스전" : ""),
            17, boss ? Gold : areaTint, TextAnchor.MiddleRight);

        Fill(new Rect(26, 70, 790, 240), Hex(0x171422));
        for (int x = 32; x < 810; x += 39)
        {
            Fill(new Rect(x, 76, 2, 202), Hex(0x211a30));
            for (int y = 90; y < 248; y += 23)
                Fill(new Rect(x + 2, y + (x % 3) * 4, 27, 2), Hex(0x211a30));
        }
        Fill(new Rect(26, 272, 790, 38), Hex(0x302341));
        Fill(new Rect(26, 272, 790, 4), Edge);
        for (int x = 34; x < 800; x += 32)
            Fill(new Rect(x, 294, 19, 3), Hex(0x4a3358));

        Label(new Rect(187, 276, 465, 16), "카드마다 상태이상 피해  ·  독: 중첩 피해 후 −1  ·  출혈: 중첩 ×2 피해 후 −2",
            12, Muted, TextAnchor.MiddleCenter);
        int enemy = (run.Floor - 1) % monsters.Length;
        DrawHealth(92, "탐험가", run.Health, TowerRun.MaxHealth, Mint);
        DrawHealth(570, boss ? BossNames[area] : Enemies[enemy], run.EnemyHealth, run.EnemyMaxHealth, boss ? Gold : Rose);
        Label(new Rect(92, 135, 165, 24), "보호막 " + run.Shield, 14, Blue);
        Label(new Rect(553, 135, 196, 24), "카드마다 반격  " + run.EnemyDamage, 14, Rose, TextAnchor.MiddleRight);

        Label(new Rect(563, 158, 186, 22), "독 " + run.EnemyPoison + "    출혈 " + run.EnemyBleed,
            14, Mint, TextAnchor.MiddleRight);

        float elapsed = Time.unscaledTime - lastFlip;
        float strike = elapsed < 0.25f && battleHit ? Mathf.Sin(elapsed / 0.25f * Mathf.PI) * 30 : 0;
        GUI.DrawTexture(new Rect(124 + Mathf.Round(strike), 172, 126, 108), hero);
        float counter = enemyActed && elapsed >= 0.12f && elapsed < 0.34f
            ? Mathf.Sin((elapsed - 0.12f) / 0.22f * Mathf.PI) * 21 : 0;
        float enemyOffset = Mathf.Round(strike / 2 - counter);
        Rect enemyRect = boss ? new Rect(588 + enemyOffset, 172, 154, 108)
            : new Rect(602 + enemyOffset, 172, 126, 108);
        GUI.DrawTexture(enemyRect, boss ? bosses[area] : monsters[enemy]);
        if (elapsed < 1.15f)
        {
            var notice = new Rect(335, 164 - Mathf.Round(elapsed * 15), 172, 36);
            Frame(notice, Ink, battleColor);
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
        Label(new Rect(x, 81, 184, 23), name, 17, White);
        Label(new Rect(x, 81, 184, 23), health + " / " + maxHealth, 14, color, TextAnchor.MiddleRight);
        Fill(new Rect(x, 112, 184, 13), Ink);
        Fill(new Rect(x + 3, 115, Mathf.Round(178f * health / maxHealth), 7), color);
    }

    private void DrawCards()
    {
        Frame(new Rect(12, 341, 818, 287), Panel, Edge);
        Label(new Rect(30, 351, 178, 29), "보급품", 17, Gold);
        bool carton = run.Has(TowerRun.Upgrade.Carton);
        var pack = new Rect(31, 393, 146, 207);
        bool opened = Time.unscaledTime - lastOpen < 0.24f;
        var art = new Rect(pack.x + 34, pack.y + 15, 78, 107);
        if (DrawButton(pack, "", run.HasCards ? Muted : Gold, !run.HasCards && !IsRevealing))
            OpenPack();
        Frame(art, Hex(0x372847), carton ? Violet : Gold);
        Fill(new Rect(art.x + 5, art.y + 7, art.width - 10, 5), carton ? Violet : Gold);
        Fill(new Rect(art.x + 5, art.yMax - 12, art.width - 10, 5), carton ? Violet : Gold);
        if (carton)
            Fill(new Rect(art.center.x - 5, art.y + 13, 10, 82), Hex(0x674d85));
        DrawDiamond(art.center.x, art.center.y, 13, carton ? Violet : Gold);
        Label(new Rect(pack.x, 520, pack.width, 26), carton ? "카톤 · 20장" : "카드팩 · 5장", 16, White, TextAnchor.MiddleCenter);
        Label(new Rect(pack.x, 555, pack.width, 27), opened ? "개봉!" : run.HasCards ? "사용 중" : "눌러서 개봉", 14, Gold, TextAnchor.MiddleCenter);

        Label(new Rect(198, 351, 100, 29), "펼친 카드", 17, White);
        Label(new Rect(307, 351, 200, 29), "등장 카드 " + run.PoolSize + "종", 13, Muted);
        Label(new Rect(624, 351, 183, 29), "남은 카드  " + run.RemainingCards, 15, Muted, TextAnchor.MiddleRight);
        Fill(new Rect(198, 386, 609, 217), Ink);
        if (run.Cards.Count == 0)
        {
            Label(new Rect(198, 386, 609, 217), "카드팩을 열면 여기에 카드가 펼쳐집니다.", 17, Muted, TextAnchor.MiddleCenter);
            return;
        }

        bool compact = run.Cards.Count > 5;
        for (int index = 0; index < run.Cards.Count; index++)
        {
            int row = index / 5;
            int column = index % 5;
            var slot = compact
                ? new Rect(206 + column * 120, 393 + row * 51, 113, 46)
                : new Rect(206 + column * 120, 408, 113, 171);
            DrawCard(slot, index, compact);
        }
    }

    private void DrawCard(Rect slot, int index, bool compact)
    {
        if (!run.IsRevealed(index))
        {
            if (DrawButton(slot, "", Violet, !IsRevealing))
                FlipCard(index);
            DrawCardBack(slot, compact);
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

        float elapsed = Time.unscaledTime - lastFlip;
        float turn = Mathf.Clamp01(elapsed / 0.22f);
        bool showFace = turn >= 0.5f;
        var previous = GUI.matrix;
        float width = Mathf.Max(0.06f, Mathf.Abs(Mathf.Cos(turn * Mathf.PI)));
        GUI.matrix = previous * Matrix4x4.Translate(new Vector3(slot.center.x, 0, 0)) *
            Matrix4x4.Scale(new Vector3(width, 1, 1)) *
            Matrix4x4.Translate(new Vector3(-slot.center.x, 0, 0));
        if (showFace)
            DrawCardFace(slot, card, compact);
        else
        {
            Frame(slot, Hex(0x302440), Violet);
            DrawCardBack(slot, compact);
        }
        GUI.matrix = previous;

        if (showFace)
        {
            float burst = Mathf.Clamp01((elapsed - 0.11f) / (revealDuration - 0.11f));
            DrawRevealBurst(slot, (int)card.Rarity, burst);
        }
    }

    private static void DrawCardBack(Rect slot, bool compact)
    {
        DrawDiamond(slot.center.x, slot.center.y, compact ? 9 : 22, Violet);
        DrawDiamond(slot.center.x, slot.center.y, compact ? 4 : 12, Hex(0x302440));
        if (!compact)
        {
            Fill(new Rect(slot.x + 12, slot.y + 13, slot.width - 24, 2), Edge);
            Fill(new Rect(slot.x + 12, slot.yMax - 15, slot.width - 24, 2), Edge);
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
        Frame(slot, Hex(0x2c223b), tint);
        Fill(new Rect(slot.x + 2, slot.y + 2, 4, slot.height - 4), themeColor);
        if (compact)
        {
            DrawArtwork(new Rect(slot.x + 10, slot.y + 11, 24, 24), card.Definition);
            Label(new Rect(slot.x + 38, slot.y + 4, slot.width - 42, 28),
                card.Definition.Name, 11, White, TextAnchor.UpperLeft, true);
            Label(new Rect(slot.x + 38, slot.y + 29, slot.width - 42, 14),
                Themes[theme] + "  ·  " + Rarities[rarity], 10, tint);
            return;
        }

        Label(new Rect(slot.x + 8, slot.y + 5, slot.width - 14, 19),
            Themes[theme] + "  ·  " + Rarities[rarity], 12, tint, TextAnchor.MiddleCenter);
        Frame(new Rect(slot.x + 9, slot.y + 25, slot.width - 17, 56), Ink, Edge);
        DrawArtwork(new Rect(slot.center.x - 24, slot.y + 29, 48, 48), card.Definition);
        Label(new Rect(slot.x + 6, slot.y + 82, slot.width - 11, 23),
            card.Definition.Name, 14, White, TextAnchor.MiddleCenter);
        Fill(new Rect(slot.x + 8, slot.y + 106, slot.width - 15, 1), themeColor);
        Label(new Rect(slot.x + 9, slot.y + 111, slot.width - 17, 55),
            card.Rule, 12, White, TextAnchor.UpperCenter, true);
    }

    private void DrawCardTooltip(TowerRun.Card card)
    {
        int theme = (int)card.Definition.Theme;
        var rect = new Rect(238, 234, 368, 88);
        Frame(rect, Ink, ThemeColors[theme]);
        DrawArtwork(new Rect(rect.x + 12, rect.y + 14, 60, 60), card.Definition);
        Label(new Rect(rect.x + 84, rect.y + 6, rect.width - 96, 22),
            card.Definition.Name + "  ·  " + Rarities[(int)card.Rarity], 16, ThemeColors[theme]);
        Label(new Rect(rect.x + 84, rect.y + 34, rect.width - 96, 46),
            card.Rule, 15, White, TextAnchor.UpperLeft, true);
    }

    private void DrawArtwork(Rect rect, TowerCards.Definition card) => GUI.DrawTexture(rect, cardArt[card.Art]);

    private void DrawSidebar()
    {
        Frame(new Rect(842, 12, 286, 419), Panel, Edge);
        Fill(new Rect(846, 16, 278, 43), Hex(0x2e243e));
        Label(new Rect(862, 16, 244, 43), "카드 사용 로그", 18, White);
        if (history.Count == 0)
            Label(new Rect(862, 78, 246, 39), "카드를 뒤집으면 기록됩니다.", 15, Muted);
        for (int i = 0; i < history.Count; i++)
        {
            var log = history[i];
            var rect = new Rect(856, 71 + 57 * i, 258, 49);
            Fill(rect, Ink);
            Fill(new Rect(rect.x, rect.y, 3, rect.height), log.Color);
            Label(new Rect(rect.x + 12, rect.y + 1, 234, 24), log.Title, 15, log.Color);
            Label(new Rect(rect.x + 12, rect.y + 20, 234, 27), log.Detail, 11, White, TextAnchor.UpperLeft, true);
        }

        Frame(new Rect(842, 443, 286, 185), Panel, Edge);
        Label(new Rect(859, 455, 112, 24), "보유 골드", 15, Muted);
        Label(new Rect(1003, 455, 104, 24), "현재 층", 15, Muted);
        Label(new Rect(859, 483, 135, 31), run.Gold + " G", 23, Gold);
        Label(new Rect(1003, 483, 104, 31), run.Floor + "F", 23, White);
        Label(new Rect(859, 510, 252, 24),
            "자동 개봉 " + (run.Has(TowerRun.Upgrade.AutoOpen) ? "켜짐" : "잠김") +
            "  /  뒤집기 " + (run.Has(TowerRun.Upgrade.AutoFlip) ? "켜짐" : "잠김"), 13, Muted);
        if (DrawButton(new Rect(856, 537, 258, 36), "업그레이드", Gold, !IsRevealing))
            menu = true;
        if (DrawButton(new Rect(856, 580, 258, 36), "등장 카드 목록  ·  " + run.PoolSize + "종",
                Violet, !IsRevealing))
            OpenPool();
    }

    private void DrawOverlay()
    {
        Fill(new Rect(0, 0, Width, Height), new Color(0.04f, 0.03f, 0.08f, 0.87f));
        if (poolMenu)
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
            if (DrawButton(new Rect(460, 346, 220, 54), "다시 시작", Gold))
                Restart();
            return;
        }

        Frame(new Rect(270, 86, 600, 465), Panel, Gold);
        Label(new Rect(293, 102, 300, 44), "업그레이드", 25, Gold);
        Label(new Rect(605, 102, 235, 44), run.Gold + " G", 20, Gold, TextAnchor.MiddleRight);
        for (int i = 0; i < UpgradeNames.Length; i++)
        {
            var upgrade = (TowerRun.Upgrade)i;
            int cost = TowerRun.Cost(upgrade);
            bool owned = run.Has(upgrade);
            int y = 158 + i * 77;
            Frame(new Rect(292, y, 556, 67), Ink, Edge);
            Label(new Rect(307, y + 4, 370, 29), UpgradeNames[i], 18, White);
            Label(new Rect(307, y + 32, 370, 26), UpgradeDetails[i], 15, Muted);
            if (DrawButton(new Rect(707, y + 11, 128, 44), owned ? "해금 완료" : cost + " G",
                    owned ? Mint : Gold, !owned && run.Gold >= cost))
                run.Buy(upgrade);
        }
        if (DrawButton(new Rect(686, 478, 162, 51), "전투로 돌아가기", Violet))
        {
            nextAction = Time.unscaledTime + 0.45f;
            menu = false;
        }
    }

    private void OpenPool()
    {
        shownPool.Clear();
        shownPool.AddRange(run.AvailableCards());
        poolPage = 0;
        poolMenu = true;
    }

    private void ClosePool()
    {
        if (!poolMenu)
            return;

        poolMenu = false;
        nextAction = Time.unscaledTime + 0.45f;
    }

    private void DrawPoolMenu()
    {
        Frame(new Rect(158, 53, 824, 534), Panel, Violet);
        Label(new Rect(180, 67, 570, 40), "등장 카드 목록  ·  " + shownPool.Count + "종", 25, White);
        Label(new Rect(180, 111, 755, 24), "다음 팩에 등장할 수 있는 카드입니다. 효과는 해당 카드 기본 등급 기준입니다.",
            14, Muted);
        if (DrawButton(new Rect(798, 72, 162, 36), run.ChoosingCards ? "선택으로 돌아가기" : "닫기", Violet))
        {
            ClosePool();
            return;
        }

        int first = poolPage * PoolPageSize;
        int end = Mathf.Min(first + PoolPageSize, shownPool.Count);
        for (int index = first; index < end; index++)
        {
            var definition = shownPool[index];
            var card = new TowerRun.Card(definition, run.Floor);
            int theme = (int)definition.Theme;
            int y = 148 + (index - first) * 62;
            Frame(new Rect(180, y, 780, 56), Ink, Edge);
            DrawArtwork(new Rect(186, y + 10, 36, 36), definition);
            Label(new Rect(224, y + 4, 208, 24), definition.Name, 16, White);
            Label(new Rect(224, y + 27, 208, 23), Themes[theme] + "  ·  " + AllowedRarityLabel(definition),
                13, RarityColors[(int)card.Rarity]);
            Label(new Rect(439, y + 4, 505, 48), card.Rule.Replace("\n", "  ·  "),
                15, White, TextAnchor.MiddleLeft, true);
        }

        int pageCount = Mathf.Max(1, (shownPool.Count + PoolPageSize - 1) / PoolPageSize);
        if (DrawButton(new Rect(370, 532, 121, 40), "이전", Violet, poolPage > 0))
            poolPage--;
        Label(new Rect(506, 532, 128, 40), (poolPage + 1) + " / " + pageCount,
            15, White, TextAnchor.MiddleCenter);
        if (DrawButton(new Rect(649, 532, 121, 40), "다음", Violet, poolPage + 1 < pageCount))
            poolPage++;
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
                    nextAction = Time.unscaledTime + 0.6f;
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
                nextAction = Time.unscaledTime + 0.6f;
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
        Frame(rect, Ink, rarityColor);
        Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, 32), Hex(0x302440));
        Label(new Rect(rect.x + 3, rect.y + 3, rect.width - 6, 29),
            Themes[theme] + "  ·  " + AllowedRarityLabel(card.Definition), 14, rarityColor, TextAnchor.MiddleCenter);
        Frame(new Rect(rect.x + 13, rect.y + 39, rect.width - 26, 76), Hex(0x191420), Edge);
        DrawArtwork(new Rect(rect.center.x - 36, rect.y + 41, 72, 72), card.Definition);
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

    private static Texture2D Sprite(string[] pixels, Color main, Color outline, Color shade)
    {
        var texture = new Texture2D(pixels[0].Length, pixels.Length, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        for (int y = 0; y < pixels.Length; y++)
        for (int x = 0; x < pixels[y].Length; x++)
        {
            char pixel = pixels[y][x];
            Color color = pixel == 'v' ? main : pixel == 'b' ? outline :
                pixel == 's' ? shade : pixel == 'w' ? White : Color.clear;
            texture.SetPixel(x, pixels.Length - 1 - y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
}
