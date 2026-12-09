using System.Collections.Generic;
using static TowerCards;

internal static class TowerCardArt
{
    public static IReadOnlyDictionary<Artwork, string[]> Patterns { get; } =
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
