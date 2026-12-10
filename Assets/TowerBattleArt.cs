using UnityEngine;

internal static class TowerBattleArt
{
    private const int Width = 158;
    private const int Height = 48;
    private const int SidePadding = 3;
    private const int TopPadding = 12;
    private const int BottomPadding = 3;
    private static readonly Color StoneShadow = Hex(0x171022);
    private static readonly Color Metal = Hex(0xb2724c);
    private static readonly Color Gold = Hex(0xffcf7c);
    private static readonly Color Ivory = Hex(0xfff2c5);
    private static readonly Color[] Jewel = { Hex(0x7ae2c3), Hex(0xbca0ff), Hex(0xff839a) };
    private static readonly Color[] Stone = { Hex(0x285456), Hex(0x493168), Hex(0x662e49) };

    public static Texture2D Create(int area, bool boss)
    {
        Color stone = Stone[area];
        Color light = boss ? Gold : Jewel[area];
        Color trim = boss ? Metal : Color.Lerp(stone, light, 0.32f);
        var texture = new Texture2D(Width + SidePadding * 2, Height + TopPadding + BottomPadding,
            TextureFormat.RGBA32, false)
        {
            name = "Tower arena " + (area + 1) + (boss ? " boss" : ""),
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        for (int y = -TopPadding; y < Height + BottomPadding; y++)
        for (int x = -SidePadding; x < Width + SidePadding; x++)
        {
            int row = (y + TopPadding) / 4;
            int brickX = x + SidePadding + (row % 2) * 5;
            int brick = brickX / 10;
            bool mortar = (y + TopPadding) % 4 == 3 || brickX % 10 == 0;
            float brightness = mortar ? 0.15f : 0.3f + ((brick * 7 + row * 3) % 5) * 0.06f;
            if (y < 0)
                brightness *= 0.69f;
            Pixel(texture, x, y, Color.Lerp(StoneShadow, stone, brightness));
        }

        for (int center = 17; center <= 141; center += 31)
            Arch(texture, center, stone, trim, light, area, boss && center == 79);

        foreach (int x in new[] { 2, 31, 62, 93, 124, 153 })
        {
            Paint(texture, x, -10, 3, 49, stone);
            Paint(texture, x, -10, 1, 48, Color.Lerp(StoneShadow, trim, 0.72f));
            Paint(texture, x - 1, -11, 5, 2, trim);
            Paint(texture, x - 1, 34, 5, 3, trim);
        }

        Sconce(texture, 39, 29, light);
        Sconce(texture, 118, 29, light);
        for (int y = 38; y < Height; y++)
        for (int x = 0; x < Width; x++)
        {
            int tile = (x + (y >= 44 ? 5 : 0)) / 11;
            Color tileColor = Color.Lerp(StoneShadow, stone, (tile + y / 3) % 2 == 0 ? 0.72f : 0.48f);
            if (y == 38 || y == 42)
                tileColor = y == 38 ? trim : StoneShadow;
            else if ((x + (y >= 44 ? 5 : 0)) % 11 == 0)
                tileColor = StoneShadow;
            Pixel(texture, x, y, tileColor);
        }

        Paint(texture, 0, 47, Width, 1, trim);
        texture.Apply(false, true);
        return texture;
    }

    private static void Arch(Texture2D texture, int center, Color stone, Color trim, Color light, int area, bool throne)
    {
        for (int y = 4; y < 37; y++)
        {
            int width = y < 11 ? 5 + (y - 4) : 12;
            Paint(texture, center - width, y, width * 2 + 1, 1, trim);
            if (y > 5)
                Paint(texture, center - width + 1, y, width * 2 - 1, 1, StoneShadow);
        }

        Color glass = Color.Lerp(StoneShadow, light, throne ? 0.57f : 0.3f);
        int windowHeight = throne ? 24 : 18;
        for (int y = 10; y < 10 + windowHeight; y++)
        {
            int width = Mathf.Min(6, Mathf.Min(y - 10, 10 + windowHeight - 1 - y));
            Paint(texture, center - width, y, width * 2 + 1, 1, glass);
            Pixel(texture, center, y, stone);
        }

        int motif = throne ? 5 : 3;
        Diamond(texture, center, 19, motif, light);
        Diamond(texture, center, 19, motif - 2, throne ? Ivory : glass);
        if (area == 1)
        {
            Paint(texture, center - 5, 19, 2, 1, light);
            Paint(texture, center + 4, 19, 2, 1, light);
        }
        else if (area == 2)
        {
            Paint(texture, center - 4, 16, 1, 2, light);
            Paint(texture, center + 4, 16, 1, 2, light);
        }
        if (throne)
        {
            Paint(texture, center - 4, 28, 9, 2, Metal);
            Paint(texture, center - 4, 26, 2, 2, Gold);
            Paint(texture, center + 3, 26, 2, 2, Gold);
        }
    }

    private static void Sconce(Texture2D texture, int x, int y, Color light)
    {
        Diamond(texture, x, y, 4, Color.Lerp(StoneShadow, light, 0.35f));
        Diamond(texture, x, y - 1, 2, light);
        Pixel(texture, x, y - 1, Ivory);
        Paint(texture, x - 1, y + 2, 3, 1, Metal);
        Paint(texture, x, y + 3, 1, 2, Gold);
    }

    private static void Diamond(Texture2D texture, int x, int y, int radius, Color color)
    {
        for (int row = -radius; row <= radius; row++)
        {
            int half = radius - Mathf.Abs(row);
            Paint(texture, x - half, y + row, half * 2 + 1, 1, color);
        }
    }

    private static void Paint(Texture2D texture, int x, int y, int width, int height, Color color)
    {
        for (int row = y; row < y + height; row++)
        for (int column = x; column < x + width; column++)
            Pixel(texture, column, row, color);
    }

    private static void Pixel(Texture2D texture, int x, int y, Color color) =>
        texture.SetPixel(x + SidePadding, Height + BottomPadding - 1 - y, color);

    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
}
