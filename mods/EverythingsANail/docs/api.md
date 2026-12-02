# EverythingsANail: API for other mods

*Written by Claude, an AI assistant, and kept current with the code (`Api.cs`).*

EverythingsANail lets a hammer act as any tool the player has owned. It does this by swapping the equipped item's
shared data (`ItemDrop.ItemData.m_shared`) for a copy of the tool's. **The item's prefab (`m_dropPrefab`) stays the
hammer's**, so a save or a drop is always a plain hammer. A mod that recognises its own tool by prefab name won't
see the hammer acting as that tool. `EverythingsANail.Api` answers that question, and lets a mod make its own hammer
open the tool menu.

## The API

```csharp
namespace EverythingsANail
{
    public static class Api
    {
        public const int Version = 1;

        // Prefab name of the tool this item is acting as right now, or null when it isn't acting as another tool.
        // Cheap enough to call every frame; never throws.
        public static string ActingAs(ItemDrop.ItemData item);

        // True when items of this prefab work like the hammer (open the tool menu, can become other tools)
        public static bool IsHammer(string prefabName);

        // Makes items of this prefab work like the hammer for the session. Call it once, e.g. from Awake.
        public static void RegisterHammer(string prefabName);
    }
}
```

**Stability:** members are only ever added, with `Version` going up. Existing members are never renamed, removed or
given new parameters. A unit test pins the signatures above.

## Calling it without depending on EverythingsANail

Look the methods up by reflection once. When EverythingsANail isn't installed, the lookup finds nothing and your
mod carries on as before. No reference to `EverythingsANail.dll` and no `BepInDependency` are needed. A soft
dependency, `[BepInDependency("s992.EverythingsANail", BepInDependency.DependencyFlags.SoftDependency)]`, only
matters if you call `RegisterHammer` from your `Awake` and want EverythingsANail to log it.

```csharp
using System;
using HarmonyLib;

internal static class EverythingsANailCompat
{
    private static readonly Func<ItemDrop.ItemData, string> s_actingAs = Find<Func<ItemDrop.ItemData, string>>("ActingAs");
    private static readonly Action<string> s_registerHammer = Find<Action<string>>("RegisterHammer");

    // The tool this item is acting as through EverythingsANail, or null
    public static string ActingAs(ItemDrop.ItemData item) => s_actingAs?.Invoke(item);

    public static void RegisterHammer(string prefab) => s_registerHammer?.Invoke(prefab);

    private static T Find<T>(string name) where T : Delegate
    {
        var method = AccessTools.TypeByName("EverythingsANail.Api")?.GetMethod(name);
        return method == null ? null : (T)Delegate.CreateDelegate(typeof(T), method, false);
    }
}
```

## Recognising your tool

Check the prefab, then ask what the item is acting as:

```csharp
static bool IsMyTool(ItemDrop.ItemData item) =>
    item?.m_dropPrefab != null &&
    (EverythingsANailCompat.ActingAs(item) ?? item.m_dropPrefab.name) == "MyMod_MyTool";
```

This covers both directions:
- A hammer acting as `MyMod_MyTool` counts as your tool.
- Your own tool, if it works like a hammer (`RegisterHammer`, or a player's `OtherHammers` setting) and is currently
  acting as a hoe, doesn't count as your tool. It's a hoe for now.

While acting as a tool, the item has that tool's attacks, build menu, skill and name. Its durability, quality,
weight and custom data stay the hammer's own.

## Making your hammer work like the game's hammer

`RegisterHammer("MyMod_MyHammer")` makes your item open EverythingsANail's tool menu on the radial key, and lets it
become any tool the player has owned. Players can do the same for any item with the `OtherHammers` setting. Only
the local player is affected. The server's rules on which tools are allowed still apply.

## Questions and changes

Open an issue on [s992/valheim-mods](https://github.com/s992/valheim-mods/issues) if you need something the API
doesn't cover.
