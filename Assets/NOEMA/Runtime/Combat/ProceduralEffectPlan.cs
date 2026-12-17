using System.Collections.Generic;
namespace NOEMA.Combat
{
    // Compilation descriptor, deliberately not a battle executor.
    internal sealed class ProceduralEffect
    {
        internal readonly string Id;
        internal readonly int Value;
        internal readonly bool Mechanism;
        internal ProceduralEffect(string id,int value,bool mechanism){Id=id;Value=value;Mechanism=mechanism;}
    }
    internal static class ProceduralEffectPlan
    {
        internal static ProceduralEffect[] Compile(ProceduralModInstance source)
        {
            if(ProceduralModValidator.Validate(source)!="")return null;
            var effects=new List<ProceduralEffect>();
            int growth=ProceduralModRules.GrowthPercent(source.level);
            void Add(ProceduralAbility d,int value)
            {
                effects.Add(new ProceduralEffect(d.Id,d.Mechanism?value:(value*(100+growth)+50)/100,d.Mechanism));
            }
            var core=ProceduralAbilityCatalog.Find(source.coreId);Add(core,core.UnitValue);
            foreach(var affix in source.affixes)Add(ProceduralAbilityCatalog.Find(affix.abilityId),affix.value);
            return effects.ToArray();
        }
    }
}
