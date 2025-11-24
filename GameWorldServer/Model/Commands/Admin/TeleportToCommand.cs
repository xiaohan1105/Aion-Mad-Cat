using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.World;
using GameWorldServer.Model.World.Enums;
using GameWorldServer.Model.World.Services;
using MathCore;
using System;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "teleportto", "goto")]
    public sealed class TeleportToCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            string name = string.Join(" ", parameters).Trim();
            #region Selection
            if (name.Equals("Sanctum", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Sanctum, 1322, 1511, 568);
            }
            else if (name.Equals("Kaisinel", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Kaisinel, 2155, 1567, 1205);
            }
            else if (name.Equals("Poeta", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Poeta, 806, 1242, 119);
            }
            else if (name.Equals("Melponeh", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Poeta, 426, 1740, 119);
            }
            else if (name.Equals("Verteron", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Verteron, 1643, 1500, 119);
            }
            else if (name.Equals("Cantas", StringComparison.OrdinalIgnoreCase) || name.Equals("Cantas Coast", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Verteron, 2384, 788, 102);
            }
            else if (name.Equals("Ardus", StringComparison.OrdinalIgnoreCase) || name.Equals("Ardus Shrine", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Verteron, 2333, 1817, 193);
            }
            else if (name.Equals("Pilgrims", StringComparison.OrdinalIgnoreCase) || name.Equals("Pilgrims Respite", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Verteron, 2063, 2412, 274);
            }
            else if (name.Equals("Tolbas", StringComparison.OrdinalIgnoreCase) || name.Equals("Tolbas Village", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Verteron, 1291, 2206, 142);
            }
            else if (name.Equals("Eltnen", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 343, 2724, 264);
            }
            else if (name.Equals("Golden", StringComparison.OrdinalIgnoreCase) || name.Equals("Golden Bough Garrison", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 688, 431, 332);
            }
            else if (name.Equals("Eltnen Observatory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 1779, 883, 422);
            }
            else if (name.Equals("Novan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 947, 2215, 252);
            }
            else if (name.Equals("Agairon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 1921, 2045, 361);
            }
            else if (name.Equals("Kuriullu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 2411, 2724, 361);
            }
            else if (name.Equals("Kyola", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 1523, 526, 358);
            }
            else if (name.Equals("Sataloc", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Eltnen, 201, 1214, 286);
            }
            else if (name.Equals("Theobomos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 1398, 1557, 31);
            }
            else if (name.Equals("Jamanok", StringComparison.OrdinalIgnoreCase) || name.Equals("Jamanok Inn", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 458, 1257, 127);
            }
            else if (name.Equals("Meniherk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 1396, 1560, 31);
            }
            else if (name.Equals("obsvillage", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 2234, 2284, 50);
            }
            else if (name.Equals("Josnack", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 901, 2774, 62);
            }
            else if (name.Equals("Anangke", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Theobomos, 2681, 847, 138);
            }
            else if (name.Equals("Heiron", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 2540, 343, 411);
            }
            else if (name.Equals("Heiron Observatory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 1423, 1334, 175);
            }
            else if (name.Equals("Senea", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 971, 686, 135);
            }
            else if (name.Equals("Jeiaparan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 1635, 2693, 115);
            }
            else if (name.Equals("Changarnerk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 916, 2256, 157);
            }
            else if (name.Equals("Kishar", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 1999, 1391, 118);
            }
            else if (name.Equals("Arbolu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 170, 1662, 120);
            }
            else if (name.Equals("reaper", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Heiron, 2767, 1867, 154);
            }
            else if (name.Equals("Pandaemonium", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Pandaemonium, 1679, 1400, 195);
            }
            else if (name.Equals("Marchutan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Marchutan, 1557, 1429, 266);
            }
            else if (name.Equals("Ishalgen", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Ishalgen, 529, 2449, 281);
            }
            else if (name.Equals("Anturon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Ishalgen, 940, 1707, 259);
            }
            else if (name.Equals("Altgard", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Altgard, 1748, 1807, 254);
            }
            else if (name.Equals("Basfelt", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Altgard, 1903, 696, 260);
            }
            else if (name.Equals("Trader", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Altgard, 2680, 1024, 311);
            }
            else if (name.Equals("Impetusium", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Altgard, 2643, 1658, 324);
            }
            else if (name.Equals("Altgard Observatory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Altgard, 1468, 2560, 299);
            }
            else if (name.Equals("Morheim", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 308, 2274, 449);
            }
            else if (name.Equals("Desert", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 634, 900, 360);
            }
            else if (name.Equals("Slag", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 1772, 1662, 197);
            }
            else if (name.Equals("Kellan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 1070, 2486, 239);
            }
            else if (name.Equals("Alsig", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 2387, 1742, 102);
            }
            else if (name.Equals("Morheim Observatory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 2794, 1122, 171);
            }
            else if (name.Equals("Halabana", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Morheim, 2346, 2219, 127);
            }
            else if (name.Equals("Brusthonin", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 2917, 2421, 15);
            }
            else if (name.Equals("Baltasar", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 1413, 2013, 51);
            }
            else if (name.Equals("Bollu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 840, 2016, 307);
            }
            else if (name.Equals("Edge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 1523, 374, 231);
            }
            else if (name.Equals("Bubu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 526, 848, 76);
            }
            else if (name.Equals("Settlers", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Brusthonin, 2917, 2417, 15);
            }
            else if (name.Equals("Beluslan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 398, 400, 222);
            }
            else if (name.Equals("Besfer", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 533, 1866, 262);
            }
            else if (name.Equals("Kidorun", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 1243, 819, 260);
            }
            else if (name.Equals("Red Mane", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 2358, 1241, 470);
            }
            else if (name.Equals("Kistenian", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 1942, 513, 412);
            }
            else if (name.Equals("Hoarfrost", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Beluslan, 2431, 2063, 579);
            }
            else if (name.Equals("Inggison", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 1335, 276, 590);
            }
            else if (name.Equals("Ufob", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 382, 951, 460);
            }
            else if (name.Equals("Soteria", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 2713, 1477, 382);
            }
            else if (name.Equals("Hanarkand", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 1892, 1748, 327);
            }
            else if (name.Equals("Gelkmaros", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Gelkmaros, 1763, 2911, 554);
            }
            else if (name.Equals("Subterranea", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Gelkmaros, 2503, 2147, 464);
            }
            else if (name.Equals("Rhonnam", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Gelkmaros, 845, 1737, 354);
            }
            else if (name.Equals("Silentera", StringComparison.OrdinalIgnoreCase) || name.Equals("Silentera Canyon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600010000, 583, 767, 300);
            }
            else if (name.Equals("Teminon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2256, 667, 1527); // 5.3
            }
            else if (name.Equals("Primum", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 583, 2535, 1636); // 5.3
            }
            else if (name.Equals("Tigraki", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 539, 1100, 2843);
            }
            else if (name.Equals("Magos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 1769, 139, 2938); // 5.3
            }
            else if (name.Equals("Tokanu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 989, 2883, 3033); // 5.3
            }
            else if (name.Equals("Leibos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2136, 1943, 1597);
            }
            else if (name.Equals("Soufre", StringComparison.OrdinalIgnoreCase) || name.Equals("1141", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 1379, 1187, 1537);
            }
            else if (name.Equals("Siel occi", StringComparison.OrdinalIgnoreCase) || name.Equals("1131", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2792, 2609, 1504);
            }
            else if (name.Equals("Siel ori", StringComparison.OrdinalIgnoreCase) || name.Equals("1132", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2608, 2853, 1530);
            }
            else if (name.Equals("Roah", StringComparison.OrdinalIgnoreCase) || name.Equals("1211", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2735, 801, 2894);
            }
            else if (name.Equals("Asteria", StringComparison.OrdinalIgnoreCase) || name.Equals("1251", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 722, 2961, 2921);
            }
            else if (name.Equals("Krotan", StringComparison.OrdinalIgnoreCase) || name.Equals("1221", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2057, 1275, 2987);
            }
            else if (name.Equals("Kysis", StringComparison.OrdinalIgnoreCase) || name.Equals("1231", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 2506, 2109, 3074);
            }
            else if (name.Equals("Miren", StringComparison.OrdinalIgnoreCase) || name.Equals("1241", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Reshanta, 1789, 2269, 2951);
            } 
            else if (name.Equals("Avidite", StringComparison.OrdinalIgnoreCase) || name.Equals("2011", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 887, 1979, 341);
            }
            else if (name.Equals("Dragon", StringComparison.OrdinalIgnoreCase) || name.Equals("2021", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Inggison, 1729, 2236, 329);
            }
            else if (name.Equals("Vorgaltem", StringComparison.OrdinalIgnoreCase) || name.Equals("3011", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Gelkmaros, 1198, 806, 314);
            }
            else if (name.Equals("Pourpre", StringComparison.OrdinalIgnoreCase) || name.Equals("3021", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, (int)WorldMapType.Gelkmaros, 1882, 1042, 331);
            }
            else if (name.Equals("Haramel", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300200000, 176, 21, 144);
            }
            else if (name.Equals("Nochsana", StringComparison.OrdinalIgnoreCase) || name.Equals("NTC", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300030000, 513, 668, 331);
            }
            else if (name.Equals("Arcanis", StringComparison.OrdinalIgnoreCase) || name.Equals("Sky Temple of Arcanis", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320050000, 177, 229, 536);
            }
            else if (name.Equals("Fire Temple", StringComparison.OrdinalIgnoreCase) || name.Equals("FT", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320100000, 144, 312, 123);
            }
            else if (name.Equals("Kromede", StringComparison.OrdinalIgnoreCase) || name.Equals("Kromede Trial", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300230000, 248, 244, 189);
            }
            else if (name.Equals("Steel Rake", StringComparison.OrdinalIgnoreCase) || name.Equals("SR", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300100000, 237, 506, 948);
            }
            else if (name.Equals("Steel Rake Lower", StringComparison.OrdinalIgnoreCase) || name.Equals("SR Low", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300100000, 283, 453, 903);
            }
            else if (name.Equals("Steel Rake Middle", StringComparison.OrdinalIgnoreCase) || name.Equals("SR Mid", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300100000, 283, 453, 953);
            }
            else if (name.Equals("Indratu", StringComparison.OrdinalIgnoreCase) || name.Equals("Indratu Fortress", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310090000, 562, 335, 1015);
            }
            else if (name.Equals("Azoturan", StringComparison.OrdinalIgnoreCase) || name.Equals("Azoturan Fortress", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310100000, 458, 428, 1039);
            }
            else if (name.Equals("Bio Lab", StringComparison.OrdinalIgnoreCase) || name.Equals("Aetherogenetics Lab", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310050000, 225, 244, 133);
            }
            else if (name.Equals("Adma", StringComparison.OrdinalIgnoreCase) || name.Equals("Adma Stronghold", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320130000, 450, 200, 168);
            }
            else if (name.Equals("Alquimia", StringComparison.OrdinalIgnoreCase) || name.Equals("Alquimia Research Center", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320110000, 603, 527, 200);
            }
            else if (name.Equals("Draupnir", StringComparison.OrdinalIgnoreCase) || name.Equals("Draupnir Cave", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320080000, 491, 373, 622);
            }
            else if (name.Equals("Theobomos Lab", StringComparison.OrdinalIgnoreCase) || name.Equals("Theobomos Research Lab", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310110000, 477, 201, 170);
            }
            else if (name.Equals("Dark Poeta", StringComparison.OrdinalIgnoreCase) || name.Equals("DP", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300040000, 1214, 412, 140);
            }
            else if (name.Equals("Sulfur", StringComparison.OrdinalIgnoreCase) || name.Equals("Sulfur Tree Nest", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300060000, 462, 345, 163);
            }
            else if (name.Equals("Right Wing", StringComparison.OrdinalIgnoreCase) || name.Equals("Right Wing Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300090000, 263, 386, 103);
            }
            else if (name.Equals("Left Wing", StringComparison.OrdinalIgnoreCase) || name.Equals("Left Wing Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300080000, 672, 606, 321);
            }
            else if (name.Equals("Asteria Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300050000, 467.95233f, 566.6705f, 201.70262f);
            }
            else if (name.Equals("Miren Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300130000, 527, 120, 176);
            }
            else if (name.Equals("Kysis Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300120000, 528, 121, 176);
            }
            else if (name.Equals("Krotan Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300140000, 528, 109, 176);
            }
            else if (name.Equals("Roah Chamber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300070000, 504, 396, 94);
            }
            else if (name.Equals("Miren Barrack", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301290000, 527, 120, 176);
            }
            else if (name.Equals("Kysis Barrack", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301280000, 528, 121, 176);
            }
            else if (name.Equals("Krotan Barrack", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301300000, 528, 109, 176);
            }
            else if (name.Equals("Miren Barrack Legion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301250000, 527, 120, 176);
            }
            else if (name.Equals("Kysis Barrack Legion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301240000, 528, 121, 176);
            }
            else if (name.Equals("Krotan Barrack Legion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301260000, 528, 109, 176);
            }
            else if (name.Equals("Dredgion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300110000, 414, 193, 431);
            }
            else if (name.Equals("Chantra", StringComparison.OrdinalIgnoreCase) || name.Equals("Chantra Dredgion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300210000, 414, 193, 431);
            }
            else if (name.Equals("Terath", StringComparison.OrdinalIgnoreCase) || name.Equals("Terath Dredgion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300440000, 414, 193, 431);
            }
            else if (name.Equals("Taloc", StringComparison.OrdinalIgnoreCase) || name.Equals("Taloc's Hollow", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300190000, 200, 214, 1099);
            }
            else if (name.Equals("Udas", StringComparison.OrdinalIgnoreCase) || name.Equals("Udas Temple", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300150000, 637, 657, 134);
            }
            else if (name.Equals("Udas Lower", StringComparison.OrdinalIgnoreCase) || name.Equals("Udas Lower Temple", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300160000, 1146, 277, 116);
            }
            else if (name.Equals("Beshmundir", StringComparison.OrdinalIgnoreCase) || name.Equals("BT", StringComparison.OrdinalIgnoreCase) || name.Equals("Beshmundir Temple", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300170000, 1477, 237, 243);
            }
            else if (name.Equals("Padmaraska Cave", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320150000, 385, 506, 66);
            }
            else if (name.Equals("Karamatis 0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310010000, 221, 250, 206);
            }
            else if (name.Equals("Karamatis 1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310020000, 312, 274, 206);
            }
            else if (name.Equals("Karamatis 2", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310120000, 221, 250, 206);
            }
            else if (name.Equals("Aerdina", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310030000, 275, 168, 205);
            }
            else if (name.Equals("Geranaia", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310040000, 275, 168, 205);
            }
            else if (name.Equals("Sliver", StringComparison.OrdinalIgnoreCase) || name.Equals("Sliver of Darkness", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310070000, 247, 249, 1392);
            }
            else if (name.Equals("Space", StringComparison.OrdinalIgnoreCase) || name.Equals("Space of Destiny", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320070000, 246, 246, 125);
            }
            else if (name.Equals("Ataxiar 1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320010000, 221, 250, 206);
            }
            else if (name.Equals("Ataxiar 2", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320020000, 221, 250, 206);
            }
            else if (name.Equals("Bregirun", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320030000, 275, 168, 205);
            }
            else if (name.Equals("Nidalber", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320040000, 275, 168, 205);
            }
            else if (name.Equals("Sanctum Arena", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310080000, 275, 242, 159);
            }
            else if (name.Equals("Triniel Arena", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 320090000, 275, 239, 159);
            }
            else if (name.Equals("Crucible 1-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 380, 350, 95);
            }
            else if (name.Equals("Crucible 1-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 346, 350, 96);
            }
            else if (name.Equals("Crucible 5-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1265, 821, 359);
            }
            else if (name.Equals("Crucible 5-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1256, 797, 359);
            }
            else if (name.Equals("Crucible 6-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1596, 150, 129);
            }
            else if (name.Equals("Crucible 6-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1628, 155, 126);
            }
            else if (name.Equals("Crucible 7-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1813, 797, 470);
            }
            else if (name.Equals("Crucible 7-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1785, 797, 470);
            }
            else if (name.Equals("Crucible 8-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1776, 1728, 304);
            }
            else if (name.Equals("Crucible 8-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1776, 1760, 304);
            }
            else if (name.Equals("Crucible 9-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1357, 1748, 320);
            }
            else if (name.Equals("Crucible 9-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1334, 1741, 316);
            }
            else if (name.Equals("Crucible 10-0", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1750, 1255, 395);
            }
            else if (name.Equals("Crucible 10-1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300300000, 1761, 1280, 395);
            }
            else if (name.Equals("Arena Of Chaos - 1", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 1332, 1078, 340);
            }
            else if (name.Equals("Arena Of Chaos - 2", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 599, 1854, 227);
            }
            else if (name.Equals("Arena Of Chaos - 3", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 663, 265, 512);
            }
            else if (name.Equals("Arena Of Chaos - 4", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 1840, 1730, 302);
            }
            else if (name.Equals("Arena Of Chaos - 5", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 1932, 1228, 270);
            }
            else if (name.Equals("Arena Of Chaos - 6", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300350000, 1949, 946, 224);
            }
            else if (name.Equals("Prison LF", StringComparison.OrdinalIgnoreCase) || name.Equals("Prison Elyos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 510010000, 256, 256, 49);
            }
            else if (name.Equals("Prison DF", StringComparison.OrdinalIgnoreCase) || name.Equals("Prison Asmos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 520010000, 256, 256, 49);
            }
            else if (name.Equals("Test Dungeon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300020000, 104, 66, 25);
            }
            else if (name.Equals("Test Basic", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 900020000, 144, 136, 20);
            }
            else if (name.Equals("Test Server", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 900030000, 300, 200, 79);
            }
            else if (name.Equals("Test GiantMonster", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 900100000, 196, 187, 20);
            }
            else if (name.Equals("IDAbPro", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300010000, 270, 200, 206);
            }
            else if (name.Equals("gm", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 900030000, 665, 573, 75);
            }
            else if (name.Equals("gm_spawn", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 900030000, 176, 946, 255);
            }
            else if (name.Equals("Kaisinel Academy", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 110070000, 459, 251, 128);
            }
            else if (name.Equals("Marchutan Priory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 120080000, 577, 250, 94);
            }
            else if (name.Equals("Esoterrace", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300250000, 333, 437, 326);
            }
            else if (name.Equals("Griffoen", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1134, 1312, 1360);
            }
            else if (name.Equals("Habrok", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1602, 1611, 1361);
            }
            else if (name.Equals("Sarpan", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1374, 1455, 600);
            }
            else if (name.Equals("Nalotias Cabin", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 176, 289, 714);
            }
            else if (name.Equals("Garldar Village", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 577, 1052, 656);
            }
            else if (name.Equals("Entrance elementalis", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1414, 288, 626);
            }
            else if (name.Equals("Sgardien west", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1931, 913, 567);
            }
            else if (name.Equals("Sgardien est", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 1422, 2447, 484);
            }
            else if (name.Equals("Expedition jotun", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 930, 2208, 533);
            }
            else if (name.Equals("Lande torturee", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 2150, 1643, 398);
            }
            else if (name.Equals("Sifflelame", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 2803, 2043, 550);
            }
            else if (name.Equals("Fatalite", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600020000, 2877, 2286, 567);
            }
            else if (name.Equals("Tiamaranta", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 71, 1732, 295);
            }
            else if (name.Equals("Arbre gurrik", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 742, 2362, 108);
            }
            else if (name.Equals("Conescorie", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1366, 2659, 256);
            }
            else if (name.Equals("Notus", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1715, 484, 256);
            }
            else if (name.Equals("Cnuage", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 2779, 1020, 159);
            }
            else if (name.Equals("Petro", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 2524, 1511, 232);
            }
            else if (name.Equals("E satra", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 2165, 1538, 233);
            }
            else if (name.Equals("E basrasa", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1527, 2186, 232);
            }
            else if (name.Equals("E naduka", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1523, 884, 233);
            }
            else if (name.Equals("Ee tiamaranta", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1526, 1794, 249);
            }
            else if (name.Equals("Ew tiamaranta", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600030000, 1524, 1241, 245);
            }
            else if (name.Equals("Tiamaranta Eye", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600040000, 159, 768, 1202);
            }
            else if (name.Equals("Silus", StringComparison.OrdinalIgnoreCase) || name.Equals("5011", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 2019, 1752, 308);
            }
            else if (name.Equals("Bassen", StringComparison.OrdinalIgnoreCase) || name.Equals("6011", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 1472, 740, 67);
            }
            else if (name.Equals("Pradeth", StringComparison.OrdinalIgnoreCase) || name.Equals("6021", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 2586, 2634, 277);
            }
            else if (name.Equals("katalamely", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 398, 2718, 142);
            }
            else if (name.Equals("katalamasmo", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 361, 383, 281);
            }
            else if (name.Equals("krerunerk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 2787, 2577, 259);
            }
            else if (name.Equals("mairinerk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 2870, 291, 296);
            }
            else if (name.Equals("forest shadow", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 1696, 83, 112);
            }
            else if (name.Equals("portis", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 1943, 2937, 293);
            }
            else if (name.Equals("porte nord eremion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600050000, 2914, 1873, 396);
            }
            else if (name.Equals("danaria", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 2545, 1699, 141);
            }
            else if (name.Equals("danaria nord ely", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 63, 1927, 519);
            }
            else if (name.Equals("pepe", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 1018, 2798, 300);
            }
            else if (name.Equals("kaberinrinerk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 91, 2883, 469);
            }
            else if (name.Equals("danaria nord asmo", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 58, 1587, 520);
            }
            else if (name.Equals("phon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 816, 275, 465);
            }
            else if (name.Equals("wallinerk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 146, 345, 625);
            }
            else if (name.Equals("sauro", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600060000, 2731, 377, 245);
            }
            else if (name.Equals("idian", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600070000, 701, 693, 514);
            }
            else if (name.Equals("Pernon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 710010000, 1069, 1539, 98);
            }
            else if (name.Equals("Pernon Studio", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 710010000, 1197, 2771, 236);
            }
            else if (name.Equals("Oriel", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 700010000, 1261, 1845, 98);
            }
            else if (name.Equals("Oriel Studio", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 700010000, 2569, 1960, 182);
            }
            else if (name.Equals("Steel Rake Cabin", StringComparison.OrdinalIgnoreCase) || name.Equals("Steel Rake Solo", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300460000, 248, 244, 189);
            }
            else if (name.Equals("refuge", StringComparison.OrdinalIgnoreCase) || name.Equals("Dragon Lord Refuge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300520000, 505, 520, 240);
            }
            else if (name.Equals("stronghold", StringComparison.OrdinalIgnoreCase) || name.Equals("Tiamat Stronghold", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300510000, 1581, 1068, 492);
            }
            else if (name.Equals("harmonyTraining", StringComparison.OrdinalIgnoreCase) || name.Equals("Harmony Training Grounds", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300570000, 500, 371, 211);
            }
            else if (name.Equals("glory", StringComparison.OrdinalIgnoreCase) || name.Equals("Arena Of Glory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300550000, 500, 371, 211);
            }
            else if (name.Equals("hexway", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300700000, 682, 607, 320);
            }
            else if (name.Equals("shugotomb", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300560000, 178, 234, 543);
            }
            else if (name.Equals("unity", StringComparison.OrdinalIgnoreCase) || name.Equals("Unity Training Grounds", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301100000, 500, 371, 211);
            }
            else if (name.Equals("iu", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 600080000, 1510, 1511, 565);
            } 
            else if (name.Equals("mystic", StringComparison.OrdinalIgnoreCase) || name.Equals("Danuar Mysticarium", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300480000, 179, 122, 231);
            }
            else if (name.Equals("eternal", StringComparison.OrdinalIgnoreCase) || name.Equals("Steel Wall Bastion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300540000, 763, 268, 233);
            }
            else if (name.Equals("ophidan", StringComparison.OrdinalIgnoreCase) || name.Equals("Ophidan Bridge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300590000, 753.97736f, 560.617f, 572.875f, 90);
            }
            else if (name.Equals("infinity", StringComparison.OrdinalIgnoreCase) || name.Equals("Infinity Shard", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300800000, 118, 115, 131);
            }
            else if (name.Equals("reliquary", StringComparison.OrdinalIgnoreCase) || name.Equals("Danuar Reliquary", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301110000, 256, 257, 241);
            }
            else if (name.Equals("kamar", StringComparison.OrdinalIgnoreCase) || name.Equals("Kamar Battlefield", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301120000, 1374, 1455, 600);
            }
            else if (name.Equals("sauro", StringComparison.OrdinalIgnoreCase) || name.Equals("Sauro Supply Base", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301130000, 641, 176, 195);
            }
            else if (name.Equals("danuar", StringComparison.OrdinalIgnoreCase) || name.Equals("Danuar Sanctuary", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301380000, 388.8532f, 1183.4175f, 55.30134f, 90);
            }
            else if (name.Equals("circus", StringComparison.OrdinalIgnoreCase) || name.Equals("Nightmare Circus", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301160000, 464, 567, 201);
            }
            else if (name.Equals("jormungand", StringComparison.OrdinalIgnoreCase) || name.Equals("Jormungand Marching Route", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 301210000, 322, 490, 596);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 301210000, 758, 560, 576);
                }
            }
            else if (name.Equals("steelwall", StringComparison.OrdinalIgnoreCase) || name.Equals("Steel Wall Bastion Battlefield", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 301220000, 400, 166, 432);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 301220000, 570, 166, 432);
                }
            }
            else if (name.Equals("Illuminary", StringComparison.OrdinalIgnoreCase) || name.Equals("Illuminary Obelisk", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301230000, 321, 323, 405);
            }
            else if (name.Equals("kaldor", StringComparison.OrdinalIgnoreCase) || name.Equals("Kaldor", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 600090000, 1268, 1333, 194);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 600090000, 397, 1380, 163);
                }
            }
            else if (name.Equals("akaron", StringComparison.OrdinalIgnoreCase) || name.Equals("Akaron", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 600100000, 207, 183, 374);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 600100000, 1842, 1782, 305);
                }
            }
            else if (name.Equals("pangea", StringComparison.OrdinalIgnoreCase) || name.Equals("Belus", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 400020000, 1238, 1232, 1518);
            }
            else if (name.Equals("annex", StringComparison.OrdinalIgnoreCase) || name.Equals("Transidium Annex", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 400030000, 509, 513, 675);
            }
            else if (name.Equals("pangea2", StringComparison.OrdinalIgnoreCase) || name.Equals("Aspida", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 400040000, 1238, 1232, 1518);
            }
            else if (name.Equals("pangea3", StringComparison.OrdinalIgnoreCase) || name.Equals("Atanatos", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 400050000, 1238, 1232, 1518);
            }
            else if (name.Equals("pangea4", StringComparison.OrdinalIgnoreCase) || name.Equals("Disillon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 400060000, 1238, 1232, 1518);
            }
            else if (name.Equals("wisplight", StringComparison.OrdinalIgnoreCase) || name.Equals("Elyos.WisplightAbbey", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 130090000, 247, 236, 129);
            }
            else if (name.Equals("fatebound", StringComparison.OrdinalIgnoreCase) || name.Equals("Asmod.FateboundAbbey", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 140010000, 272, 266, 96);
            }
            else if (name.Equals("shugotomb2", StringComparison.OrdinalIgnoreCase) || name.Equals("Shugo Emperor's Vault", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301400000, 545.5205f, 295.1831f, 400.29556f, 30);
            }
            else if (name.Equals("baruna", StringComparison.OrdinalIgnoreCase) || name.Equals("LinkgateFoundry", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301270000, 289, 216, 311);
            }
            else if (name.Equals("runatorium", StringComparison.OrdinalIgnoreCase) || name.Equals("Runatorium", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 301310000, 270.1437f, 348.6699f, 79.44365f, 105);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 301310000, 258.5553f, 169.85149f, 79.430855f, 45);
                }
            }
            else if (name.Equals("signia", StringComparison.OrdinalIgnoreCase) || name.Equals("Signia", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 210070000, 2916.1519f, 836.4192f, 569.375f, 72);
            }
            else if (name.Equals("signia1", StringComparison.OrdinalIgnoreCase) || name.Equals("Aequis Advance Post", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 210070000, 508.38f, 1902.79f, 467.20273f, 83);
            }
            else if (name.Equals("signia2", StringComparison.OrdinalIgnoreCase) || name.Equals("Aequis Outpost", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 210070000, 2171.52f, 2905.67f, 325.25f, 44);
            }
            else if (name.Equals("vengar", StringComparison.OrdinalIgnoreCase) || name.Equals("Vengar", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 220080000, 448.34335f, 2242.4497f, 220.04858f, 24);
            }
            else if (name.Equals("vengar1", StringComparison.OrdinalIgnoreCase) || name.Equals("Dawnbreak Temple", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 220080000, 2688.6538f, 1422.5023f, 339.0829f, 23);
            }
            else if (name.Equals("vengar2", StringComparison.OrdinalIgnoreCase) || name.Equals("Whirlpool Temple", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 220080000, 1578.95f, 151.19f, 186.81342f, 55);
            }
            else if (name.Equals("raksangruins", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300610000, 829.7167f, 942.56274f, 1207.4312f, 75);
            }
            else if (name.Equals("rentusrefuge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300620000, 557.61523f, 593.1484f, 154.125f, 73);
            }
            else if (name.Equals("dragonlord", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300630000, 509.55295f, 518.0558f, 240.26651f);
            }
            else if (name.Equals("dragonsphire", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301390000, 321.51364f, 183.10413f, 1687.2552f);
            }
            else if (name.Equals("Aturam", StringComparison.OrdinalIgnoreCase) || name.Equals("Aturam Sky Fortress", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300240000, 557.3073f, 536.0754f, 600.7797f, 0);
            }
            else if (name.Equals("Rentus", StringComparison.OrdinalIgnoreCase) || name.Equals("Rentus Base", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 300280000, 557.61523f, 593.1484f, 154.125f, 73);
            }
            else if (name.Equals("seizeddanuar", StringComparison.OrdinalIgnoreCase) || name.Equals("Seized Danuar Sanctuary", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301140000, 388.8532f, 1183.4175f, 55.30134f, 90);
            }
            else if (name.Equals("idian", StringComparison.OrdinalIgnoreCase) || name.Equals("Idian Dephts", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 210090000, 671.0f, 646.0f, 514.8738f);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 220100000, 671.0f, 646.0f, 514.8738f);
                }
            }
            else if (name.Equals("lf5", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 210080000, 263.2868f, 194.33182f, 499.01782f);
            }
            else if (name.Equals("df5", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 220090000, 253.55469f, 155.04338f, 503.6178f);
            }
            else if (name.Equals("reach", StringComparison.OrdinalIgnoreCase) || name.Equals("Stonespear Reach", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301500000, 149.65219f, 264.2412f, 97.454155f);
            }
            else if (name.Equals("manor", StringComparison.OrdinalIgnoreCase) || name.Equals("Argent Manor", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301510000, 993.69604f, 1206.2352f, 65.640015f, 90);
            }
            else if (name.Equals("dragonsphirequest", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301520000, 321.51364f, 183.10413f, 1687.2552f);
            }
            else if (name.Equals("esterra", StringComparison.OrdinalIgnoreCase) || name.Equals("Esterra", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 210100000, 1422.5951f, 1257.2947f, 336.66037f, 60);
            }
            else if (name.Equals("nosra", StringComparison.OrdinalIgnoreCase) || name.Equals("Nosra", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 220110000, 1789.5037f, 1994.3834f, 198.30061f, 46);
            }
            else if (name.Equals("library", StringComparison.OrdinalIgnoreCase) || name.Equals("Library of Knowledge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301540000, 750.30023f, 513.66595f, 469.02893f, 60);
            }
            else if (name.Equals("library", StringComparison.OrdinalIgnoreCase) || name.Equals("Library of Knowledge Quest", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301570000, 683.4529f, 433.97238f, 468.86707f, 63);
            }
            else if (name.Equals("sanctuary_quest", StringComparison.OrdinalIgnoreCase) || name.Equals("Sanctuary Dungeon Quest", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301580000, 432.54764f, 492.83694f, 99.59915f, 90);
            }
            else if (name.Equals("shugotomb3", StringComparison.OrdinalIgnoreCase) || name.Equals("Fire Temple of Memory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302000000, 147.39536f, 455.12192f, 141.88219f, 90);
            }
            else if (name.Equals("admas_fall", StringComparison.OrdinalIgnoreCase) || name.Equals("Adma Ruins", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301600000, 492.9464f, 465.5458f, 173.486f, 60);
            }
            else if (name.Equals("theobomos_test", StringComparison.OrdinalIgnoreCase) || name.Equals("Elemental Lord's Laboratory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301610000, 215.1005f, 375.422f, 202.84338f, 100);
            }
            else if (name.Equals("drakenseers", StringComparison.OrdinalIgnoreCase) || name.Equals("Drakenseers_Lair", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301620000, 272.85535f, 350.14633f, 336.43332f, 90);
            }
            else if (name.Equals("runatorium_ruins", StringComparison.OrdinalIgnoreCase) || name.Equals("Runatorium Ruins", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 301680000, 258.5553f, 169.85149f, 79.430855f, 45);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 301680000, 270.1437f, 348.6699f, 79.44365f, 105);
                }
            }
            else if (name.Equals("jormungand_bonus", StringComparison.OrdinalIgnoreCase) || name.Equals("Jormungand Bridge (Bonus)", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301320000, 755.85535f, 562.14633f, 573.43332f, 85);
            }
            else if (name.Equals("hell_pass", StringComparison.OrdinalIgnoreCase) || name.Equals("Hell Pass", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301630000, 229.00113f, 171.8445f, 164.60031f, 20);
            }
            else if (name.Equals("weapon_factory", StringComparison.OrdinalIgnoreCase) || name.Equals("Mechanerks Weapons Factory", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301640000, 400.3279f, 290.5061f, 198.64015f, 60);
            }
            else if (name.Equals("garden", StringComparison.OrdinalIgnoreCase) || name.Equals("Garden of Knowledge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301550000, 1470.9073f, 766.46826f, 1035.2672f, 60);
            }
            else if (name.Equals("ashunatal", StringComparison.OrdinalIgnoreCase) || name.Equals("Ashunatal Dredgion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301650000, 414, 193, 431);
            }
            else if (name.Equals("kroban", StringComparison.OrdinalIgnoreCase) || name.Equals("Kroban Base", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301660000, 306.62512f, 909.52423f, 105.5561f, 45);
            }
            else if (name.Equals("rift", StringComparison.OrdinalIgnoreCase) || name.Equals("Rift of Oblivion", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302100000, 919.4777f, 460.33365f, 352.96f, 60);
            }
            else if (name.Equals("marching_route", StringComparison.OrdinalIgnoreCase) || name.Equals("Balaur Marching Route", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 301670000, 764.24976f, 577.43243f, 578.3397f, 90);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 301670000, 764.24976f, 577.43243f, 578.3397f, 90);
                }
            }
            else if (name.Equals("sanctum_battlefield", StringComparison.OrdinalIgnoreCase) || name.Equals("Sanctum Battlefield", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302200000, 1391.4268f, 1692.0596f, 573.2861f, 105);
            }
            else if (name.Equals("pandaemonium_battlefield", StringComparison.OrdinalIgnoreCase) || name.Equals("Pandaemonium Battlefield", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302300000, 1240.918f, 1177.3456f, 214.66058f, 15);
            }
            else if (name.Equals("kumuki", StringComparison.OrdinalIgnoreCase) || name.Equals("Kumuki Hideout", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302330000, 173.6281f, 20.820198f, 144.22491f, 60);
            }
            else if (name.Equals("golden_arena", StringComparison.OrdinalIgnoreCase) || name.Equals("Golden Arena", StringComparison.OrdinalIgnoreCase))
            {
                if (admin.Race == Race.PcLight)
                {
                    GoTo(admin, 302320000, 383.37f, 224.3448f, 231.12335f, 30);
                }
                else if (admin.Race == Race.PcDark)
                {
                    GoTo(admin, 302320000, 386.1356f, 283.4616f, 231.1234f, 90);
                }
            }
            else if (name.Equals("aether_mine", StringComparison.OrdinalIgnoreCase) || name.Equals("Aether Mine", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301690000, 323.2161f, 267.80365f, 259.34897f, 90);
            }
            else if (name.Equals("museum", StringComparison.OrdinalIgnoreCase) || name.Equals("Museum of Knowledge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301560000, 1244.3882f, 1026.1548f, 761.20197f, 60);
            }
            else if (name.Equals("tower", StringComparison.OrdinalIgnoreCase) || name.Equals("Tower of Challenge", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302400000, 223.03874f, 249.47852f, 241.08308f, 0);
            }
            else if (name.Equals("narakkalli", StringComparison.OrdinalIgnoreCase) || name.Equals("Narakkalli", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302340000, 1317.6039f, 1360.2423f, 494.76074f, 75);
            }
            else if (name.Equals("neviwind", StringComparison.OrdinalIgnoreCase) || name.Equals("Neviwind Canyon", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 302350000, 1108.7395f, 746.5648f, 336.33923f, 60);
            }
            else if (name.Equals("holy", StringComparison.OrdinalIgnoreCase) || name.Equals("Holy Tower", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 310160000, 76.61565f, 204.50403f, 419.9462f, 60);
            }
            else if (name.Equals("treasure", StringComparison.OrdinalIgnoreCase) || name.Equals("Treasure Island of Courage", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301700000, 1370.3208f, 1381.8193f, 375.19562f, 60);
            }
            else if (name.Equals("mirash", StringComparison.OrdinalIgnoreCase) || name.Equals("Mirash Sanctum", StringComparison.OrdinalIgnoreCase))
            {
                GoTo(admin, 301720000, 770.9657f, 831.978f, 520.6439f, 60);
            }
            else
            {
                admin.SendMessage("Could not find the specified name !");
            }
            #endregion
        }
        static void GoTo(PlayerObject admin, int worldId, float x, float y, float z, int h = -1)
        {
            if (h == -1) h = admin.WorldPosition.Heading;
            WorldMap nameMap = WorldService.Instance.WorldMaps[worldId];
            Vector3F coordinate = new Vector3F(x, y, z);
            if (nameMap.WorldIdTemplate.IsInstance)
            {
                TeleportService.TeleportTo(admin, nameMap.WorldId, coordinate, h, GetInstanceId(admin, nameMap.WorldId));
            }
            else
            {
                TeleportService.TeleportTo(admin, nameMap.WorldId, coordinate, admin.WorldPosition.Heading);
            }
        }
        static uint GetInstanceId(PlayerObject admin, int worldId)
        {
            var worldMap = WorldService.Instance.WorldMaps[worldId];
            if (admin.WorldPosition.WorldId == worldId)
            {
                foreach (var instance in worldMap.LevelInstances.Values)
                {
                    if(instance.IsRegistration(admin))
                    {
                        return instance.Id;
                    }
                }
            }
            var insta = InstanceService.Instance.GetNextInstance(worldId, admin.ObjectId);
            return insta.Id;
        }
    }
}
