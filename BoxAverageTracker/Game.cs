using System.Collections.Generic;

namespace BoxAverageTracker
{
    public class MapData
    {
        public int MapId { get; set; }
        public string MapName { get; set; }
        public bool Allowed { get; set; } = true; // allowed by default

        public Dictionary<int, string> WeaponTable { get; set; } = new Dictionary<int, string>();
        public Dictionary<string, string> NewWeaponTable { get; set; } = new Dictionary<string, string>();
        public List<string> AutoDisplayWeapons { get; set; } = new List<string>();
        public List<string> WeaponsBeingTraded { get; set; } = new List<string>();
        public List<int> UpgradedWeaponIds { get; set; } = new List<int>();
    }

    public interface IGame
    {
        string Name { get; }
        bool IsGame { get; }
        bool UsingLogIntegration { get; }
        string[] ProcessNames { get; }

        int TimeCount { get; }
        int MapId { get; }

        // player data
        int WhitePoints { get; }
        int WhiteKills { get; }
        int WhiteDowns { get; }
        int WhiteRevives { get; }

        int BluePoints { get; }
        int BlueKills { get; }
        int BlueDowns { get; }
        int BlueRevives { get; }

        int YellowPoints { get; }
        int YellowKills { get; }
        int YellowDowns { get; }
        int YellowRevives { get; }

        int GreenPoints { get; }
        int GreenKills { get; }
        int GreenDowns { get; }
        int GreenRevives { get; }

        // player inventories
        List<int> WhiteInventory { get; }
        List<int> BlueInventory { get; }
        List<int> YellowInventory { get; }
        List<int> GreenInventory { get; }

        List<int> WhiteAmmos { get; }
        List<int> BlueAmmos { get; }
        List<int> YellowAmmos { get; }
        List<int> GreenAmmos { get; }

        bool HasHitBox(int prevPoints, int currPoints, int prevKills, int currKills, int prevDowns, int currDowns);

        IReadOnlyList<string> SpecialWeaponNames { get; }
        IReadOnlyList<string> MapsWithoutTeddyBears { get; }

        List<HashSet<string>> ExclusiveGroups { get; set; }
        HashSet<string> MapsAllowingMultipleMKII { get; set; }

        List<MapData> MapData { get; }
    }
}