using System;
using System.Collections.Generic;

using System.Linq;

namespace BoxAverageTracker
{
    public class PlayerLoadout
    {
        public static List<string> Parse(string[] args)
        {
            var weapons = new List<string>();

            for (int i = 3; i < args.Length; i++)
            {
                string kv = args[i];
                if (string.IsNullOrWhiteSpace(kv))
                    continue;

                int eq = kv.IndexOf('=');
                if (eq < 0)
                    continue;

                string key = kv.Substring(0, eq).Trim();
                string value = kv.Substring(eq + 1).Trim();

                if (string.IsNullOrEmpty(value) ||
                    value.Equals("undefined", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (key.StartsWith("primary", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("lethal", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("tactical", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("placeable_mine", StringComparison.OrdinalIgnoreCase) ||
                    key.Equals("melee", StringComparison.OrdinalIgnoreCase))
                {
                    weapons.Add(value);
                }
            }

            return weapons;
        }
    }
}