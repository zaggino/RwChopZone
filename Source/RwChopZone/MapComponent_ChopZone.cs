using RimWorld;
using UnityEngine;
using Verse;

namespace RwChopZone;

// The zone is a grid on this component rather than an Area subclass: a save that loses an
// unknown Area class can't load its map, while the game drops an unknown MapComponent.
public class MapComponent_ChopZone(Map map) : MapComponent(map), ICellBoolGiver
{
    private const int ScanIntervalTicks = 2000;

    // Same render queue as vanilla area overlays.
    private const int OverlayRenderQueue = 3650;

    private static readonly Color ZoneColor = new(0.85f, 0.55f, 0.1f);

    private BoolGrid grid;
    private CellBoolDrawer drawer;

    public Color Color => ZoneColor;

    public bool Contains(IntVec3 cell)
    {
        return grid[cell];
    }

    public override void ExposeData()
    {
        Scribe_Deep.Look(ref grid, "grid");
    }

    public override void FinalizeInit()
    {
        grid ??= new BoolGrid(map);
        drawer = new CellBoolDrawer(this, map.Size.x, map.Size.z, OverlayRenderQueue);
        DesignateAll();
    }

    public override void MapComponentTick()
    {
        if (map.IsHashIntervalTick(ScanIntervalTicks))
        {
            DesignateAll();
        }
    }

    public override void MapComponentUpdate()
    {
        drawer.CellBoolDrawerUpdate();
    }

    public void MarkForDraw()
    {
        if (map == Find.CurrentMap && !Find.ScreenshotModeHandler.Active)
        {
            drawer.MarkForDraw();
        }
    }

    public void SetCell(IntVec3 cell, bool inZone)
    {
        grid[cell] = inZone;
        drawer.SetDirty();
        if (inZone)
        {
            TryDesignate(cell);
        }
    }

    public bool GetCellBool(int index)
    {
        return grid[index];
    }

    public Color GetCellExtraColor(int index)
    {
        return Color.white;
    }

    private void DesignateAll()
    {
        foreach (var cell in grid.ActiveCells)
        {
            TryDesignate(cell);
        }
    }

    private void TryDesignate(IntVec3 cell)
    {
        var plant = cell.GetPlant(map);
        if (plant != null && ShouldCut(plant))
        {
            map.designationManager.AddDesignation(new Designation(plant, DesignationDefOf.CutPlant));
        }
    }

    private bool ShouldCut(Plant plant)
    {
        if (plant.Position.Fogged(map))
        {
            return false;
        }

        // Pawns can't stand on trees or saguaro (PassThroughOnly), so they path around them.
        // Bushes and grass are standable.
        if (plant.def.passability == Traversability.Standable || !plant.def.plant.allowAutoCut)
        {
            return false;
        }

        if (plant.TryGetComp(out CompPlantPreventCutting preventCutting) && preventCutting.PreventCutting)
        {
            return false;
        }

        // Growing zones and plant growers are sown on purpose, and any existing designation
        // (cut, harvest, extract) is the player's call.
        return plant.Position.GetPlantToGrowSettable(map) == null &&
               map.designationManager.DesignationOn(plant) == null;
    }
}
