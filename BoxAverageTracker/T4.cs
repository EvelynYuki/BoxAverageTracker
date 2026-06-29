using System.Collections.Generic;

namespace BoxAverageTracker
{
    public class T4 : IGame
    {
        static class Constants
        {
            public const int C_TIMEADDRESS = 0x176C8AC;

            #region White Addresses

            #endregion

            #region Blue Addresses

            #endregion

            #region Yellow Addresses

            #endregion

            #region Green Addresses

            #endregion
        }

        public string Name => "World at War";

        public bool IsGame => BoxTracker.ReadInt(0x401337) == 360;

        public bool UsingLogIntegration => true;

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

        #region Memory Reads
        public int TimeCount => 0;
        public int MapId => 0;

        public int WhitePoints => 0;
        public int WhiteKills => 0;
        public int WhiteDowns => 0;
        public int WhiteRevives => 0;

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

        public List<int> WhiteInventory => new List<int>();
        public List<int> BlueInventory => new List<int>();
        public List<int> YellowInventory => new List<int>();
        public List<int> GreenInventory => new List<int>();

        public List<int> WhiteAmmos => new List<int>();
        public List<int> BlueAmmos => new List<int>();
        public List<int> YellowAmmos => new List<int>();
        public List<int> GreenAmmos => new List<int>();
        #endregion

        public IReadOnlyList<string> SpecialWeaponNames { get; } = new[]
        {
            "Flamethrower", "Wunderwaffe DG-2"
        };

        public IReadOnlyList<string> MapsWithoutTeddyBears { get; } = new List<string>();

        public List<HashSet<string>> ExclusiveGroups { get; set; } = new List<HashSet<string>>();
        public HashSet<string> MapsAllowingMultipleMKII { get; set; } = new HashSet<string>();

        public List<MapData> MapData { get; } = new List<MapData>
        {

        };
    }
}