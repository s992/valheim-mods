# Changelog

*This changelog is written by Claude, an AI assistant, from the project's commit history.*

## 1.2.0

- Added an OtherHammers setting: items listed in it (for example another mod's hammer, such as RTFMB's Caw-nstructor) open the tool menu and can become other tools, like the game's hammer. It applies to each player's own game and isn't enforced by the server.
- Added an API for other mods ([docs/api.md](https://github.com/s992/valheim-mods/blob/main/mods/EverythingsANail/docs/api.md)): it tells them which tool a hammer is acting as, so a mod that recognises its tool by name can also recognise the hammer working as that tool. Mods can also register their own hammers through it.
- Fixed tool icons with a hammer badge appearing stretched in the hotbar and inventory when the tool's icon was trimmed or not square (seen with RTFMB's Caw-nstructor).
- The `nail_tools` console command now lists which items work as hammers.

## 1.1.0

- Voxheim support: the hammer working as a hoe now counts as the best hoe the character has carried, instead of a level 1 hoe. Voxheim's higher-level hoe abilities (Carve, Add) unlock as they would with that hoe, with their stamina and durability costs. The upgraded hoe doesn't need to stay in the inventory.
- Added the snow shovel as a new Snow category, on by default for new configs. Existing configs keep their saved categories, so Snow has to be added to the Categories setting there.

## 1.0.3

- If a game update breaks something the mod relies on, the mod now turns itself off completely and says so in game and in the log, instead of running half-patched.
- A malformed rules message from a server is now rejected with a warning (local rules stay) instead of causing an error.
- An error in the radial menu, its hints or tooltips is logged once and shown as a single message instead of repeating every frame (which could block the player's controls).
- On a dedicated server, a config file edit made while the file was still locked is now picked up a moment later instead of being missed.

## 1.0.2

- Added this changelog to the Thunderstore package. No gameplay changes.

## 1.0.1

- New build pieces (for example, oat and potato seeds for the cultivator) are now discovered while carrying a hammer that can become the tool. Previously the real tool had to be in the inventory.

## 1.0.0

- Initial release. The hammer can become any tool that has been in the character's inventory (hoe, cultivator, butcher knife, scythe, fishing rod, axes, pickaxes and tools from other mods), selected from the radial menu.
- Tools are detected by what they do, so tools added by other mods are included automatically.
- Server owners can choose which tools are allowed; the server's rules apply to everyone connected.
