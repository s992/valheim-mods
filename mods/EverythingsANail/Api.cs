using System;

namespace EverythingsANail
{
    /// <summary>
    /// For other mods (docs/api.md). EverythingsANail makes a hammer act as another tool by giving it that tool's
    /// shared item data while it's equipped. The item's prefab (<c>m_dropPrefab</c>) stays the hammer's, so a mod
    /// that recognises its tool by prefab name should also ask <see cref="ActingAs"/>.
    /// Call it by reflection, so your mod doesn't need this one installed. This class only grows: members are never
    /// renamed, removed or given new parameters. <see cref="Version"/> goes up when members are added.
    /// </summary>
    public static class Api
    {
        /// <summary>1: ActingAs, IsHammer, RegisterHammer.</summary>
        public const int Version = 1;

        /// <summary>
        /// The prefab name of the tool this item is acting as right now, or null when it isn't acting as another
        /// tool (including when it's null or not a hammer). Cheap enough to call every frame; never throws.
        /// </summary>
        public static string ActingAs(ItemDrop.ItemData item)
        {
            try
            {
                return Impersonation.IsDisguised(item) ? Impersonation.CurrentTool(item)?.Prefab : null;
            }
            catch (Exception e)
            {
                Plugin.Log?.LogWarning($"Api.ActingAs failed: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// True when items of this prefab work like the hammer: the radial key opens the tool menu while one is
        /// equipped, and it can become other tools.
        /// </summary>
        public static bool IsHammer(string prefabName) => Hammers.IsHammerPrefab(prefabName);

        /// <summary>
        /// Makes items of this prefab work like the hammer for the rest of the session, as if the player had added
        /// it to the OtherHammers setting. Call it once, from your plugin's Awake for example.
        /// </summary>
        public static void RegisterHammer(string prefabName)
        {
            if (Hammers.Register(prefabName)) Plugin.Log?.LogInfo($"{prefabName.Trim()} registered as a hammer by another mod");
        }
    }
}
