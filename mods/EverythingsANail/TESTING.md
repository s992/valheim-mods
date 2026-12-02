# EverythingsANail: in-game test list

*Written and kept current by AI agents (AGENTS.md). CI can't run the game client: this is what a human checks before
a release, riskiest first. Agents add to it when a change needs a new check.*

Before anything: only one copy of the mod loads (no `EverythingsANail.dll` both in `plugins/EverythingsANail/` and a Thunderstore
folder), and `BepInEx/LogOutput.log` has `EverythingsANail <version> loaded` and no `EverythingsANail is turned off` line.

## Other hammers and icons (RTFMB)

With RTFMB installed and `OtherHammers = RTFMB_Cawnstructor`:

1. Hammer switched to the Caw-nstructor: its hotbar and inventory icon has the same proportions as the real
   Caw-nstructor's, with the hammer badge in the corner. Switch to the hoe too: its badged icon isn't stretched.
2. With the Caw-nstructor equipped, the radial key opens the tool menu with the Caw-nstructor first (marked "In
   hand"). Pick the hoe: it hoes, with the Caw-nstructor's durability bar and a Caw-nstructor badge. Pick the
   Caw-nstructor again: it's itself, and B starts RTFMB's raven flight.
3. Remove `RTFMB_Cawnstructor` from OtherHammers (Configuration Manager) while the Caw-nstructor is acting as the
   hoe: it turns back into itself, and the radial key opens the vanilla menu again.
4. `nail_tools` lists `Hammers: Hammer, RTFMB_Cawnstructor`.

## Voxheim (hoe levels)

5. Carry a hoe upgraded to level 4 or higher once, then put it away. Switch the hammer to the hoe: Carve (and Add
   at 5) is in the build menu, the tooltip says "Works as a level N Hoe", and Carve costs Voxheim's per-level
   stamina, not the vanilla hoe's.
6. Upgrade a hoe at the workbench while carrying it: the hammer's hoe level follows without relogging.
7. Log out and back in: the remembered level is still there, even with the upgraded hoe in a chest.
8. The log has no `Voxheim's hoe levels changed` or `Voxheim's hoe costs changed` warning.

## Snow shovel

9. `nail_tools` lists `SnowShovel` under Snow, and the pickaxes still under Mining.
10. With Snow in Categories and the shovel owned once, the hammer as the shovel clears deep snow in the Deep North.

## Multiplayer (dedicated server running the mod)

11. Server config `OnlyAllow = Hoe`: a client's radial menu offers only the hammer and hoe, whatever the client's
   own config says. The client log has `Using the server's tool rules`.
12. Edit the server's config file while a client is connected: the client's menu follows within a few seconds.
13. Client with the server's rules leaves and plays single player: its own rules apply again.

## Single player

14. With the hammer equipped, the radial key opens the tool menu; picking the hoe/cultivator/pickaxe makes the
   hammer act as it (build menu, attacks, skill), with the hammer's durability bar.
15. Log out with the hammer disguised and back in: it comes back as the same tool; dropped or put in a chest it's
   a plain hammer.
16. At a workbench the disguised hammer turns back into a hammer (no tool upgrade offered for it).
17. A tool you've never owned isn't offered; one excluded by the config isn't either.
18. Epic Loot magic on the hammer survives switching tools.
19. `nail_tools` in the console lists the tools and their internal names.

After a session: no `[Error` lines from `EverythingsANail` in `BepInEx/LogOutput.log`, and no `Error in ...` or `kept failing`
lines (the mod's error guards write those).
