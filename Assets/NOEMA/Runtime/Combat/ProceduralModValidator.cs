using System;
using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal static class ProceduralModValidator
    {
        internal static string Validate(ProceduralModInstance m)
        {
            if(m==null || m.version!=1 || string.IsNullOrWhiteSpace(m.id))return "实例或版本无效";
            if((int)m.rarity<0 || (int)m.rarity>5 || m.level<0 || m.level>10 || m.maturity<0 || m.maturity>100 || m.attempts<0)return "成长参数无效";
            var core=ProceduralAbilityCatalog.Find(m.coreId);
            if(core==null || core.Family!=m.familyId || m.affixes==null)return "核心或家族无效";
            int cost=0,native=0,extra=0,extensions=0;
            int scalable=core.Mechanism?0:core.UnitCost;
            var seen=new HashSet<string>{m.coreId};
            foreach(var a in m.affixes)
            {
                if(a==null || a.tier<1 || a.tier>5 || !seen.Add(a.abilityId))return "词缀重复或无效";
                var d=ProceduralAbilityCatalog.Find(a.abilityId);
                if(d==null || a.value!=ProceduralAbilityCatalog.Value(d,a.tier))return "词缀数值无效";
                cost+=ProceduralAbilityCatalog.Cost(d,a.tier);
                if(a.extension!=d.Mechanism || (a.extension && a.added))return "扩展类型无效";
                if(a.extension)extensions++;else if(a.added)extra++;else native++;
                if(!d.Mechanism)scalable+=ProceduralAbilityCatalog.Cost(d,a.tier);
            }
            int total=core.UnitCost+cost;
            int synergy=Synergy(seen);
            int growth=(scalable*ProceduralModRules.GrowthPercent(m.level)+99)/100;
            if(!ProceduralModRules.Fits(m.rarity,m.budget,core.UnitCost,cost+growth,synergy,native,extra,extensions))return "能力预算或插槽超限";
            if(m.gb<MinimumGB(total+growth+synergy) || m.watts<MinimumWatts(total+growth+synergy))return "GB/W低于预算下限";
            return "";
        }
        internal static int MinimumGB(int cost)=>Math.Max(1,(cost+9)/10);
        internal static int MinimumWatts(int cost)=>Math.Max(1,(cost+4)/5);
        internal static int Synergy(HashSet<string> ids)
        {
            int cost=0;
            if(ids.Contains("repeat.partial") && ids.Contains("energy.refund"))cost+=25;
            if(ids.Contains("repeat.partial") && ids.Contains("copy.native"))cost+=20;
            return cost;
        }
        internal static void Price(ProceduralModInstance m)
        {
            var core=ProceduralAbilityCatalog.Find(m.coreId);
            int total=core.UnitCost, scalable=core.Mechanism?0:core.UnitCost;
            var ids=new HashSet<string>{m.coreId};
            foreach(var a in m.affixes)
            {
                var d=ProceduralAbilityCatalog.Find(a.abilityId);
                int cost=ProceduralAbilityCatalog.Cost(d,a.tier);
                total+=cost; if(!d.Mechanism)scalable+=cost; ids.Add(a.abilityId);
            }
            total+=(scalable*ProceduralModRules.GrowthPercent(m.level)+99)/100+Synergy(ids);
            m.gb=Math.Max(m.gb,MinimumGB(total));m.watts=Math.Max(m.watts,MinimumWatts(total));
        }
    }
}
