# Rimworld Crewmate Xenotype
![compatible with rimworld 1.6](https://img.shields.io/badge/rimworld-1.6-blue) ![compatible with rimworld 1.6](https://img.shields.io/badge/multiplayer-compatible-green?link=https%3A%2F%2Fgithub.com%2Frwmt%2FMultiplayer)
---

## Multiplayer compatibility

The mod has been developed with the intention of being compatible with [Rimworld Multiplayer]().

This includes:
- All impostor gizmos synced
- [WIP] Patch to Big & Small framework to prevent bugged races

If you find a multiplayer compatibility issue, please follow these troubleshooting steps:

1. Try with just Among the Rim and Multiplayer
2. Slowly reintroduce mods until your problem can be reproduces
3. Open a [GitHub issue]() with these details. 

## Build instructions

`dotnet build Source -c "Release"`, or `dotnet build Source -c "Debug"` to enable debug messages in the Rimworld console

.dlls will be created in the `Assemblies` folder 

**Warning**: The Debug build features ALOT of logging, and are only intended to be used by developers

