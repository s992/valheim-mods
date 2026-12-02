using System;
using System.Collections.Generic;

namespace EverythingsANail
{
    // Items that work like the hammer: the radial key opens the tool menu while one is equipped, and it can
    // become any available tool. The game's hammer always is one; players add others (another mod's hammer)
    // with the OtherHammers setting, and mods can register theirs through the Api. Applies to the local player
    // only: it changes which item the player switches from, not which tools are allowed.
    internal static class Hammers
    {
        private static readonly HashSet<string> s_registered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static HashSet<string> s_configured;

        public static IReadOnlyCollection<string> Registered => s_registered;

        public static IReadOnlyCollection<string> Configured
        {
            get
            {
                if (s_configured != null) return s_configured;
                // Another mod may ask before this mod's Awake has bound the settings: don't cache that
                if (Settings.OtherHammers == null) return Array.Empty<string>();
                s_configured = Rules.ParseList(Settings.OtherHammers.Value);
                return s_configured;
            }
        }

        public static bool Is(ItemDrop.ItemData item) => item?.m_dropPrefab != null && IsHammerPrefab(item.m_dropPrefab.name);

        public static bool IsHammerPrefab(string prefab) => IsHammerPrefab(prefab, Configured, s_registered);

        /// <summary>Whether items of a prefab work like the hammer, given the configured and registered names.</summary>
        public static bool IsHammerPrefab(string prefab, IReadOnlyCollection<string> configured, IReadOnlyCollection<string> registered)
        {
            if (string.IsNullOrWhiteSpace(prefab)) return false;
            if (prefab == ToolCatalog.HammerPrefab) return true;
            return Contains(configured, prefab) || Contains(registered, prefab);
        }

        /// <returns>True when the name is new.</returns>
        public static bool Register(string prefab)
        {
            if (string.IsNullOrWhiteSpace(prefab)) return false;
            return s_registered.Add(prefab.Trim());
        }

        public static void OnSettingChanged() => s_configured = null;

        private static bool Contains(IReadOnlyCollection<string> names, string prefab)
        {
            if (names == null) return false;
            if (names is HashSet<string> set && set.Comparer.Equals(StringComparer.OrdinalIgnoreCase)) return set.Contains(prefab);
            foreach (string name in names)
            {
                if (string.Equals(name, prefab, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}
