using System.Collections.Generic;

namespace BoxAverageTracker
{
    public class T6 : IGame
    {
        static class Constants
        {
            #region Maps
            public const int C_MAPID_MAIN_MENU = 67;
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

            public const int C_INGAME_ADDRESS = 0xD5CD40;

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
            public const int C_BLUEPOINTSADDRESS = 0x234D560;
            public const int C_BLUEKILLSADDRESS = 0x111E194;
            public const int C_BLUEDOWNSADDRESS = 0x234D588;
            public const int C_BLUEREVIVESADDRESS = 0x234D58C;

            public const int C_BLUEWEAPONSLOT1 = 0x23481FC;
            public const int C_BLUEWEAPONSLOT2 = 0x2348234;
            public const int C_BLUEWEAPONSLOT3 = 0x234826C;
            public const int C_BLUEWEAPONSLOT4 = 0x2348250;

            public const int C_BLUEAMMOSSLOT1 = 0x23483D0;
            public const int C_BLUEAMMOSSLOT1_2 = 0x2348394;
            public const int C_BLUEAMMOSSLOT2 = 0x23483CC;
            public const int C_BLUEAMMOSSLOT2_2 = 0x2348390;
            public const int C_BLUEAMMOSSLOT3 = 0x234ADCC;
            public const int C_BLUEAMMOSSLOT3_2 = 0x234AD90;
            #endregion

            #region Yellow Addresses
            public const int C_YELLOWPOINTSADDRESS = 0x2352D58;
            public const int C_YELLOWKILLSADDRESS = 0x2352D70;
            public const int C_YELLOWDOWNSADDRESS = 0x2352D80;
            public const int C_YELLOWREVIVESADDRESS = 0x2352DF4;

            public const int C_YELLOWWEAPONSLOT1 = 0x23503FC;
            public const int C_YELLOWWEAPONSLOT2 = 0x2350434;
            public const int C_YELLOWWEAPONSLOT3 = 0x2350450;
            public const int C_YELLOWWEAPONSLOT4 = 0x234DA48;

            public const int C_YELLOWAMMOSSLOT1 = 0x23505C4;
            public const int C_YELLOWAMMOSSLOT1_2 = 0x234DB80;
            public const int C_YELLOWAMMOSSLOT2 = 0x234DBC8;
            public const int C_YELLOWAMMOSSLOT2_2 = 0x234DB8C;
            public const int C_YELLOWAMMOSSLOT3 = 0x234DBC4;
            public const int C_YELLOWAMMOSSLOT3_2 = 0x234DB88;
            #endregion

            #region Green Addresses
            public const int C_GREENPOINTSADDRESS = 0x2358550;
            public const int C_GREENKILLSADDRESS = 0x2358568;
            public const int C_GREENDOWNSADDRESS = 0x235856C;
            public const int C_GREENREVIVESADDRESS = 0x2358570;

            public const int C_GREENWEAPONSLOT1 = 0x23531EC;
            public const int C_GREENWEAPONSLOT2 = 0x2353224;
            public const int C_GREENWEAPONSLOT3 = 0x2355C48;
            public const int C_GREENWEAPONSLOT4 = 0x2353240;

            public const int C_GREENAMMOSSLOT1 = 0x23533B4;
            public const int C_GREENAMMOSSLOT1_2 = 0x2353378;
            public const int C_GREENAMMOSSLOT2 = 0x23533C0;
            public const int C_GREENAMMOSSLOT2_2 = 0x2353384;
            public const int C_GREENAMMOSSLOT3 = 0x23533BC;
            public const int C_GREENAMMOSSLOT3_2 = 0x2353380;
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
                if (BoxTracker.ReadInt(Constants.C_INGAME_ADDRESS) == 0)
                {
                    return Constants.C_MAPID_MAIN_MENU;
                }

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

        public int BluePoints => BoxTracker.ReadInt(Constants.C_BLUEPOINTSADDRESS);
        public int BlueKills => BoxTracker.ReadInt(Constants.C_BLUEKILLSADDRESS);
        public int BlueDowns => BoxTracker.ReadInt(Constants.C_BLUEDOWNSADDRESS);
        public int BlueRevives => BoxTracker.ReadInt(Constants.C_BLUEREVIVESADDRESS);

        public int YellowPoints => BoxTracker.ReadInt(Constants.C_YELLOWPOINTSADDRESS);
        public int YellowKills => BoxTracker.ReadInt(Constants.C_YELLOWKILLSADDRESS);
        public int YellowDowns => BoxTracker.ReadInt(Constants.C_YELLOWDOWNSADDRESS);
        public int YellowRevives => BoxTracker.ReadInt(Constants.C_YELLOWREVIVESADDRESS);

        public int GreenPoints => BoxTracker.ReadInt(Constants.C_GREENPOINTSADDRESS);
        public int GreenKills => BoxTracker.ReadInt(Constants.C_GREENKILLSADDRESS);
        public int GreenDowns => BoxTracker.ReadInt(Constants.C_GREENDOWNSADDRESS);
        public int GreenRevives => BoxTracker.ReadInt(Constants.C_GREENREVIVESADDRESS);

        public List<int> WhiteInventory => BoxTracker.ReadInts(
            Constants.C_WHITEWEAPONSLOT1, Constants.C_WHITEWEAPONSLOT2, Constants.C_WHITEWEAPONSLOT3,
            Constants.C_WHITEWEAPONSLOT4, Constants.C_WHITEWEAPONSLOT5, Constants.C_WHITEWEAPONSLOT6,
            Constants.C_WHITEWEAPONSLOT7, Constants.C_WHITEWEAPONSLOT8, Constants.C_WHITEWEAPONSLOT9,
            Constants.C_WHITEWEAPONSLOT10, Constants.C_WHITEWEAPONSLOT11, Constants.C_WHITEWEAPONSLOT12
        );
        public List<int> BlueInventory => BoxTracker.ReadInts(
            Constants.C_BLUEWEAPONSLOT1, Constants.C_BLUEWEAPONSLOT2, Constants.C_BLUEWEAPONSLOT3,
            Constants.C_BLUEWEAPONSLOT4
        );
        public List<int> YellowInventory => BoxTracker.ReadInts(
            Constants.C_YELLOWWEAPONSLOT1, Constants.C_YELLOWWEAPONSLOT2, Constants.C_YELLOWWEAPONSLOT3,
            Constants.C_YELLOWWEAPONSLOT4
        );
        public List<int> GreenInventory => BoxTracker.ReadInts(
            Constants.C_GREENWEAPONSLOT1, Constants.C_GREENWEAPONSLOT2, Constants.C_GREENWEAPONSLOT3,
            Constants.C_GREENWEAPONSLOT4
        );

        public List<int> WhiteAmmos => BoxTracker.ReadInts(
            Constants.C_WHITEAMMOSSLOT1, Constants.C_WHITEAMMOSSLOT2, Constants.C_WHITEAMMOSSLOT3,
            Constants.C_WHITEAMMOSSLOT1_2, Constants.C_WHITEAMMOSSLOT2_2, Constants.C_WHITEAMMOSSLOT3_2
        );
        public List<int> BlueAmmos => BoxTracker.ReadInts(
            Constants.C_BLUEAMMOSSLOT1, Constants.C_BLUEAMMOSSLOT2, Constants.C_BLUEAMMOSSLOT3,
            Constants.C_BLUEAMMOSSLOT1_2, Constants.C_BLUEAMMOSSLOT2_2, Constants.C_BLUEAMMOSSLOT3_2
        );
        public List<int> YellowAmmos => BoxTracker.ReadInts(
            Constants.C_YELLOWAMMOSSLOT1, Constants.C_YELLOWAMMOSSLOT2, Constants.C_YELLOWAMMOSSLOT3,
            Constants.C_YELLOWAMMOSSLOT1_2, Constants.C_YELLOWAMMOSSLOT2_2, Constants.C_YELLOWAMMOSSLOT3_2
        );
        public List<int> GreenAmmos => BoxTracker.ReadInts(
            Constants.C_GREENAMMOSSLOT1, Constants.C_GREENAMMOSSLOT2, Constants.C_GREENAMMOSSLOT3,
            Constants.C_GREENAMMOSSLOT1_2, Constants.C_GREENAMMOSSLOT2_2, Constants.C_GREENAMMOSSLOT3_2
        );
        #endregion

        public IReadOnlyList<string> SpecialWeaponNames { get; } = new[]
        {
            "Ray Gun", "Ray Gun MKII", "Blundergat", "Sliquifier", "Paralyzer"
        };

        public IReadOnlyList<string> MapsWithoutTeddyBears { get; } = new[]
        {
            "Farm", "Bus Depot", "Main Menu"
        };

        public List<HashSet<string>> ExclusiveGroups { get; set; } = new List<HashSet<string>>()
        {
            new HashSet<string> { "Ray Gun", "Ray Gun MKII" },
            new HashSet<string> { "Sliquifier" },
            new HashSet<string> { "Paralyzer" },
            new HashSet<string> { "Blundergat" }
        };

        public HashSet<string> MapsAllowingMultipleMKII { get; set; } = new HashSet<string>()
        {
            "Buried"
        };

        public List<MapData> MapData { get; } = new List<MapData>
        {
            new MapData()
            {
                MapId = Constants.C_MAPID_MAIN_MENU,
                MapName = "Main Menu",
                Allowed = false
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_TRANZIT,
                MapName = "Tranzit",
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
                    { 65, "War Machine" },
                    { 67, "War Machine" },
                    { 68, "Ray Gun" },
                    { 78, "Ray Gun" },
                    { 72, "Ballistic knife" },
                    { 73, "Ballistic knife" },
                    { 84, "Ballistic knife" },
                    { 85, "Ballistic knife" },
                    { 76, "Ray Gun MKII" },
                    { 77, "Ray Gun MKII" },
                    { 81, "Monkey Bombs" },
                    { 82, "EMP" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DEPOT,
                MapName = "Bus Depot",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                WeaponTable =
                {
                    { 4, "Chicom CQB" },
                    { 11, "SMR" },
                    { 12, "M8A1" },
                    { 13, "Type 25" },
                    { 14, "MTAR" },
                    { 28, "S12" },
                    { 29, "M1216" },
                    { 34, "Galil" },
                    { 35, "FAL" },
                    { 36, "RPD" },
                    { 37, "HAMR" },
                    { 42, "DSR-50" },
                    { 43, "Barret M82A1" },
                    { 48, "Python" },
                    { 49, "Executioner" },
                    { 50, "KAP-40" },
                    { 51, "Five Seven" },
                    { 53, "Five Seven x2" },
                    { 64, "RPG" },
                    { 65, "War Machine" },
                    { 68, "Ray Gun" },
                    { 72, "Ballistic knife" },
                    { 76, "Ray Gun MKII" },
                    { 81, "Monkey Bombs" },
                    { 82, "EMP" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_FARM,
                MapName = "Farm",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                WeaponTable =
                {
                    { 4, "Chicom CQB" },
                    { 11, "SMR" },
                    { 12, "M8A1" },
                    { 13, "Type 25" },
                    { 14, "MTAR" },
                    { 28, "S12" },
                    { 29, "M1216" },
                    { 34, "Galil" },
                    { 35, "FAL" },
                    { 36, "RPD" },
                    { 37, "HAMR" },
                    { 42, "DSR-50" },
                    { 43, "Barret M82A1" },
                    { 48, "Python" },
                    { 49, "Executioner" },
                    { 50, "KAP-40" },
                    { 51, "Five Seven" },
                    { 53, "Five Seven x2" },
                    { 64, "RPG" },
                    { 65, "War Machine" },
                    { 68, "Ray Gun" },
                    { 72, "Ballistic knife" },
                    { 76, "Ray Gun MKII" },
                    { 81, "Monkey Bombs" },
                    { 82, "EMP" }
                }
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
                    { 65, "War Machine" },
                    { 67, "War Machine" },
                    { 68, "Ray Gun" },
                    { 78, "Ray Gun" },
                    { 72, "Ballistic knife" },
                    { 73, "Ballistic knife" },
                    { 84, "Ballistic knife" },
                    { 85, "Ballistic knife" },
                    { 76, "Ray Gun MKII" },
                    { 77, "Ray Gun MKII" },
                    { 81, "Monkey Bombs" },
                    { 82, "EMP" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_MOTD,
                MapName = "Mob of The Dead",
                AutoDisplayWeapons = { "Blundergat", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Blundergat", "Ray Gun MKII" },
                UpgradedWeaponIds = { 31, 3871, 5919, 7455, 45, 5148, 5147, 62, 61, 18, 16, 272, 3088, 4880, 5136, 5, 4613, 4869, 5125, 7456, 42, 1322, 24, 1304, 5144, 13, 2829, 4109, 4621, 4877, 5133, 48, 53, 56, 57, 55 },
                WeaponTable =
                {
                    { 29, "DSR-50" },
                    { 31, "DSR-50" },
                    { 3871, "DSR-50" },
                    { 5919, "DSR-50" },
                    { 7455, "DSR-50" },
                    { 38, "Five Seven x2" },
                    { 45, "Five Seven x2" },
                    { 26, "FAL" },
                    { 5148, "FAL" },
                    { 25, "Galil" },
                    { 5147, "Galil" },
                    { 49, "Ray Gun" },
                    { 62, "Ray Gun" },
                    { 60, "Ray Gun MKII" },
                    { 61, "Ray Gun MKII" },
                    { 17, "AK-47" },
                    { 18, "AK-47" },
                    { 15, "LSAT" },
                    { 16, "LSAT" },
                    { 272, "LSAT" },
                    { 3088, "LSAT" },
                    { 4880, "LSAT" },
                    { 5136, "LSAT" },
                    { 4, "PDW-57" },
                    { 5, "PDW-57" },
                    { 4613, "PDW-57" },
                    { 4869, "PDW-57" },
                    { 5125, "PDW-57" },
                    { 30, "Barret M82A1" },
                    { 7456, "Barret M82A1" },
                    { 35, "Executioner" },
                    { 42, "Executioner" },
                    { 1322, "Executioner" },
                    { 21, "S12" },
                    { 24, "S12" },
                    { 1304, "S12" },
                    { 5144, "S12" },
                    { 11, "MTAR" },
                    { 13, "MTAR" },
                    { 2829, "MTAR" },
                    { 4109, "MTAR" },
                    { 4621, "MTAR" },
                    { 4877, "MTAR" },
                    { 5133, "MTAR" },
                    { 47, "RPG" },
                    { 48, "RPG" },
                    { 52, "Blundergat" },
                    { 53, "Blundergat" },
                    { 56, "Blundergat" },
                    { 57, "Blundergat" },
                    { 51, "Death Machine" },
                    { 55, "Death Machine" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_NUKETOWN,
                MapName = "Nuketown",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 28, 4124, 4636, 4892, 5148, 29, 285, 3101, 4893, 5149, 36, 1316, 51526, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 49, 7473, 61, 62, 1342, 63, 575, 1343, 64, 576, 1344, 66, 70, 71, 80, 75, 77, 86, 79 },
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
                    { 26, "M27" },
                    { 28, "M27" },
                    { 4124, "M27" },
                    { 4636, "M27" },
                    { 4892, "M27" },
                    { 5148, "M27" },
                    { 27, "LSAT" },
                    { 29, "LSAT" },
                    { 285, "LSAT" },
                    { 3101, "LSAT" },
                    { 4893, "LSAT" },
                    { 5149, "LSAT" },
                    { 32, "S12" },
                    { 36, "S12" },
                    { 1316, "S12" },
                    { 5156, "S12" },
                    { 33, "M1216" },
                    { 37, "M1216" },
                    { 1317, "M1216" },
                    { 5157, "M1216" },
                    { 38, "Galil" },
                    { 5162, "Galil" },
                    { 39, "FAL" },
                    { 5163, "FAL" },
                    { 40, "RPD" },
                    { 44, "RPD" },
                    { 41, "HAMR" },
                    { 45, "HAMR" },
                    { 301, "HAMR" },
                    { 3117, "HAMR" },
                    { 5165, "HAMR" },
                    { 46, "DSR-50" },
                    { 48, "DSR-50" },
                    { 3888, "DSR-50" },
                    { 5936, "DSR-50" },
                    { 7472, "DSR-50" },
                    { 47, "Barret M82A1" },
                    { 49, "Barret M82A1" },
                    { 7473, "Barret M82A1" },
                    { 52, "Python" },
                    { 61, "Python" },
                    { 53, "Executioner" },
                    { 62, "Executioner" },
                    { 1342, "Executioner" },
                    { 54, "KAP-40" },
                    { 63, "KAP-40" },
                    { 575, "KAP-40" },
                    { 1343, "KAP-40" },
                    { 55, "Five Seven" },
                    { 64, "Five Seven" },
                    { 576, "Five Seven" },
                    { 1344, "Five Seven" },
                    { 57, "Five Seven x2" },
                    { 66, "Five Seven x2" },
                    { 68, "RPG" },
                    { 70, "RPG" },
                    { 69, "War Machine" },
                    { 71, "War Machine" },
                    { 72, "Ray Gun" },
                    { 80, "Ray Gun" },
                    { 74, "Ballistic knife" },
                    { 76, "Ballistic knife" },
                    { 85, "Ballistic knife" },
                    { 75, "Ballistic knife" },
                    { 77, "Ballistic knife" },
                    { 86, "Ballistic knife" },
                    { 78, "Ray Gun MKII" },
                    { 79, "Ray Gun MKII" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_BURIED,
                MapName = "Buried",
                AutoDisplayWeapons = { "Monkey Bombs", "Time Bomb" },
                WeaponsBeingTraded = { "Monkey Bombs", "Time Bomb" },
                UpgradedWeaponIds = { 60, 72, 39, 3879, 5927, 7463, 55, 567, 1335, 57, 5154, 5155, 75, 74, 68, 70, 81, 15, 783, 784, 4623, 4879, 5135, 36, 292, 3108, 5156, 54, 566, 1334, 64, 30, 1310, 5150, 7464, 53, 1333, 29, 1309, 5149, 17, 2833, 4113, 4625, 4881, 5137, 63, 20, 276, 3092, 4884, 5140 },
                WeaponTable =
                {
                    { 47, "Five Seven" },
                    { 55, "Five Seven" },
                    { 567, "Five Seven" },
                    { 1335, "Five Seven" },
                    { 49, "Five Seven x2" },
                    { 57, "Five Seven x2" },
                    { 59, "Remington NMA" },
                    { 60, "Remington NMA" },
                    { 71, "Paralyzer" },
                    { 72, "Paralyzer" },
                    { 37, "DSR-50" },
                    { 39, "DSR-50" },
                    { 3879, "DSR-50" },
                    { 5927, "DSR-50" },
                    { 7463, "DSR-50" },
                    { 31, "Galil" },
                    { 5154, "Galil" },
                    { 32, "FAL" },
                    { 5155, "FAL" },
                    { 65, "Ray Gun" },
                    { 75, "Ray Gun" },
                    { 73, "Ray Gun MKII" },
                    { 74, "Ray Gun MKII" },
                    { 67, "Ballistic knife" },
                    { 69, "Ballistic knife" },
                    { 80, "Ballistic knife" },
                    { 68, "Ballistic knife" },
                    { 70, "Ballistic knife" },
                    { 81, "Ballistic knife" },
                    { 10, "SMR" },
                    { 15, "SMR" },
                    { 783, "SMR" },
                    { 784, "SMR" },
                    { 4623, "SMR" },
                    { 4879, "SMR" },
                    { 5135, "SMR" },
                    { 33, "HAMR" },
                    { 36, "HAMR" },
                    { 292, "HAMR" },
                    { 3108, "HAMR" },
                    { 5156, "HAMR" },
                    { 46, "KAP-40" },
                    { 54, "KAP-40" },
                    { 566, "KAP-40" },
                    { 1334, "KAP-40" },
                    { 62, "War Machine" },
                    { 64, "War Machine" },
                    { 26, "M1216" },
                    { 30, "M1216" },
                    { 1310, "M1216" },
                    { 5150, "M1216" },
                    { 38, "Barret M82A1" },
                    { 7464, "Barret M82A1" },
                    { 45, "Executioner" },
                    { 53, "Executioner" },
                    { 1333, "Executioner" },
                    { 25, "S12" },
                    { 29, "S12" },
                    { 1309, "S12" },
                    { 5149, "S12" },
                    { 11, "MTAR" },
                    { 17, "MTAR" },
                    { 2833, "MTAR" },
                    { 4113, "MTAR" },
                    { 4625, "MTAR" },
                    { 4881, "MTAR" },
                    { 5137, "MTAR" },
                    { 61, "RPG" },
                    { 63, "RPG" },
                    { 77, "Monkey Bombs" },
                    { 78, "Time Bomb" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DIERISE,
                MapName = "Die Rise",
                AutoDisplayWeapons = { "Sliquifier" },
                WeaponsBeingTraded = { "Sliquifier" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 20, 788, 789, 4628, 4884, 5140, 22, 2838, 4118, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 26, 2842, 4122, 4634, 4890, 5146, 36, 1316, 5156, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 7473, 63, 64, 1344, 65, 577, 1345, 66, 578, 1346, 68, 72, 73, 84, 77, 81, 90, 83 },
                WeaponTable =
                {
                    { 4, "Chicom CQB" },
                    { 7, "Chicom CQB" },
                    { 519, "Chicom CQB" },
                    { 3079, "Chicom CQB" },
                    { 5127, "Chicom CQB" },
                    { 5639, "Chicom CQB" },
                    { 13, "SMR" },
                    { 20, "SMR" },
                    { 788, "SMR" },
                    { 789, "SMR" },
                    { 4628, "SMR" },
                    { 4884, "SMR" },
                    { 5140, "SMR" },
                    { 14, "M8A1" },
                    { 22, "M8A1" },
                    { 2838, "M8A1" },
                    { 4118, "M8A1" },
                    { 4630, "M8A1" },
                    { 4886, "M8A1" },
                    { 5142, "M8A1" },
                    { 15, "Type 25" },
                    { 24, "Type 25" },
                    { 2840, "Type 25" },
                    { 4120, "Type 25" },
                    { 4632, "Type 25" },
                    { 4888, "Type 25" },
                    { 5144, "Type 25" },
                    { 16, "MTAR" },
                    { 26, "MTAR" },
                    { 2842, "MTAR" },
                    { 4122, "MTAR" },
                    { 4634, "MTAR" },
                    { 4890, "MTAR" },
                    { 5146, "MTAR" },
                    { 32, "S12" },
                    { 36, "S12" },
                    { 1316, "S12" },
                    { 5156, "S12" },
                    { 33, "M1216" },
                    { 37, "M1216" },
                    { 1317, "M1216" },
                    { 5157, "M1216" },
                    { 38, "Galil" },
                    { 5162, "Galil" },
                    { 39, "FAL" },
                    { 5163, "FAL" },
                    { 40, "RPD" },
                    { 44, "RPD" },
                    { 41, "HAMR" },
                    { 45, "HAMR" },
                    { 301, "HAMR" },
                    { 3117, "HAMR" },
                    { 5165, "HAMR" },
                    { 46, "DSR-50" },
                    { 48, "DSR-50" },
                    { 3888, "DSR-50" },
                    { 5936, "DSR-50" },
                    { 7472, "DSR-50" },
                    { 47, "Barret M82A1" },
                    { 7473, "Barret M82A1" },
                    { 54, "Python" },
                    { 63, "Python" },
                    { 55, "Executioner" },
                    { 64, "Executioner" },
                    { 1344, "Executioner" },
                    { 56, "KAP-40" },
                    { 65, "KAP-40" },
                    { 577, "KAP-40" },
                    { 1345, "KAP-40" },
                    { 57, "Five Seven" },
                    { 66, "Five Seven" },
                    { 578, "Five Seven" },
                    { 1346, "Five Seven" },
                    { 59, "Five Seven x2" },
                    { 68, "Five Seven x2" },
                    { 70, "RPG" },
                    { 72, "RPG" },
                    { 71, "War Machine" },
                    { 73, "War Machine" },
                    { 74, "Ray Gun" },
                    { 84, "Ray Gun" },
                    { 76, "Ballistic knife" },
                    { 80, "Ballistic knife" },
                    { 88, "Ballistic knife" },
                    { 77, "Ballistic knife" },
                    { 81, "Ballistic knife" },
                    { 90, "Ballistic knife" },
                    { 82, "Ray Gun MKII" },
                    { 83, "Ray Gun MKII" },
                    { 78, "Sliquifier" }
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_ORIGINS,
                MapName = "Origins",
                AutoDisplayWeapons = { "War Machine", "Monkey Bombs" },
                WeaponsBeingTraded = { "War Machine", "Monkey Bombs" },
                UpgradedWeaponIds = { 62, 574, 1342, 3883, 5931, 7467, 57, 5157, 5158, 68, 67, 10, 5152, 16, 528, 4880, 5136, 53, 5, 517, 3077, 5125, 5637, 8, 4616, 4872, 5128, 39, 295, 3111, 5159, 54, 566, 1334, 64, 29, 1309, 5149, 5153, 15, 41, 25, 281, 537, 4889, 5145, 20, 2836, 4116, 4628, 4884, 5140 },
                WeaponTable =
                {
                    { 88, "Monkey Bombs" },
                    { 60, "B23R" },
                    { 62, "B23R" },
                    { 574, "B23R" },
                    { 1342, "B23R" },
                    { 42, "DSR-50" },
                    { 3883, "DSR-50" },
                    { 5931, "DSR-50" },
                    { 7467, "DSR-50" },
                    { 51, "Five Seven x2" },
                    { 57, "Five Seven x2" },
                    { 34, "Galil" },
                    { 5157, "Galil" },
                    { 35, "FAL" },
                    { 5158, "FAL" },
                    { 65, "Ray Gun" },
                    { 68, "Ray Gun" },
                    { 66, "Ray Gun MKII" },
                    { 67, "Ray Gun MKII" },
                    { 9, "M1927" },
                    { 10, "M1927" },
                    { 30, "AK74u" },
                    { 5152, "AK74u" },
                    { 13, "Skorpion EVO" },
                    { 16, "Skorpion EVO" },
                    { 528, "Skorpion EVO" },
                    { 4880, "Skorpion EVO" },
                    { 5136, "Skorpion EVO" },
                    { 47, "Python" },
                    { 53, "Python" },
                    { 3, "Chicom CQB" },
                    { 5, "Chicom CQB" },
                    { 517, "Chicom CQB" },
                    { 3077, "Chicom CQB" },
                    { 5125, "Chicom CQB" },
                    { 5637, "Chicom CQB" },
                    { 7, "PDW-57" },
                    { 8, "PDW-57" },
                    { 4616, "PDW-57" },
                    { 4872, "PDW-57" },
                    { 5128, "PDW-57" },
                    { 36, "HAMR" },
                    { 39, "HAMR" },
                    { 295, "HAMR" },
                    { 3111, "HAMR" },
                    { 5159, "HAMR" },
                    { 48, "KAP-40" },
                    { 54, "KAP-40" },
                    { 566, "KAP-40" },
                    { 1334, "KAP-40" },
                    { 63, "War Machine" },
                    { 64, "War Machine" },
                    { 27, "M1216" },
                    { 29, "M1216" },
                    { 1309, "M1216" },
                    { 5149, "M1216" },
                    { 31, "KSG" },
                    { 5153, "KSG" },
                    { 12, "MP40" },
                    { 15, "MP40" },
                    { 40, "MG-08" },
                    { 41, "MG-08" },
                    { 23, "SCAR-H" },
                    { 25, "SCAR-H" },
                    { 281, "SCAR-H" },
                    { 537, "SCAR-H" },
                    { 4889, "SCAR-H" },
                    { 5145, "SCAR-H" },
                    { 18, "Type 25" },
                    { 20, "Type 25" },
                    { 2836, "Type 25" },
                    { 4116, "Type 25" },
                    { 4628, "Type 25" },
                    { 4884, "Type 25" },
                    { 5140, "Type 25" }
                }
            }
        };
    }
}