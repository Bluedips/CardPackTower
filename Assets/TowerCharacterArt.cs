using UnityEngine;

internal static class TowerCharacterArt
{
    private const int Width = 32;
    private const int Height = 28;
    private const int Ink = 0x160f27;
    private const int Gold = 0xffc46c;
    private const int GoldShade = 0xae614b;
    private const int Glint = 0xfff2d0;

    public static Texture2D CreateHero()
    {
        const int Steel = 0x929b9e;
        const int SteelShadow = 0x555761;
        const int SteelLight = 0xdadad0;
        const int Cloth = 0x9e384b;
        const int ClothShadow = 0x632439;
        const int Leather = 0x72483c;
        const int Brass = 0xcfa45f;

        var art = new PixelSprite("Tower Knight");
        // The riding cloak and mail skirt sit behind the shield and sword arm.
        art.Shape(Ink, 10,9, 18,11, 18,19, 14,25, 8,26, 3,24, 6,20, 5,16);
        art.Shape(ClothShadow, 10,11, 16,12, 16,19, 13,24, 7,25, 4,24, 7,21, 6,17);
        art.Shape(Cloth, 10,12, 13,13, 12,18, 9,22, 6,24, 8,20, 8,16);
        art.Line(8,21, 11,16, 0xc35758);

        art.Shape(Ink, 10,19, 22,19, 23,23, 22,26, 24,27, 17,27, 16,23, 15,23, 14,27, 8,27, 9,24);
        art.Shape(SteelShadow, 11,20, 21,20, 21,24, 18,25, 16,22, 13,22, 12,25, 9,25);
        art.Line(10,24, 12,22, Steel);
        art.Line(18,22, 20,24, Steel);
        art.Line(9,26, 13,26, Leather);
        art.Line(18,26, 22,26, Leather);

        art.Shape(Ink, 11,11, 18,9, 22,10, 24,14, 23,18, 21,18, 21,23, 11,23, 11,18, 9,17);
        art.Shape(SteelShadow, 11,13, 17,10, 21,11, 23,14, 22,17, 20,17, 20,22, 12,22, 12,17, 10,16);
        art.Shape(Cloth, 12,12, 19,11, 20,15, 19,19, 20,22, 13,22, 12,17);
        art.Shape(0xc65b53, 13,12, 17,12, 16,18, 14,21, 13,20);
        art.Line(12,18, 19,17, Leather);
        art.Point(16,18, Brass);
        art.Line(21,13, 22,15, SteelLight);
        art.Point(21,16, Steel);

        // The helmet has an open face, a nasal guard and a visible mail coif.
        art.Shape(Ink, 10,5, 13,2, 16,1, 20,3, 22,6, 21,11, 19,13, 13,13, 10,10);
        art.Shape(SteelShadow, 11,6, 14,3, 16,2, 19,4, 21,6, 20,10, 18,12, 13,12, 11,10);
        art.Shape(Steel, 11,7, 13,4, 16,2, 19,4, 20,6, 17,7);
        art.Line(13,5, 16,3, SteelLight);
        art.Line(12,7, 19,6, Brass);
        art.Shape(0xca8c68, 15,8, 20,7, 20,10, 18,11, 15,10);
        art.Point(18,8, Ink);
        art.Line(20,7, 20,10, SteelLight);
        art.Point(12,9, Steel);
        art.Point(13,10, Steel);
        art.Point(14,11, Steel);
        art.Point(16,11, Steel);

        // Straight steel blade and a simple crossguard.
        art.Line(23,14, 30,5, Ink);
        art.Line(24,14, 31,5, Ink);
        art.Line(24,13, 30,5, SteelShadow);
        art.Line(24,12, 30,4, SteelLight);
        art.Line(22,11, 27,14, Brass);
        art.Line(23,13, 22,15, Leather);
        art.Point(22,15, Brass);
        art.Point(24,14, Steel);

        // The tapered shield carries a small painted tower.
        art.Shape(Ink, 5,12, 10,11, 15,12, 15,19, 12,23, 9,25, 6,21, 4,17);
        art.Shape(Brass, 5,13, 10,12, 14,13, 14,18, 12,22, 9,24, 7,21, 5,17);
        art.Shape(0x304453, 6,14, 10,13, 13,14, 13,18, 11,21, 9,22, 7,19);
        art.Shape(0x53707a, 6,14, 10,13, 11,14, 10,18, 8,20, 7,18);
        art.Line(8,19, 11,19, SteelLight);
        art.Line(9,17, 10,17, SteelLight);
        art.Line(9,18, 10,18, SteelLight);
        art.Point(8,16, SteelLight);
        art.Point(11,16, SteelLight);
        art.Line(8,17, 11,17, SteelLight);
        art.Point(6,13, Glint);
        return art.Complete();
    }

    public static Texture2D[] CreateMonsters(bool bosses) => bosses
        ? new[] { CreateGoblin(true), CreateBat(true), CreateWraith(true) }
        : new[] { CreateGoblin(false), CreateCaveRat(), CreateSkeleton(), CreateBat(false),
            CreateFallenKnight(), CreateWraith(false) };

    private static Texture2D CreateGoblin(bool boss)
    {
        var art = new PixelSprite(boss ? "Cavern King" : "Cave Raider");
        const int Moss = 0x91a266;
        const int DarkMoss = 0x576b46;
        const int Hide = 0x75503a;

        art.Shape(Ink, 8,20, 23,18, 25,23, 24,27, 17,27, 16,23, 14,23, 12,27, 6,27, 7,23);
        art.Shape(Hide, 10,20, 21,20, 23,23, 21,25, 18,25, 17,22, 12,22, 10,25, 8,25);
        art.Line(8,25, 12,25, DarkMoss);
        art.Line(18,25, 22,25, DarkMoss);
        art.Shape(Ink, 7,13, 10,10, 20,9, 25,12, 27,17, 23,21, 18,22, 10,21, 7,18);
        art.Shape(Hide, 9,13, 13,11, 21,11, 24,13, 25,17, 22,20, 11,20, 9,17);
        art.Shape(0xb38759, 11,13, 18,12, 20,14, 18,18, 12,18);
        art.Line(13,13, 19,18, 0x4a342e);
        art.Line(11,18, 21,19, 0x3d2a2b);
        art.Point(16,19, GoldShade);
        art.Shape(Ink, 7,8, 12,8, 12,4, 17,3, 22,5, 25,4, 23,9, 21,13, 16,14, 11,12);
        art.Shape(DarkMoss, 8,9, 13,9, 13,5, 17,4, 21,6, 24,5, 22,9, 20,12, 16,13, 12,11);
        art.Shape(Moss, 11,9, 14,7, 19,6, 21,8, 19,11, 15,12, 12,11);
        art.Line(14,8, 16,8, Ink);
        art.Point(15,8, 0xffdd89);
        art.Line(12,11, 17,11, Ink);
        art.Point(13,12, Glint);
        art.Point(17,12, Glint);

        if (boss)
        {
            art.Crown(17, 1);
            art.Shape(Ink, 3,5, 7,3, 10,7, 10,10, 6,12, 3,9);
            art.Shape(0x8b7969, 4,5, 7,4, 9,7, 9,9, 6,10, 4,8);
            art.Line(5,6, 7,5, 0xd5bc90);
            art.Line(7,10, 11,19, Hide);
            art.Line(20,13, 24,13, Gold);
            art.Line(21,14, 25,15, GoldShade);
            art.Gem(18, 16, Gold, 0x6c4264);
        }
        else
        {
            art.Line(5,9, 9,16, 0x655760);
            art.Line(4,8, 8,14, 0xc9c1a3);
            art.Line(6,15, 11,12, GoldShade);
            art.Line(9,16, 11,18, Moss);
            art.Point(22,8, Gold);
        }
        return art.Complete();
    }

    private static Texture2D CreateCaveRat()
    {
        var art = new PixelSprite("Cave Rat");
        art.Line(22,23, 29,23, Ink);
        art.Line(29,23, 31,18, Ink);
        art.Line(24,22, 29,22, 0x97666a);
        art.Line(29,22, 30,18, 0x97666a);
        art.Shape(Ink, 2,21, 6,17, 9,13, 13,14, 18,12, 23,14, 27,18, 27,23, 23,25, 17,24, 12,26, 7,25, 3,24);
        art.Shape(0x60424a, 3,21, 7,17, 10,14, 13,16, 18,13, 23,15, 26,19, 26,22, 22,24, 17,23, 11,25, 7,24, 4,23);
        art.Shape(0xa08372, 6,20, 10,16, 13,17, 17,14, 21,14, 24,17, 21,20, 16,19, 11,22, 7,22);
        art.Shape(0xbe9980, 8,18, 11,17, 14,18, 12,20, 8,21);
        art.Shape(0x7a5657, 13,19, 18,18, 22,18, 23,22, 20,23, 17,21, 14,23);
        art.Shape(0x9b686c, 10,14, 12,15, 12,18, 10,17, 9,16);
        art.Point(8,18, Ink);
        art.Point(7,18, 0xffbe75);
        art.Point(3,21, 0xb77b75);
        art.Line(4,22, 6,23, 0xe4cbb5);
        art.Line(9,24, 6,25, 0xa36e64);
        art.Line(22,24, 25,24, 0xa36e64);
        art.Point(21,16, 0xc4a585);
        return art.Complete();
    }

    private static Texture2D CreateSkeleton()
    {
        var art = new PixelSprite("Ossuary Guard");
        const int Bone = 0xe1cbaa;
        const int OldBone = 0x9d846e;
        art.Shape(Ink, 8,11, 13,10, 19,10, 23,13, 23,20, 21,25, 24,27, 17,27, 15,22, 14,23, 13,27, 7,27, 9,23, 10,19, 7,17);
        art.Line(12,20, 10,25, OldBone);
        art.Line(16,20, 20,25, OldBone);
        art.Line(13,21, 11,24, Bone);
        art.Line(17,21, 20,24, Bone);
        art.Line(8,26, 12,26, Bone);
        art.Line(18,26, 22,26, Bone);

        art.Shape(0x374956, 10,13, 18,11, 22,14, 21,19, 17,22, 11,20);
        art.Line(14,13, 17,19, OldBone);
        art.Line(12,14, 18,14, Bone);
        art.Line(13,16, 19,16, Bone);
        art.Line(14,18, 18,18, OldBone);
        art.Line(10,13, 8,17, Bone);
        art.Line(20,13, 22,17, Bone);
        art.Shape(Ink, 10,5, 12,3, 19,3, 21,6, 20,10, 17,13, 13,12, 10,9);
        art.Shape(OldBone, 11,5, 13,4, 18,4, 20,6, 19,10, 16,12, 13,11, 11,8);
        art.Shape(Bone, 11,6, 14,5, 18,5, 19,7, 17,10, 13,10, 11,8);
        art.Line(12,7, 14,7, Ink);
        art.Point(17,7, Ink);
        art.Line(13,10, 16,10, Ink);
        art.Line(5,7, 9,25, 0x634239);
        art.Line(4,7, 7,23, 0xc29462);
        art.Shape(0x94a3a3, 2,1, 6,5, 5,9, 2,7);
        art.Line(2,3, 3,7, 0xd6dbcb);
        art.Shape(0x96634c, 20,14, 27,13, 29,16, 27,21, 23,23, 20,20);
        art.Shape(0x573d3c, 21,15, 27,14, 27,18, 25,21, 23,21, 21,19);
        art.Point(24,16, Gold);
        return art.Complete();
    }

    private static Texture2D CreateFallenKnight()
    {
        var art = new PixelSprite("Fallen Knight");
        const int Iron = 0x515865;
        const int Edge = 0xa6a8a4;
        const int Burgundy = 0x752f45;
        art.Shape(Ink, 9,10, 20,9, 25,13, 29,24, 24,26, 17,25, 13,26, 7,25, 6,21);
        art.Shape(Burgundy, 10,12, 21,11, 25,15, 27,24, 22,25, 18,23, 13,25, 8,24);
        art.Line(25,16, 26,23, 0xae4d5c);
        art.Shape(Ink, 11,15, 22,15, 23,20, 22,25, 24,27, 18,27, 17,22, 15,22, 14,27, 8,27, 9,23);
        art.Shape(Iron, 11,19, 20,18, 21,23, 20,25, 18,25, 17,21, 13,22, 13,25, 10,25);
        art.Line(10,24, 12,24, Edge);
        art.Line(18,24, 20,24, Edge);
        art.Shape(Iron, 8,13, 13,10, 20,10, 24,13, 23,16, 21,17, 20,21, 12,20, 11,17, 8,16);
        art.Line(9,13, 13,12, Edge);
        art.Line(19,12, 23,13, Edge);
        art.Shape(0x353243, 13,13, 18,12, 20,14, 18,18, 14,18);
        art.Line(13,16, 19,16, 0xa17556);
        art.Point(16,16, Gold);
        art.Shape(Ink, 10,5, 13,2, 19,2, 22,5, 22,11, 18,14, 12,13, 9,10);
        art.Shape(Iron, 10,6, 13,3, 19,3, 21,5, 21,10, 18,12, 13,12, 10,9);
        art.Line(13,4, 18,4, Edge);
        art.Line(10,7, 20,7, Ink);
        art.Line(12,7, 16,7, 0xf18a6e);
        art.Line(13,9, 18,9, 0x85898d);
        art.Point(12,10, Edge);

        art.Shape(Ink, 1,17, 4,16, 9,18, 11,20, 9,22, 5,21, 1,19);
        art.Shape(Edge, 2,17, 5,17, 10,19, 8,21, 3,19);
        art.Line(4,18, 8,20, 0x6b6e78);
        art.Line(8,17, 8,22, GoldShade);
        art.Line(9,19, 12,20, Iron);
        art.Point(12,20, Gold);
        return art.Complete();
    }

    private static Texture2D CreateBat(bool boss)
    {
        var art = new PixelSprite(boss ? "Bloodwing Queen" : "Tower Bat");
        for (int side = 0; side < 2; side++)
        {
            art.Mirrored = side == 1;
            art.Shape(Ink, 0,6, 4,8, 8,11, 12,12, 16,9, 17,16, 13,23, 10,20, 8,22, 6,18, 3,18, 2,14);
            art.Shape(boss ? 0x752541 : 0x49344d, 1,8, 5,10, 8,12, 12,13, 15,11, 16,15, 13,21, 10,18, 8,20, 6,16, 3,17);
            art.Shape(boss ? 0xb44862 : 0x76566e, 2,10, 8,14, 13,14, 12,18, 9,16, 8,18, 6,15, 4,16);
            art.Line(2,9, 8,14, boss ? 0xe6a57d : 0xb48983);
            art.Line(8,14, 8,19, boss ? 0xd66976 : 0x946573);
            art.Line(8,14, 12,19, boss ? 0xd66976 : 0x946573);
            if (boss)
            {
                art.Gem(4, 12, 0xffd7ef, 0xbf4c85);
                art.Spark(4, 6, Gold);
            }
        }
        art.Mirrored = false;
        art.Shape(Ink, 11,10, 12,5, 15,8, 17,8, 20,5, 21,10, 22,17, 19,21, 17,25, 14,25, 12,21, 10,17);
        art.Shape(boss ? 0x773b53 : 0x514355, 12,11, 13,8, 15,9, 18,9, 19,8, 20,11, 20,17, 17,23, 15,23, 12,18);
        art.Shape(boss ? 0xc57787 : 0x9d807e, 13,12, 19,12, 20,15, 17,19, 15,19, 12,15);
        art.Line(13,14, 14,14, Ink);
        art.Line(17,14, 18,14, Ink);
        art.Point(14,14, 0xffe5a7);
        art.Point(17,14, 0xffe5a7);
        art.Line(14,17, 17,17, Ink);
        art.Point(14,18, Glint);
        art.Point(17,18, Glint);
        if (boss)
        {
            art.Crown(16, 2);
            art.Line(13,19, 16,22, GoldShade);
            art.Line(16,22, 19,19, GoldShade);
            art.Gem(16, 21, Gold, 0xac4373);
        }
        return art.Complete();
    }

    private static Texture2D CreateWraith(bool boss)
    {
        var art = new PixelSprite(boss ? "Tower Sovereign" : "Horned Wraith");
        art.Shape(Ink, 4,23, 7,15, 12,12, 20,12, 25,15, 28,25, 24,26, 20,24, 17,27, 13,26, 10,24, 6,26);
        art.Shape(0x492e50, 6,23, 8,16, 13,13, 19,13, 24,16, 26,24, 24,25, 20,22, 16,26, 13,24, 10,22, 7,25);
        art.Shape(0x85566d, 8,21, 9,17, 14,15, 12,21, 9,23);
        art.Shape(0x85566d, 24,21, 23,17, 18,15, 20,21, 23,23);
        art.Shape(0x3f2443, 14,16, 18,16, 19,22, 16,25, 13,22);
        for (int side = 0; side < 2; side++)
        {
            art.Mirrored = side == 1;
            art.Shape(Ink, 8,4, 10,5, 11,8, 15,10, 15,14, 11,14, 8,10);
            art.Shape(boss ? GoldShade : 0xa34c67, 9,5, 10,8, 13,10, 14,12, 11,12, 9,9);
            art.Line(10,8, 12,10, boss ? Gold : 0xf58d9c);
        }
        art.Mirrored = false;
        art.Shape(Ink, 11,11, 13,7, 19,7, 21,11, 21,15, 18,19, 14,19, 11,15);
        art.Shape(0x925c78, 12,11, 14,8, 18,8, 20,11, 20,14, 18,17, 14,17, 12,14);
        art.Shape(0xe1c2a0, 13,11, 15,9, 18,9, 19,11, 18,14, 14,14);
        art.Line(13,12, 15,13, Ink);
        art.Line(17,13, 19,12, Ink);
        art.Point(14,13, 0xffe187);
        art.Point(18,13, 0xffe187);
        art.Line(15,16, 17,16, Ink);
        if (boss)
        {
            art.Crown(16, 2);
            art.Line(8,17, 6,23, Gold);
            art.Line(24,17, 26,23, Gold);
            art.Gem(16, 21, 0xffdb98, 0xb5456f);
            art.Spark(5, 13, 0xffa1ba);
            art.Spark(26, 11, 0xffa1ba);
        }
        else
        {
            art.Gem(16, 21, 0xff93af, 0xb5456f);
            art.Line(10,19, 8,23, 0x96889d);
            art.Line(22,19, 24,23, 0x96889d);
            art.Point(7,23, 0xcfb8bf);
            art.Point(24,20, 0xcfb8bf);
        }
        return art.Complete();
    }

    private sealed class PixelSprite
    {
        private readonly Texture2D texture;
        public bool Mirrored { get; set; }

        public PixelSprite(string name)
        {
            texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(new Color32[Width * Height]);
        }

        public void Point(int x, int y, int rgb)
        {
            if (Mirrored)
                x = Width - 1 - x;
            texture.SetPixel(x, Height - 1 - y, new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
        }

        public void Line(int x0, int y0, int x1, int y1, int rgb)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (int step = 0; step <= steps; step++)
            {
                float t = step / (float)Mathf.Max(steps, 1);
                Point(Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, t)), rgb);
            }
        }

        public void Shape(int rgb, params int[] vertices)
        {
            // Sample the polygon at pixel centers to keep each edge hard.
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                bool inside = false;
                float px = x + 0.5f;
                float py = y + 0.5f;
                for (int i = 0, j = vertices.Length - 2; i < vertices.Length; j = i, i += 2)
                {
                    int y0 = vertices[i + 1], y1 = vertices[j + 1];
                    if ((y0 > py) == (y1 > py))
                        continue;
                    float crossing = vertices[i] + (py - y0) * (vertices[j] - vertices[i]) / (y1 - y0);
                    if (px < crossing)
                        inside = !inside;
                }
                if (inside)
                    Point(x, y, rgb);
            }
        }

        public void Crown(int x, int y)
        {
            Shape(Ink, x-7,y, x-3,y+3, x,y, x+3,y+3, x+7,y, x+6,y+7, x-6,y+7);
            Shape(GoldShade, x-6,y+1, x-3,y+4, x,y+1, x+3,y+4, x+6,y+1, x+5,y+6, x-5,y+6);
            Line(x-5,y+5, x+4,y+5, Gold);
            Point(x,y+2, Glint);
            Gem(x, y+4, 0x9cffff, 0x367b9e);
        }

        public void Gem(int x, int y, int light, int shade)
        {
            Shape(Ink, x,y-3, x+3,y, x,y+3, x-3,y);
            Shape(shade, x,y-2, x+2,y, x,y+2, x-2,y);
            Point(x, y-1, light);
            Point(x-1, y, light);
        }

        public void Spark(int x, int y, int color)
        {
            Line(x-1,y, x+1,y, color);
            Line(x,y-1, x,y+1, color);
            Point(x, y, Glint);
        }

        public Texture2D Complete()
        {
            texture.Apply(false, true);
            return texture;
        }
    }
}
