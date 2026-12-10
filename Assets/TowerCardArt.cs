using System.Collections.Generic;
using UnityEngine;
using static TowerCards;

internal static class TowerCardArt
{
    private static readonly string[] TowerSeal =
    {
        "......w......",
        ".....wgq.....",
        "....wgGgq....",
        "...wgpppgq...",
        "..wgpybypgq..",
        ".wgppyypppgq.",
        "wgpyyyyypgGgq",
        "qgpybybypgggq",
        ".qgpybyppgGq.",
        "..qgpyypggq..",
        "...qgppggq...",
        "....qgggq....",
        ".....qgq.....",
        "......q......"
    };

    private static readonly Dictionary<char, Color> SealColors = new Dictionary<char, Color>
    {
        ['w'] = Hex(0xfff1b6), ['g'] = Hex(0xe6aa55), ['q'] = Hex(0x9a534a),
        ['G'] = Hex(0xffd975), ['p'] = Hex(0x49216b), ['y'] = Hex(0xe6b0ff), ['b'] = Hex(0x7b47a7)
    };

    public static Texture2D CreateBack()
    {
        const int width = 25;
        const int height = 37;
        var texture = Canvas(width, height, "Tower card back");
        int centerX = width / 2;
        int centerY = height / 2;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int side = Mathf.Min(x, width - 1 - x);
            int end = Mathf.Min(y, height - 1 - y);
            int inset = Mathf.Min(side, end);
            int dx = Mathf.Abs(x - centerX);
            int dy = Mathf.Abs(y - centerY);
            Color color = (dx + dy) % 6 == 0 ? Hex(0x613385) : Hex(0x32194f);
            if ((dx - dy) % 6 == 0)
                color = Hex(0x48246e);

            if (inset <= 1)
                color = inset == 0 ? Hex(0x211425) : Hex(0xf1b867);
            else if (inset == 2)
                color = Hex(0x904f54);
            else if (inset == 3)
                color = Hex(0x5f3072);

            if (side >= 2 && side <= 5 && end >= 2 && end <= 5 && side + end == 7)
                color = Hex(0xffe49b);
            if (dx + Mathf.Abs(dy - 12) <= 2)
                color = dx == 0 ? Hex(0xffe4a0) : Hex(0xbe6bbb);

            texture.SetPixel(x, y, color);
        }

        for (int y = 0; y < TowerSeal.Length; y++)
        for (int x = 0; x < TowerSeal[y].Length; x++)
            if (SealColors.TryGetValue(TowerSeal[y][x], out Color color))
                texture.SetPixel(centerX + x - 6, centerY + 7 - y, color);

        texture.Apply(false, true);
        return texture;
    }

    public enum PackagePart { Sealed, Cracked, TornStrip }

    public static Texture2D CreatePackage(bool carton, PackagePart part)
    {
        const int width = 32;
        const int height = 36;
        var texture = Canvas(width, height, (carton ? "Carton " : "Pack ") + part);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int cut = 27 + (x / 2 % 4 < 2 ? x / 2 % 2 : 1 - x / 2 % 2);
            if ((part == PackagePart.Cracked && y >= cut) || (part == PackagePart.TornStrip && y < cut))
            {
                texture.SetPixel(x, y, Color.clear);
                continue;
            }

            Color color = carton ? CartonPixel(x, y) : PackPixel(x, y);
            if (color.a > 0 && part != PackagePart.Sealed && (y == cut || y == cut - 1))
                color = Hex(carton ? 0xf2b781 : 0xffe6bd);
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    private static Color PackPixel(int x, int y)
    {
        int side = Mathf.Min(x - 5, 26 - x);
        int end = Mathf.Min(y - 2, 34 - y);
        if (side < 0 || end < 0 || side + end == 0)
            return Color.clear;
        if (end <= 3)
            return Hex(x % 3 == 0 ? 0x885367 : y > 20 ? 0xffdb92 : 0xd99b68);
        if (side <= 1)
            return Hex(x < 15 ? 0xb779b1 : 0x392047);

        int crestX = x - 9;
        int crestY = 23 - y;
        if (CrestPixel(crestX, crestY, out Color emblem))
            return emblem;
        if ((x + y) % 9 == 0 && side < 5)
            return Hex(0xa66eb1);
        return Hex(x < 10 ? 0x744487 : x > 22 ? 0x4c285c : 0x5a336f);
    }

    private static Color CartonPixel(int x, int y)
    {
        int top = 31 + (x < 7 ? x - 3 : 4) - (x > 22 ? (x - 22) / 2 : 0);
        int bottom = x > 23 ? 3 + (x - 23) / 2 : 3;
        if (x < 3 || x > 29 || y < bottom || y > top)
            return Color.clear;
        if (y >= 28)
        {
            if (x == 3 || x == 29 || y == top || y == 28)
                return Hex(0xf8cd87);
            return Hex(x == 16 || x == 17 ? 0x6c3b53 : 0xc58a68);
        }
        if (x > 23)
            return Hex(y == bottom || y == 26 ? 0xc68f71 : x == 24 ? 0xd79e79 : 0x58324e);
        if (y <= 5 || y >= 25 || x <= 4 || x == 23)
            return Hex(y >= 25 || x == 4 ? 0xf3c087 : 0x985e57);
        if (CrestPixel(x - 7, 22 - y, out Color emblem))
            return emblem;
        return Hex((x + y) % 8 == 0 ? 0x8e586d : 0x69415e);
    }

    private static bool CrestPixel(int x, int y, out Color color)
    {
        color = Color.clear;
        return y >= 0 && y < TowerSeal.Length && x >= 0 && x < TowerSeal[y].Length &&
            SealColors.TryGetValue(TowerSeal[y][x], out color);
    }

    public static Texture2D CreateFront(Artwork art, Color bright, Color shade)
    {
        const int width = 28;
        const int height = 18;
        string[] symbol = Patterns[art];
        var texture = Canvas(width, height, art.ToString());
        Color night = Hex(0x1a132b);
        Color light = Hex(0xffefca);
        Color metal = Hex(0xd18d53);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int dx = Mathf.Abs(2 * x - width + 1);
            int dy = Mathf.Abs(2 * y - height + 1);
            int radius = dx + dy;
            Color pixel = Color.Lerp(night, shade, radius <= 16 ? 0.9f : radius <= 24 ? 0.62f : 0.33f);
            if (radius == 24 || radius == 26)
                pixel = Color.Lerp(shade, bright, 0.5f);
            if ((dx == 19 && dy == 5) || (dx == 13 && dy == 11) || (dx == 25 && dy == 9))
                pixel = light;
            else if ((dx == 21 && dy <= 3) || (dx == 15 && dy == 13))
                pixel = bright;
            if (dx == 27 || dy == 17)
                pixel = radius > 37 ? light : metal;

            int sx = x - 8;
            int sy = 14 - y;
            char mark = SymbolAt(symbol, sx, sy);
            if (mark == '.' && (SymbolAt(symbol, sx - 1, sy) != '.' ||
                    SymbolAt(symbol, sx + 1, sy) != '.' || SymbolAt(symbol, sx, sy - 1) != '.' ||
                    SymbolAt(symbol, sx, sy + 1) != '.'))
                pixel = night;
            switch (mark)
            {
                case 'w': pixel = light; break;
                case 'v': pixel = bright; break;
                case 's': pixel = shade; break;
                case 'b': pixel = Color.Lerp(night, shade, 0.48f); break;
            }
            texture.SetPixel(x, y, pixel);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateRarityFrame(Rarity rarity)
    {
        const int width = 32;
        const int height = 48;
        var texture = Canvas(width, height, rarity + " card trim");
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int side = Mathf.Min(x, width - 1 - x);
            int end = Mathf.Min(y, height - 1 - y);
            int edge = Mathf.Min(side, end);
            int center = Mathf.Abs(2 * x - width + 1) / 2;
            int middle = Mathf.Abs(2 * y - height + 1) / 2;
            Color color = Color.clear;
            switch (rarity)
            {
                case Rarity.Common:
                    if (edge == 0)
                        color = Hex(0x57404b);
                    else if (edge == 1)
                        color = Hex(y >= height / 2 ? 0xb78d73 : 0x86635d);
                    if (side == 2 && end == 2)
                        color = Hex(0xcda987);
                    break;
                case Rarity.Rare:
                    if (side + end >= 2 && edge == 0)
                        color = Hex(0x34658e);
                    else if (side + end >= 3 && edge == 1)
                        color = Hex(y >= height / 2 ? 0xa6e8ff : 0x68a9d7);
                    if ((side == 2 && end <= 6) || (end == 2 && side <= 6))
                        color = Hex(0xbdf4ff);
                    if (end <= 2 && center + end <= 3)
                        color = Hex(0x4af6ed);
                    break;
                case Rarity.Epic:
                    if (side + end >= 2 && edge == 0)
                        color = Hex(0x672d90);
                    if (edge == 1 || (edge == 2 && side + end <= 8))
                        color = Hex(0xbd6eff);
                    if ((side == 3 && end == 3) || (side == 1 && middle <= 2))
                        color = Hex(0xffc3fa);
                    if (end <= 2 && end + center <= 4)
                        color = Hex(end + center == 4 ? 0x8542b8 : 0xf598ff);
                    break;
                case Rarity.Legendary:
                    if (side + end >= 1 && edge == 0)
                        color = Hex(0xa85a41);
                    if (edge == 1 || (edge == 2 && (side + end <= 10 || middle <= 4)))
                        color = Hex(y >= height / 2 ? 0xffdb81 : 0xeaae57);
                    if ((side == 3 && end <= 5) || (end == 3 && side <= 5))
                        color = Hex(0xfff0a9);
                    if (end <= 2 && (center == 3 || center + end <= 4))
                        color = Hex(center == 0 && end == 2 ? 0xacfff5 : 0xffedaa);
                    break;
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateLegendaryFoil()
    {
        const int width = 64;
        const int height = 32;
        var texture = Canvas(width, height, "Legendary prism foil");
        texture.wrapMode = TextureWrapMode.Repeat;
        Color[] spectrum =
        {
            Hex(0xffc381), Hex(0xff92bb), Hex(0xc8a3ff),
            Hex(0x8bbfff), Hex(0x88f0d9), Hex(0xffe998)
        };

        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int stripe = (x + 2 * y) % width;
            Color color = Color.clear;
            if (stripe >= 16 && stripe < 43)
            {
                float band = (stripe - 16) / 27f;
                int hue = Mathf.Min(spectrum.Length - 1, (int)(band * spectrum.Length));
                color = spectrum[hue];
                color.a = 0.44f * Mathf.Sin(Mathf.PI * band);
                if ((x / 2 + y) % 9 == 0)
                    color.a *= 0.72f;
            }
            if (stripe == 27 || stripe == 46)
            {
                color = Hex(stripe == 27 ? 0xffefdc : 0xd6eeff);
                color.a = stripe == 27 ? 0.63f : 0.22f;
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateOpeningCloth()
    {
        const int width = 152;
        const int height = 54;
        var texture = Canvas(width, height, "Frayed opening cloth");
        Color worn = Hex(0x72505a);
        Color baseDye = Hex(0x503743);
        Color warp = Hex(0x362331);
        Color thread = Hex(0x99717a);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int end = Mathf.Min(y, height - 1 - y);
            int side = Mathf.Min(x, width - 1 - x);
            int edge = Mathf.Min(end, side);
            int fray = end < side ? Grain(x, y < height / 2 ? 4 : 18) : Grain(23, y);
            Color color;
            if ((end == 0 && (fray < 60 || x % 3 == 0)) || (side == 0 && fray < 65) ||
                (edge == 1 && fray < 18))
                color = Color.clear;
            else if (edge <= 1)
                color = fray > 62 ? thread : worn;
            else if (edge == 3)
                color = (end < side ? x : y) % 5 < 3 ? thread : warp;
            else
            {
                int wear = (x - 20) * (x - 20) + 4 * (y - 39) * (y - 39);
                int secondWear = (x - 128) * (x - 128) + 6 * (y - 15) * (y - 15);
                int grain = Grain(x, y);
                bool scuffed = wear < 290 + grain || secondWear < 345 + grain;
                Color dye = Color.Lerp(baseDye, worn, scuffed ? 0.49f : 0.05f);
                color = Color.Lerp(dye, warp, ((x + y % 2) % 2 == 0 ? 0.20f : 0.04f) + grain / 560f);
                if (scuffed && x % 5 == 0 && grain > 89)
                    color = worn;
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateUpgradeIcon(TowerRun.Upgrade upgrade, Color accent)
    {
        string[] rows;
        switch (upgrade)
        {
            case TowerRun.Upgrade.AutoOpen:
                rows = new[]
                {
                    ".......w....", "...g..wgw...", "..ggg..w....", "..gvgvg.....",
                    "...gvgvg....", ".bggwgggb...", ".bvvwvvvb...", ".bgwwwvvb...",
                    ".bvvwvvgb...", ".bvvwvgvb...", ".bggggggb...", "............"
                };
                break;
            case TowerRun.Upgrade.AutoFlip:
                rows = new[]
                {
                    ".....ggg....", "....gwwgg...", ".....w..gg..", "..bbb....gg.",
                    "..bvbbbbb.g.", "..bvbvwwb...", "..bvbvwvb...", "..bbbvwvb...",
                    "....bvvvb...", ".g..bbbbb...", ".gg..w......", "..gggg......"
                };
                break;
            case TowerRun.Upgrade.Carton:
                rows = new[]
                {
                    "............", ".....ggg....", "...ggvvggg..", "..gwvwwvggg.",
                    ".bgggggggggb", ".bgsvvvvgggb", ".bgsvwwvggsb", ".bgsvwvvggsb",
                    ".bgsvvvvggsb", ".bggggggggsb", "..bbbbbbbb..", "............"
                };
                break;
            case TowerRun.Upgrade.RemovalChoices:
                rows = new[]
                {
                    ".........w..", "...bb...www.", "...bgbb..w..", "..bbbgb.....",
                    "..bvbgbbb...", ".bbsbgvwb...", ".bvsbgwvb...", ".bvsbgwvb...",
                    ".bbbgvvvb...", "....bbbbb...", "..ggg.......", "............"
                };
                break;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(upgrade));
        }

        var texture = Canvas(12, 12, upgrade + " upgrade");
        for (int y = 0; y < rows.Length; y++)
        for (int x = 0; x < rows[y].Length; x++)
        {
            Color pixel;
            switch (rows[y][x])
            {
                case 'b': pixel = Hex(0x352039); break;
                case 's': pixel = Color.Lerp(Hex(0x392747), accent, 0.45f); break;
                case 'v': pixel = accent; break;
                case 'g': pixel = Hex(0xd69b68); break;
                case 'w': pixel = Hex(0xffedc1); break;
                default: pixel = Color.clear; break;
            }
            texture.SetPixel(x, 11 - y, pixel);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateLogParchment()
    {
        const int width = 72;
        const int height = 104;
        var texture = Canvas(width, height, "Card log parchment");
        Color paper = Hex(0xf2d6a1);
        Color aged = Hex(0xc4996a);
        Color outline = Hex(0x4d2c36);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int end = Mathf.Min(y, height - 1 - y);
            int side = Mathf.Min(x, width - 1 - x);
            Color color = Color.clear;
            if (end >= 6)
            {
                int waviness = (y / 7 % 4 == 1 ? 1 : 0) + (y / 19 % 3 == 2 ? 1 : 0);
                int edge = side - 4 - waviness;
                int speckle = Grain(x, y);
                if (edge == -1)
                    color = outline;
                else if (edge >= 0)
                {
                    float patina = 0.12f + (100 - speckle) / 810f;
                    if (edge <= 3 || end <= 9)
                        patina += 0.32f;
                    color = Color.Lerp(paper, aged, patina);
                    if ((edge == 0 && y % 4 != 1) || (edge < 6 && speckle > 96))
                        color = Hex(0xb1815a);
                }
            }

            if (end >= 1 && end <= 7 && side >= (end == 1 || end == 7 ? 3 : 1))
            {
                if (side <= 3)
                    color = Hex(end == 3 || end == 4 ? 0xbd844a : 0x714334);
                else if (end == 1 || end == 7)
                    color = outline;
                else if (end == 3)
                    color = Hex(0xffe4ae);
                else if (end <= 5)
                    color = Hex(0xe0b27f);
                else
                    color = Hex(0x94624e);
            }
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    public static Texture2D CreateSupplyBackdrop()
    {
        const int width = 164;
        const int height = 58;
        var texture = Canvas(width, height, "Wooden supply table");
        Color wood = Hex(0x51313d);
        Color varnish = Hex(0x805055);
        Color groove = Hex(0x2f1c2c);
        Color copper = Hex(0xb27d5c);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int distanceX = Mathf.Min(x, width - 1 - x);
            int distanceY = Mathf.Min(y, height - 1 - y);
            int edge = Mathf.Min(distanceX, distanceY);
            int plank = x / 14;
            int offset = x % 14;
            int grain = Grain(plank * 9 + offset / 2, y / 3);
            float tone = 0.16f + (plank * 7 % 5) * 0.055f + grain / 1050f;
            if ((y + offset * offset) % 17 <= 1 && offset > 1)
                tone += 0.17f;

            Color color = Color.Lerp(wood, varnish, tone);
            if (offset == 0 || (offset == 13 && plank % 2 == 0))
                color = groove;
            if (distanceY == 4 && offset == 2)
                color = copper;
            if (edge <= 2)
                color = edge == 1 ? copper : groove;
            if (distanceX <= 5 && distanceY <= 5 && distanceX + distanceY == 6)
                color = Hex(0xe1b085);
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        return texture;
    }

    private static int Grain(int x, int y)
    {
        uint value = unchecked((uint)x * 374761393u + (uint)y * 668265263u);
        value = unchecked((value ^ (value >> 13)) * 1274126177u);
        return (int)((value ^ (value >> 16)) % 100);
    }

    private static char SymbolAt(string[] symbol, int x, int y) =>
        y >= 0 && y < symbol.Length && x >= 0 && x < symbol[y].Length ? symbol[y][x] : '.';

    private static Texture2D Canvas(int width, int height, string name) =>
        new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            name = name,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    private static IReadOnlyDictionary<Artwork, string[]> Patterns { get; } =
        new Dictionary<Artwork, string[]>
        {
            [Artwork.Rampart] = new[]
            {
                "............", ".b..b..b..b.", ".bvvbvvbvvb.", ".bwwwwwwwwb.",
                ".bvvbvvbvvb.", ".bbbbbbbbbb.", ".bvbvvbvvvb.", ".bbbbbbbbbb.",
                ".bvvbvvbvvb.", ".bbbbbbbbbb.", "..ssssssss..", "............"
            },
            [Artwork.IronStance] = new[]
            {
                "............", "...bbbbbb...", "..bwwvvssb..", "..bwvwvssb..",
                "..bwvvvssb..", "..bwvwvssb..", "..bvvvvssb..", "...bvvssb...",
                "....bvsb....", ".....bb.....", "..s......s..", "............"
            },
            [Artwork.Advance] = new[]
            {
                ".......bww..", "......bwwv..", ".....bwwvb..", ".ww.bwvwb...",
                "..vbwvwb....", "...bwvb.....", ".wwvbb.bbb..", "..vbv.bwvsb.",
                "...b..bvvsb.", "......bvvsb.", ".......bsb..", "........b..."
            },
            [Artwork.BloodArmor] = new[]
            {
                "...b....b...", "..bvb..bvb..", ".bvsvbbvsvb.", ".bvvvssvvvb.",
                "..bvvwwvvb..", "..bvwbwvvb..", "..bvvwvssb..", "..bvvvvssb..",
                "...bvvssb...", "....bbbb....", ".....v......", "............"
            },
            [Artwork.BloodVow] = new[]
            {
                "............", ".ww......ww.", "..v......v..", "...bbbbbb...",
                "..bswwwwsb..", ".bsvvwwvvsb.", ".bsvwwwwvsb.", "..bsvvvvsb..",
                "...bsvvsb...", "....bssb....", ".....bb.....", "............"
            },
            [Artwork.BloodBlade] = new[]
            {
                ".........ww.", "........wvb.", ".......wvb..", "......wvb...",
                ".....wvb.s..", "....wvb.svv.", "...wvb...v..", "..bvbbw.....",
                "..vbb.......", ".bvb........", ".bb.........", "............"
            },
            [Artwork.VenomNeedle] = new[]
            {
                ".ww.........", ".wvbb.......", "..bwb.......", "...bwb......",
                "....bwb.....", ".....bwvb...", "......bvvb..", ".......bvvb.",
                "........bwb.", "......v..b..", ".....vv...w.", "......v....."
            },
            [Artwork.TornWound] = new[]
            {
                ".........w..", "....v...wv..", "...wv..wvb..", "..wvb.wvb...",
                ".wvb.wvb....", ".vb.wvb..w..", ".b..vb..wv..", "....b..wvb..",
                "..v...wvb...", ".svs..vb....", "..s...b.....", "............"
            },
            [Artwork.BloodDagger] = new[]
            {
                ".......vvww.", "......bvvwv.", ".....bvvvsb.", "....bwwvsb..",
                "...bwwvsb.v.", "..bwwvsb.sv.", "...bvsb...v.", "..bvbvv.....",
                ".bwb.v......", ".bvb........", "..b.........", "............"
            },
            [Artwork.ShieldBash] = new[]
            {
                ".........w..", "........w...", ".ww......ww.", "..vw..bbbb..",
                "...v.bwwvsb.", ".w..wbwvvssb", "..vv.bwwvssb", ".w..w.bvssb.",
                "...v...bsb..", "..v.....b...", ".........w..", "............"
            },
            [Artwork.IronVolley] = new[]
            {
                "....ww......", "....vw..w...", ".w..vb..vw..", "..w.vb.wvb..",
                "...bbbbbb...", "..bwvvvssb..", "..bwvwvssb..", "..bwvvvssb..",
                "...bvvssb...", "....bvsb....", ".....bb.....", "............"
            },
            [Artwork.FallenKeep] = new[]
            {
                "....w...w...", "..b.v..vb.b.", "..bbvvvbbbb.", "..bvvb.vvvb.",
                "..bb.vw.vbb.", "..b.vw.v..b.", "..bb..vv.bb.", ".s..sbb..s..",
                "..vv...b.v..", ".vb..vv.b...", ".s...sb..v..", "............"
            },
            [Artwork.DesperateStrike] = new[]
            {
                "......w.....", "..v...v..w..", "...v..v.w...", ".w..v.......",
                "..w...bvvw..", ".....bvvwb..", "....bvvwb...", "..wbbbwb.v..",
                "..vb.b....v.", ".bwb...v....", ".bb.....v...", "............"
            },
            [Artwork.LastStand] = new[]
            {
                ".....ww.....", "....bvvb....", "...bvvvsb...", "....bwwb....",
                "..bbvvvvbb..", ".bsvvbbvvvb.", ".bsvvbbvvvb.", "..bvvvvvvb..",
                "..bvvbvvvb..", "..bvb.bvvb..", "..bb...bbb..", "............"
            },
            [Artwork.BloodReversal] = new[]
            {
                "...vwwww....", "..wvvvsvw...", ".wvv.....v..", ".wv..vv..vw.",
                ".wv.vvvv..w.", "....vwwv....", ".w..vwwv..w.", ".wv..vv..vw.",
                "..v.....vvw.", "...wvsvvvw..", "....wwwwv...", "............"
            },
            [Artwork.ToxicBurst] = new[]
            {
                ".....v.w....", "..v..v...v..", "...v.w..v...", ".w..vvwv..w.",
                "..vvvwsvvv..", "...vwswvv...", "..vvvsvsvv..", ".v..vvwv..v.",
                "...v.v..v...", "..v..w...v..", ".....v......", "............"
            },
            [Artwork.Gouge] = new[]
            {
                "....w..w....", "...wv..vw...", "..wvb..bvw..", ".wvb....bvw.",
                ".vb..vv..bv.", ".b..vwwv..b.", "...vswwsv...", "....vssv....",
                ".....vv.....", "....s..s....", ".....s......", "............"
            },
            [Artwork.PlagueScythe] = new[]
            {
                "..wwwwww....", ".wwvvvvvww..", ".wvvsvvvvb..", "..bs..bwwb..",
                "......bvb...", ".....bvb....", ".....bvb....", "....bvb.v...",
                "...bvb.svs..", "...bvb..s...", "..bvb.......", "..bbb......."
            },
            [Artwork.Jab] = new[]
            {
                ".........ww.", "........wvb.", ".w.....wvb..", "..w...wvb...",
                ".....wvb..w.", "....wvb..w..", "..wbbb...v..", "..vb.b......",
                ".bvb........", ".bbb........", ".....ss.....", "............"
            },
            [Artwork.PlainShield] = new[]
            {
                "............", "....bbbb....", "..bbwwssbb..", ".bwvvvsvssb.",
                ".bwvvvvsssb.", ".bvvwwvsssb.", ".bvvwwvsssb.", "..bvvvsssb..",
                "...bvvssb...", "....bvsb....", ".....bb.....", "............"
            },
            [Artwork.FirstAid] = new[]
            {
                "....bbbb....", "...bwwwwb...", ".bbbbbbbbbb.", ".bwwvvvvssb.",
                ".bwvwwvvssb.", ".bvwwwwvssb.", ".bvvwwvvssb.", ".bvvvvvsssb.",
                ".bbbbbbbbbb.", "..ss....ss..", "............", "............"
            },
            [Artwork.Aegis] = new[]
            {
                ".w...ww...w.", "..w..vv..w..", "...bbbbbb...", "..bwvvvvwb..",
                ".wbvvwwvvbw.", "..bwvvvvwb..", "..bvvwwvvb..", ".w.bwvvwb.w.",
                "....bwwb....", "..w..bb..w..", ".w........w.", "............"
            },
            [Artwork.UndyingOath] = new[]
            {
                "..w......w..", "..vw.w..wv..", "..bvvwvvvb..", "...bbbbbb...",
                "..bwwwwwwb..", ".bwbbvvbbwb.", ".bwbbvvbbwb.", "..bvvwwvvb..",
                "...bwbwwb...", ".v.bbbbbv.v.", "..v..v..v...", "............"
            },
            [Artwork.PlagueCrown] = new[]
            {
                "..w...w...w.", "..v..vvv..v.", ".bvb.bvb.bvb", ".bvvbvvvbvvb",
                "..bvvwvvvbb.", "..bvvvsvvb..", "..bwwwwwsb..", "..bbbbbbbb..",
                "...v...v....", "..vsv.vsv...", "...v...v....", "............"
            },
        };
}
