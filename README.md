# Chop Zone

A RimWorld 1.7 mod that adds a chop zone area. Plants that pawns must walk around get the vanilla Cut designation as soon as they appear inside it. Trees and saguaro cacti are the main case, at any growth stage.

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3860078128).

## Use

Open the Zone tab and pick **Expand chop zone** (axe icon) or **Clear chop zone**. Paint the area the same way as Snow clear. With Better Architect Menu, the Zone tab sits under Colony.

Plants get the Cut designation in these cases:

- when you paint the cell;
- when the map loads;
- on a scan every 2000 ticks, which is under an in-game hour.

Pawns cut the marked plants through normal Plant cutting work, and trees give wood when grown.

The mod never designates these plants:

- standable plants, such as bushes, grass and most crops;
- plants in a growing zone or a plant grower (hydroponics, plant pot);
- plants that already have a designation, such as Harvest or Extract tree;
- plants the game never auto-cuts (`allowAutoCut` is false), or whose cutting is prevented by `CompPlantPreventCutting`.

The last rule leaves these trees standing in a chop zone. Cut them by hand with the vanilla Cut designator if you want them gone.

- Anima tree (Royalty).
- Gauranlen tree (Ideology), while its Prevent cutting toggle is on, which is the default. Turn the toggle off and the chop zone marks it.
- Ancient anima tree (Vanilla Exploration Expanded, with Royalty).
- Phorax, xyril and myrlox trees (Vanilla Expanded Framework psychic bloom).

The same rule covers standable plants that the first rule already skips: healroot, ambrosia, tinctoria, anima grass, Gauranlen moss and pods, and the other psychic bloom plants.

Clearing cells from the zone keeps the Cut designations already placed.

Felled trees leave stumps, which aren't plants, so the chop zone doesn't mark them. A stump mod such as [ARY] Automatic Stump Chopping clears them.

## Notes

- With Ideology, the confirmation that the vanilla Cut designator shows for tree lovers is skipped. Pawns whose ideoligion forbids cutting still refuse the job, as in vanilla.
- The mod has no Harmony dependency and no settings.
- Safe to add to an existing save, and safe to remove. The zone is a grid saved on the mod's map component, not a vanilla area. When the mod is gone, the game logs two errors per map about the missing `RwChopZone.MapComponent_ChopZone` class and drops it, and saving again clears them. A vanilla `Area` subclass would instead load as an empty entry in the map's area list and stop the map from loading.

## Build

```
cd Source/RwChopZone
dotnet build -c Release
```

The build writes `1.7/Assemblies/RwChopZone.dll`. It references the game through `Krafs.Rimworld.Ref` 1.7.5041.

## Credits

The per-map `MapComponent` approach and the project layout come from [Cleaning Priority (Continued)](https://github.com/emipa606/CleaningPriority), which is MIT licensed.
