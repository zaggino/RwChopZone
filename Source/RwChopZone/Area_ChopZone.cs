using UnityEngine;
using Verse;

namespace RwChopZone;

public class Area_ChopZone : Area
{
    public Area_ChopZone()
    {
    }

    public Area_ChopZone(AreaManager areaManager) : base(areaManager)
    {
    }

    public override string Label => "RwChopZone_AreaLabel".Translate();

    public override Color Color => new(0.85f, 0.55f, 0.1f);

    public override int ListPriority => 4900;

    public override string GetUniqueLoadID()
    {
        return "Area_" + ID + "_RwChopZone";
    }
}
