using System.Collections.Generic;

namespace BoxAverageTracker
{
    public class T6 : IGame
    {
        static class Constants
        {
            #region Maps
            public const int C_MAPID_TRANZIT = 1;
            public const int C_MAPID_DEPOT = 2;
            public const int C_MAPID_FARM = 3;
            public const int C_MAPID_TOWN = 4;
            public const int C_MAPID_NUKETOWN = 5;
            public const int C_MAPID_MOTD = 6;
            public const int C_MAPID_DIERISE = 7;
            public const int C_MAPID_BURIED = 8;
            public const int C_MAPID_ORIGINS = 9;

            public static Dictionary<string, int> C_MAPS = new Dictionary<string, int>
            {
                { "zm_nuked", C_MAPID_NUKETOWN },
                { "zm_buried", C_MAPID_BURIED },
                { "zm_prison", C_MAPID_MOTD },
                { "zm_highrise", C_MAPID_DIERISE },
                { "zm_tomb", C_MAPID_ORIGINS },
            };
            #endregion

            #region Addresses
            public const int C_TIMEADDRESS = 0x290B8BC;

            public const int C_MAPADDRESS1 = 0x107F0B4; // map name?
            public const int C_MAPADDRESS2 = 0x107F858; // game type?
            public const int C_MAPADDRESS3 = 0x107FD70; // start location?

            public const int C_MAPNAME_ADDRESS = 0x111EDF0;
            public const int C_GAMETYPE_ADDRESS = 0x30C3574;
            public const int C_STARTLOCATION_ADDRESS = 0x30C3874;

            #region White Addresses
            public const int C_WHITEPOINTSADDRESS = 0x2347D68;
            public const int C_WHITEKILLSADDRESS = 0x111E180;
            public const int C_WHITEDOWNSADDRESS = 0x111E198;
            public const int C_WHITEREVIVESADDRESS = 0x111E19C;

            public const int C_WHITEWEAPONSLOT1 = 0x127586C;
            public const int C_WHITEWEAPONSLOT2 = 0x1275888;
            public const int C_WHITEWEAPONSLOT3 = 0x12758A4;
            public const int C_WHITEWEAPONSLOT4 = 0x12758C0;
            public const int C_WHITEWEAPONSLOT5 = 0x12758DC;
            public const int C_WHITEWEAPONSLOT6 = 0x12758F8;
            public const int C_WHITEWEAPONSLOT7 = 0x1275914;
            public const int C_WHITEWEAPONSLOT8 = 0x1275930;
            public const int C_WHITEWEAPONSLOT9 = 0x127594C;
            public const int C_WHITEWEAPONSLOT10 = 0x1275968;
            public const int C_WHITEWEAPONSLOT11 = 0x1275984;
            public const int C_WHITEWEAPONSLOT12 = 0x12759A0;

            public const int C_WHITEAMMOSSLOT1 = 0x1275A34;
            public const int C_WHITEAMMOSSLOT1_2 = 0x12759F8;
            public const int C_WHITEAMMOSSLOT2 = 0x1275A3C;
            public const int C_WHITEAMMOSSLOT2_2 = 0x1275A00;
            public const int C_WHITEAMMOSSLOT3 = 0x1275A44;
            public const int C_WHITEAMMOSSLOT3_2 = 0x1275A08;
            #endregion

            #region Blue Addresses

            #endregion

            #region Yellow Addresses

            #endregion

            #region Green Addresses

            #endregion
            #endregion
        }

        public string Name => "Black Ops II";

        public bool IsGame => BoxTracker.ReadInt(0x401337) == -402650513;

        // pluto only because thats mandatory for wrs
        public string[] ProcessNames { get; } =
        {
            "plutonium-bootstrapper-win32"
        };

        public bool HasHitBox(int prevPoints, int currPoints, int prevKills, int currKills, int prevDowns, int currDowns)
        {
            return prevDowns == currDowns
                && ((prevPoints - currPoints >= 920 && prevPoints - currPoints <= 950)
                || (prevPoints - currPoints >= 880 && prevPoints - currPoints <= 900 && currKills - prevKills == 1)
                || prevPoints - currPoints == 10);
        }

        public int MapId
        {
            get
            {
                string mapName = MapName;
                string gameType = GameType;
                string startLocation = StartLocation;
                bool valid = Constants.C_MAPS.ContainsKey(mapName);

                // survival maps
                if (mapName == "zm_transit")
                {
                    // actual transit is always zclassic
                    if (gameType == "zclassic")
                    {
                        return Constants.C_MAPID_TRANZIT;
                    }

                    switch (startLocation)
                    {
                        case "transit": return Constants.C_MAPID_DEPOT;
                        case "farm": return Constants.C_MAPID_FARM;
                        case "town": return Constants.C_MAPID_TOWN;
                    }
                }

                return valid ? Constants.C_MAPS[mapName] : -1;
            }
        }

        #region Memory Reads
        public string MapName => BoxTracker.ReadString(Constants.C_MAPNAME_ADDRESS);
        public string GameType => BoxTracker.ReadString(Constants.C_GAMETYPE_ADDRESS);
        public string StartLocation => BoxTracker.ReadString(Constants.C_STARTLOCATION_ADDRESS);

        public int TimeCount => BoxTracker.ReadInt(Constants.C_TIMEADDRESS);

        public int WhitePoints => BoxTracker.ReadInt(Constants.C_WHITEPOINTSADDRESS);
        public int WhiteKills => BoxTracker.ReadInt(Constants.C_WHITEKILLSADDRESS);
        public int WhiteDowns => BoxTracker.ReadInt(Constants.C_WHITEDOWNSADDRESS);
        public int WhiteRevives => BoxTracker.ReadInt(Constants.C_WHITEREVIVESADDRESS);

        public int BluePoints => 0;
        public int BlueKills => 0;
        public int BlueDowns => 0;
        public int BlueRevives => 0;

        public int YellowPoints => 0;
        public int YellowKills => 0;
        public int YellowDowns => 0;
        public int YellowRevives => 0;

        public int GreenPoints => 0;
        public int GreenKills => 0;
        public int GreenDowns => 0;
        public int GreenRevives => 0;

        public List<int> WhiteInventory => BoxTracker.ReadInts(
            Constants.C_WHITEWEAPONSLOT1, Constants.C_WHITEWEAPONSLOT2, Constants.C_WHITEWEAPONSLOT3,
            Constants.C_WHITEWEAPONSLOT4, Constants.C_WHITEWEAPONSLOT5, Constants.C_WHITEWEAPONSLOT6,
            Constants.C_WHITEWEAPONSLOT7, Constants.C_WHITEWEAPONSLOT8, Constants.C_WHITEWEAPONSLOT9,
            Constants.C_WHITEWEAPONSLOT10, Constants.C_WHITEWEAPONSLOT11, Constants.C_WHITEWEAPONSLOT12
        );
        public List<int> BlueInventory => new List<int>();
        public List<int> YellowInventory => new List<int>();
        public List<int> GreenInventory => new List<int>();

        public List<int> WhiteAmmos => BoxTracker.ReadInts(
            Constants.C_WHITEAMMOSSLOT1, Constants.C_WHITEAMMOSSLOT2, Constants.C_WHITEAMMOSSLOT3,
            Constants.C_WHITEAMMOSSLOT1_2, Constants.C_WHITEAMMOSSLOT2_2, Constants.C_WHITEAMMOSSLOT3_2
        );
        public List<int> BlueAmmos => new List<int>();
        public List<int> YellowAmmos => new List<int>();
        public List<int> GreenAmmos => new List<int>();
        #endregion

        public IReadOnlyList<string> SpecialWeaponNames { get; } = new[]
        {
            "Ray Gun", "Ray Gun MKII", "Blundergat", "Sliquifier", "Paralyzer"
        };

        public List<MapData> MapData { get; } = new List<MapData>
        {
            new MapData()
            {
                MapId = Constants.C_MAPID_TRANZIT,
                MapName = "Tranzit",
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 32, 1312, 5152, 33, 1313, 5153, 5158, 5159, 40, 41, 297, 3113, 5161, 44, 3884, 5932, 7468, 7469, 57, 58, 1338, 59, 571, 1339, 60, 572, 1340, 62, 66, 67, 78, 73, 85, 77 }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DEPOT,
                MapName = "Bus Depot"
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_FARM,
                MapName = "Farm"
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_TOWN,
                MapName = "Town",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 32, 1312, 5152, 33, 1313, 5153, 5158, 5159, 40, 41, 297, 3113, 5161, 44, 3884, 5932, 7468, 7469, 57, 58, 1338, 59, 571, 1339, 60, 572, 1340, 62, 66, 67, 78, 73, 85, 77 },
                WeaponTable =
                {
                    { 4, "Chicom CQB" },
                    { 7, "Chicom CQB" },
                    { 519, "Chicom CQB" },
                    { 3079, "Chicom CQB" },
                    { 5127, "Chicom CQB" },
                    { 5639, "Chicom CQB" },
                    { 11, "SMR" },
                    { 18, "SMR" },
                    { 786, "SMR" },
                    { 787, "SMR" },
                    { 4626, "SMR" },
                    { 4882, "SMR" },
                    { 5138, "SMR" },
                    { 12, "M8A1" },
                    { 20, "M8A1" },
                    { 2836, "M8A1" },
                    { 4116, "M8A1" },
                    { 4628, "M8A1" },
                    { 4884, "M8A1" },
                    { 5140, "M8A1" },
                    { 13, "Type 25" },
                    { 22, "Type 25" },
                    { 2838, "Type 25" },
                    { 4118, "Type 25" },
                    { 4630, "Type 25" },
                    { 4886, "Type 25" },
                    { 5142, "Type 25" },
                    { 14, "MTAR" },
                    { 24, "MTAR" },
                    { 2840, "MTAR" },
                    { 4120, "MTAR" },
                    { 4632, "MTAR" },
                    { 4888, "MTAR" },
                    { 5144, "MTAR" },
                    { 28, "S12" },
                    { 32, "S12" },
                    { 1312, "S12" },
                    { 5152, "S12" },
                    { 29, "M1216" },
                    { 33, "M1216" },
                    { 1313, "M1216" },
                    { 5153, "M1216" },
                    { 34, "Galil" },
                    { 5158, "Galil" },
                    { 35, "FAL" },
                    { 5159, "FAL" },
                    { 36, "RPD" },
                    { 40, "RPD" },
                    { 37, "HAMR" },
                    { 41, "HAMR" },
                    { 297, "HAMR" },
                    { 3113, "HAMR" },
                    { 5161, "HAMR" },
                    { 42, "DSR-50" },
                    { 44, "DSR-50" },
                    { 3884, "DSR-50" },
                    { 5932, "DSR-50" },
                    { 7468, "DSR-50" },
                    { 43, "Barret M82A1" },
                    { 7469, "Barret M82A1" },
                    { 48, "Python" },
                    { 57, "Python" },
                    { 49, "Executioner" },
                    { 58, "Executioner" },
                    { 1338, "Executioner" },
                    { 50, "KAP-40" },
                    { 59, "KAP-40" },
                    { 571, "KAP-40" },
                    { 1339, "KAP-40" },
                    { 51, "Five Seven" },
                    { 60, "Five Seven" },
                    { 572, "Five Seven" },
                    { 1340, "Five Seven" },
                    { 53, "Five Seven x2" },
                    { 62, "Five Seven x2" },
                    { 64, "RPG" },
                    { 66, "RPG" },
                    { 65, "War machine" },
                    { 67, "War machine" },
                    { 68, "Ray Gun" },
                    { 78, "Ray Gun" },
                    { 72, "Ballistic knife" },
                    { 73, "Ballistic knife" },
                    { 84, "Ballistic knife" },
                    { 85, "Ballistic knife" },
                    { 76, "Ray Gun MKII" },
                    { 77, "Ray Gun MKII" },
                    { 81, "Monkey Bomb" },
                    { 82, "EMP" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_MOTD,
                MapName = "Mob of The Dead",
                UpgradedWeaponIds = { 31, 3871, 5919, 7455, 45, 5148, 5147, 62, 61, 18, 16, 272, 3088, 4880, 5136, 5, 4613, 4869, 5125, 7456, 42, 1322, 24, 1304, 5144, 13, 2829, 4109, 4621, 4877, 5133, 48, 53, 56, 57, 55 }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_NUKETOWN,
                MapName = "Nuketown",
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 28, 4124, 4636, 4892, 5148, 29, 285, 3101, 4893, 5149, 36, 1316, 51526, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 49, 7473, 61, 62, 1342, 63, 575, 1343, 64, 576, 1344, 66, 70, 71, 80, 75, 77, 86, 79 }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_BURIED,
                MapName = "Buried",
                UpgradedWeaponIds = { 60, 72, 39, 3879, 5927, 7463, 55, 567, 1335, 57, 5154, 5155, 75, 74, 68, 70, 81, 15, 783, 784, 4623, 4879, 5135, 36, 292, 3108, 5156, 54, 566, 1334, 64, 30, 1310, 5150, 7464, 53, 1333, 29, 1309, 5149, 17, 2833, 4113, 4625, 4881, 5137, 63, 20, 276, 3092, 4884, 5140 }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DIERISE,
                MapName = "Die Rise",
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 20, 788, 789, 4628, 4884, 5140, 22, 2838, 4118, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 26, 2842, 4122, 4634, 4890, 5146, 36, 1316, 5156, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 7473, 63, 64, 1344, 65, 577, 1345, 66, 578, 1346, 68, 72, 73, 84, 77, 81, 90, 83 }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_ORIGINS,
                MapName = "Origins",
                UpgradedWeaponIds = { 62, 574, 1342, 3883, 5931, 7467, 57, 5157, 5158, 68, 67, 10, 5152, 16, 528, 4880, 5136, 53, 5, 517, 3077, 5125, 5637, 8, 4616, 4872, 5128, 39, 295, 3111, 5159, 54, 566, 1334, 64, 29, 1309, 5149, 5153, 15, 41, 25, 281, 537, 4889, 5145, 20, 2836, 4116, 4628, 4884, 5140 }
            }
        };
    }
}