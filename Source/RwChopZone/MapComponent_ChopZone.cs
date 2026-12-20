using RimWorld;
using Verse;

namespace RwChopZone;

public class MapComponent_ChopZone(Map map) : MapComponent(map)
{
    private const int ScanIntervalTicks = 2000;

    public Area_ChopZone Area { get; private set; }

    public override void FinalizeInit()
    {
        // Maps created or saved without this mod have no chop zone yet.
        Area = map.areaManager.Get<Area_ChopZone>();
        if (Area == null)
        {
            Area = new Area_ChopZone(map.areaManager);
            map.areaManager.AllAreas.Add(Area);
        }

        DesignateAll();
    }

    public override void MapComponentTick()
    {
        if (map.IsHashIntervalTick(ScanIntervalTicks))
        {
            DesignateAll();
        }
    }

    public void SetCell(IntVec3 cell, bool inZone)
    {
        Area[cell] = inZone;
        if (inZone)
        {
            TryDesignate(cell);
        }
    }

    private void DesignateAll()
    {
        foreach (var cell in Area.ActiveCells)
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
