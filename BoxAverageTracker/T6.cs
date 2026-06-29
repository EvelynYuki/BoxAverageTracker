using System;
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

        public bool UsingLogIntegration => true;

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

        public static int GetMapId(string mapName, string startLocation, string gameType)
        {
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

            bool valid = Constants.C_MAPS.ContainsKey(mapName);
            return valid ? Constants.C_MAPS[mapName] : Constants.C_MAPID_MAIN_MENU;
        }

        public int MapId
        {
            get
            {
                return GetMapId(MapName, StartLocation, GameType);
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
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "emp_grenade_zm", "WEAPON_EMP_GRENADE" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DEPOT,
                MapName = "Bus Depot",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "tazer_knuckles_zm", "Galvaknuckles" },
                    { "jetgun_zm", "Thrustodyne Aeronautics Model 23" },
                    { "riotshield_zm", "Zombie Shield" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "emp_grenade_zm", "WEAPON_EMP_GRENADE" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "claymore_zm", "Claymore" },
                    { "sticky_grenade_zm", "Semtex" },
                    { "frag_grenade_zm", "Grenade" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_FARM,
                MapName = "Farm",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "tazer_knuckles_zm", "Galvaknuckles" },
                    { "jetgun_zm", "Thrustodyne Aeronautics Model 23" },
                    { "riotshield_zm", "Zombie Shield" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "emp_grenade_zm", "WEAPON_EMP_GRENADE" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "claymore_zm", "Claymore" },
                    { "sticky_grenade_zm", "Semtex" },
                    { "frag_grenade_zm", "Grenade" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_TOWN,
                MapName = "Town",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 32, 1312, 5152, 33, 1313, 5153, 5158, 5159, 40, 41, 297, 3113, 5161, 44, 3884, 5932, 7468, 7469, 57, 58, 1338, 59, 571, 1339, 60, 572, 1340, 62, 66, 67, 78, 73, 85, 77 },
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "emp_grenade_zm", "WEAPON_EMP_GRENADE" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "saritch_zm", "SMR" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_MOTD,
                MapName = "Mob of The Dead",
                AutoDisplayWeapons = { "Blundergat", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Blundergat", "Ray Gun MKII" },
                UpgradedWeaponIds = { 31, 3871, 5919, 7455, 45, 5148, 5147, 62, 61, 18, 16, 272, 3088, 4880, 5136, 5, 4613, 4869, 5125, 7456, 42, 1322, 24, 1304, 5144, 13, 2829, 4109, 4621, 4877, 5133, 48, 53, 56, 57, 55 },
                NewWeaponTable =
                {
                    { "upgraded_tomahawk_zm", "Hell's Redeemer" },
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "bouncing_tomahawk_zm", "Hell's Retriever" },
                    { "usrpg_zm", "RPG" },
                    { "willy_pete_zm", "Smoke Grenade" },
                    { "claymore_zm", "Claymore" },
                    { "frag_grenade_zm", "Grenade" },
                    { "lsat_zm", "LSAT" },
                    { "minigun_alcatraz_zm", "Death Machine" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "m14_zm", "M14" },
                    { "ak47_zm", "AK47" },
                    { "blundersplat_zm", "Acid Gat" },
                    { "blundergat_zm", "Blundergat" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "pdw57_zm", "PDW-57" },
                    { "mp5k_zm", "MP5" },
                    { "thompson_zm", "M1927" },
                    { "uzi_zm", "Uzi" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "judge_zm", "Executioner" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_NUKETOWN,
                MapName = "Nuketown",
                AutoDisplayWeapons = { "Ray Gun", "Ray Gun MKII" },
                WeaponsBeingTraded = { "Ray Gun", "Ray Gun MKII" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 18, 786, 787, 4626, 4882, 5138, 20, 2836, 4116, 4884, 5140, 22, 2838, 4118, 4630, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 28, 4124, 4636, 4892, 5148, 29, 285, 3101, 4893, 5149, 36, 1316, 51526, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 49, 7473, 61, 62, 1342, 63, 575, 1343, 64, 576, 1344, 66, 70, 71, 80, 75, 77, 86, 79 },
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "lsat_zm", "LSAT" },
                    { "hk416_zm", "M27" },
                    { "tazer_knuckles_zm", "Galvaknuckles" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "claymore_zm", "Claymore" },
                    { "sticky_grenade_zm", "Semtex" },
                    { "frag_grenade_zm", "Grenade" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_BURIED,
                MapName = "Buried",
                AutoDisplayWeapons = { "Monkey Bombs", "Time Bomb" },
                WeaponsBeingTraded = { "Monkey Bombs", "Time Bomb" },
                UpgradedWeaponIds = { 60, 72, 39, 3879, 5927, 7463, 55, 567, 1335, 57, 5154, 5155, 75, 74, 68, 70, 81, 15, 783, 784, 4623, 4879, 5135, 36, 292, 3108, 5156, 54, 566, 1334, 64, 30, 1310, 5150, 7464, 53, 1333, 29, 1309, 5149, 17, 2833, 4113, 4625, 4881, 5137, 63, 20, 276, 3092, 4884, 5140 },
                NewWeaponTable =
                {
                    { "time_bomb_zm", "Time Bomb" },
                    { "slowgun_zm", "Paralyzer" },
                    { "tazer_knuckles_zm", "Galvaknuckles" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "an94_zm", "AN-94" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "claymore_zm", "Claymore" },
                    { "frag_grenade_zm", "Grenade" },
                    { "hamr_zm", "HAMR" },
                    { "lsat_zm", "LSAT" },
                    { "svu_zm", "SVU-AS" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "pdw57_zm", "PDW-57" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "rnma_zm", "Remington New Model Army" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_DIERISE,
                MapName = "Die Rise",
                AutoDisplayWeapons = { "Sliquifier" },
                WeaponsBeingTraded = { "Sliquifier" },
                UpgradedWeaponIds = { 7, 519, 3079, 5127, 5639, 20, 788, 789, 4628, 4884, 5140, 22, 2838, 4118, 4886, 5142, 24, 2840, 4120, 4632, 4888, 5144, 26, 2842, 4122, 4634, 4890, 5146, 36, 1316, 5156, 37, 1317, 5157, 5162, 5163, 44, 45, 301, 3117, 5165, 48, 3888, 5936, 7472, 7473, 63, 64, 1344, 65, 577, 1345, 66, 578, 1346, 68, 72, 73, 84, 77, 81, 90, 83 },
                NewWeaponTable =
                {
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "slipgun_zm", "Sliquifier" },
                    { "tazer_knuckles_zm", "Galvaknuckles" },
                    { "knife_ballistic_no_melee_zm", "Ballistic Knife" },
                    { "knife_ballistic_bowie_zm", "Ballistic Knife" },
                    { "knife_ballistic_zm", "Ballistic Knife" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "an94_zm", "AN-94" },
                    { "m32_zm", "War Machine" },
                    { "usrpg_zm", "RPG" },
                    { "claymore_zm", "Claymore" },
                    { "sticky_grenade_zm", "Semtex" },
                    { "frag_grenade_zm", "Grenade" },
                    { "hamr_zm", "HAMR" },
                    { "rpd_zm", "RPD" },
                    { "svu_zm", "SVU-AS" },
                    { "barretm82_zm", "Barrett M82A1" },
                    { "dsr50_zm", "DSR 50" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "tar21_zm", "MTAR" },
                    { "type95_zm", "Type 25" },
                    { "xm8_zm", "M8A1" },
                    { "m16_zm", "Colt M16A1" },
                    { "saritch_zm", "SMR" },
                    { "m14_zm", "M14" },
                    { "srm1216_zm", "M1216" },
                    { "saiga12_zm", "S12" },
                    { "rottweil72_zm", "Olympia" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "pdw57_zm", "PDW-57" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "mp5k_zm", "MP5" },
                    { "ak74u_zm", "AK74u" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "beretta93r_zm", "B23R" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "judge_zm", "Executioner" },
                    { "python_zm", "Python" },
                    { "m1911_zm", "M1911" },
                }
            },
            new MapData()
            {
                MapId = Constants.C_MAPID_ORIGINS,
                MapName = "Origins",
                AutoDisplayWeapons = { "War Machine", "Monkey Bombs" },
                WeaponsBeingTraded = { "War Machine", "Monkey Bombs" },
                UpgradedWeaponIds = { 62, 574, 1342, 3883, 5931, 7467, 57, 5157, 5158, 68, 67, 10, 5152, 16, 528, 4880, 5136, 53, 5, 517, 3077, 5125, 5637, 8, 4616, 4872, 5128, 39, 295, 3111, 5159, 54, 566, 1334, 64, 29, 1309, 5149, 5153, 15, 41, 25, 281, 537, 4889, 5145, 20, 2836, 4116, 4628, 4884, 5140 },
                NewWeaponTable =
                {
                    { "staff_revive_zm", "Sekhmet's Vigor" },
                    { "staff_water_upgraded_zm", "Ull's Arrow" },
                    { "staff_water_zm_cheap", "Staff of Ice" },
                    { "staff_water_zm", "Staff of Ice" },
                    { "staff_lightning_upgraded_zm", "Kimat's Bite" },
                    { "staff_lightning_zm", "Staff of Lightning" },
                    { "staff_fire_upgraded_zm", "Kagutsuchi's Blood" },
                    { "staff_fire_zm", "Staff of Fire" },
                    { "staff_air_upgraded_zm", "Boreas' Fury" },
                    { "staff_air_zm", "Staff of Wind" },
                    { "sticky_grenade_zm", "Semtex" },
                    { "raygun_mark2_zm", "Ray Gun MKII" },
                    { "ray_gun_zm", "Ray Gun" },
                    { "frag_grenade_zm", "Grenade" },
                    { "cymbal_monkey_zm", "ZOMBIE_CYMBAL_MONKEY" },
                    { "claymore_zm", "Claymore" },
                    { "beacon_zm", "ZOMBIE_BEACON" },
                    { "m32_zm", "War Machine" },
                    { "fivesevendw_zm", "Five-seven Dual Wield" },
                    { "c96_zm", "Mauser C96" },
                    { "python_zm", "Python" },
                    { "fiveseven_zm", "Five-seven" },
                    { "kard_zm", "KAP-40" },
                    { "beretta93r_extclip_zm", "B23R Extended Clip" },
                    { "beretta93r_zm", "B23R" },
                    { "dsr50_zm", "DSR 50" },
                    { "ballista_zm", "Ballista" },
                    { "evoskorpion_zm", "Skorpion EVO" },
                    { "mp40_stalker_zm", "MP-40 Adjustable Stock" },
                    { "mp40_zm", "MP40" },
                    { "qcw05_zm", "Chicom CQB" },
                    { "thompson_zm", "M1927" },
                    { "pdw57_zm", "PDW-57" },
                    { "ak74u_extclip_zm", "AK74U Extended Clip" },
                    { "ak74u_zm", "AK74u" },
                    { "ksg_zm", "KSG" },
                    { "srm1216_zm", "M1216" },
                    { "870mcs_zm", "Remington 870 MCS" },
                    { "scar_zm", "SCAR-H" },
                    { "mp44_zm", "STG-44" },
                    { "m14_zm", "M14" },
                    { "fnfal_zm", "FAL" },
                    { "galil_zm", "Galil" },
                    { "type95_zm", "Type 25" },
                    { "hamr_zm", "HAMR" },
                    { "mg08_zm", "MG08/15" },
                }
            }
        };
    }
}