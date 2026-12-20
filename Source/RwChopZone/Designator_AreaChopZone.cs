using RimWorld;
using UnityEngine;
using Verse;

namespace RwChopZone;

public abstract class Designator_AreaChopZone : Designator_Cells
{
    private readonly bool adding;

    protected Designator_AreaChopZone(DesignateMode mode)
    {
        adding = mode == DesignateMode.Add;
        useMouseIcon = true;
    }

    public override bool DragDrawMeasurements => true;

    public override DrawStyleCategoryDef DrawStyleCategory => DrawStyleCategoryDefOf.Areas;

    private MapComponent_ChopZone ChopZone => Map.GetComponent<MapComponent_ChopZone>();

    public override AcceptanceReport CanDesignateCell(IntVec3 c)
    {
        if (!c.InBounds(Map))
        {
            return false;
        }

        return ChopZone.Area[c] != adding;
    }

    public override void DesignateSingleCell(IntVec3 c)
    {
        ChopZone.SetCell(c, adding);
    }

    public override void SelectedUpdate()
    {
        GenUI.RenderMouseoverBracket();
        ChopZone.Area.MarkForDraw();
    }
}

public class Designator_AreaChopZoneExpand : Designator_AreaChopZone
{
    public Designator_AreaChopZoneExpand() : base(DesignateMode.Add)
    {
        defaultLabel = "RwChopZone_DesignatorExpand".Translate();
        defaultDesc = "RwChopZone_DesignatorExpandDesc".Translate();
        icon = ContentFinder<Texture2D>.Get("UI/Designators/HarvestWood");
        soundDragSustain = SoundDefOf.Designate_DragAreaAdd;
        soundDragChanged = SoundDefOf.Designate_DragZone_Changed;
        soundSucceeded = SoundDefOf.Designate_ZoneAdd;
    }
}

public class Designator_AreaChopZoneClear : Designator_AreaChopZone
{
    public Designator_AreaChopZoneClear() : base(DesignateMode.Remove)
    {
        defaultLabel = "RwChopZone_DesignatorClear".Translate();
        defaultDesc = "RwChopZone_DesignatorClearDesc".Translate();
        icon = ContentFinder<Texture2D>.Get("UI/Designators/PreventCutting");
        soundDragSustain = SoundDefOf.Designate_DragAreaDelete;
        soundSucceeded = SoundDefOf.Designate_ZoneDelete;
    }
}
