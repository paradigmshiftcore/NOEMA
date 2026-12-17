using System;
namespace NOEMA.Combat
{
    // Candidate-only definitions. No claim of combat handler support.
    internal sealed class ProceduralAbility
    {
        internal readonly string Id, Family, Label;
        internal readonly int UnitCost, UnitValue;
        internal ProceduralAbility(string id,string family,string label,int cost,int value)
        {Id=id;Family=family;Label=label;UnitCost=cost;UnitValue=value;}
    }
    internal static class ProceduralAbilityCatalog
    {
        static readonly ProceduralAbility[] Definitions={
            new ProceduralAbility("damage.percent","OVERDRIVE","伤害增幅",10,10),
            new ProceduralAbility("heat.reduce","ECO","温升降低",8,2),
            new ProceduralAbility("shield.percent","BASTION","护盾增幅",10,10),
            new ProceduralAbility("resource.extra","GENESIS","原生资源增幅",12,1)
        };
        internal static ProceduralAbility[] All()=> (ProceduralAbility[])Definitions.Clone();
        internal static ProceduralAbility Find(string id)=>Array.Find(Definitions,d=>d.Id==id);
        internal static int Value(ProceduralAbility d,int tier)=>Math.Max(1,(d.UnitValue*tier+4)/5);
        internal static int Cost(ProceduralAbility d,int tier)=>Math.Max(1,(d.UnitCost*tier+4)/5);
    }
}
