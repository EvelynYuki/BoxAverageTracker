using System.Collections.Generic;
using System.Diagnostics;

namespace BoxAverageTracker
{
    public class T6 : IGame
    {
        static class Constants
        {
            public const int C_TIMEADDRESS = 0x290B8BC;

            public const int C_MAPADDRESS1 = 0x107F0B4;
            public const int C_MAPADDRESS2 = 0x107F858;
            public const int C_MAPADDRESS3 = 0x107FD70;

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
        }

        public string Name => "Black Ops II";

        public bool IsGame => BoxTracker.ReadInt(0x401337) == -402650513;

        // pluto only because thats mandatory for wrs
        public string[] ProcessNames { get; } =
        {
            "plutonium-bootstrapper-win32"
        };

        #region Memory Reads
        public int TimeCount => BoxTracker.ReadInt(Constants.C_TIMEADDRESS);
        public int MapId => BoxTracker.ReadInt(Constants.C_MAPADDRESS1);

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
            Constants.C_WHITEWEAPONSLOT7, Constants.C_WHITEWEAPONSLOT8, Constants.C_WHITEWEAPONSLOT9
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

        public List<MapData> MapData { get; } = new List<MapData>
        {

        };
    }
}