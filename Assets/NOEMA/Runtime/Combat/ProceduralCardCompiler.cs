using System;
using System.Collections.Generic;
namespace NOEMA.Combat
{
    // Explicit opt-in only. Never attaches effects to copied cards.
    internal static class ProceduralCardCompiler
    {
        internal static Card Compile(Card native,string owner,IEnumerable<ProceduralModInstance> mods,out string error,int powerLimit=36)
        {
            error="不兼容的原生指令";
            if(native==null || native.Id<0 || native.Id>=8 || mods==null || string.IsNullOrEmpty(owner))return null;
            var card=new Card(native.Id,native.Code,false,false,false,false);
            var seen=new HashSet<string>();int count=0,watts=0;
            foreach(var m in mods)
            {
                error="实例、归属或搭载数量无效";
                if(ProceduralModValidator.Validate(m)!="" || m.ownerId!=owner || !seen.Add(m.id) || ++count>2)return null;
                if(m.watts>powerLimit-watts){error="功耗超限";return null;}watts+=m.watts;
                foreach(var effect in ProceduralEffectPlan.Compile(m))
                {
                    error="尚未支持或不兼容的能力："+effect.Id;
                    switch(effect.Id)
                    {
                        case "blade.recovery":if(card.Code!=1 || card.BladeRecovery)return null;card.BladeRecovery=true;break;
                        case "impact.retain":if(card.Code!=7 || card.RetainImpact)return null;card.RetainImpact=true;break;
                        case "blade.retain":if(card.Code!=1 || card.RetainBlades)return null;card.RetainBlades=true;break;
                        case "shield.impact":if(card.Code!=6 || card.ShieldImpact)return null;card.ShieldImpact=true;break;
                        case "repeat.partial":if(card.Code!=1 || card.Repeat!=0)return null;card.Repeat=50;card.ModSources[Mod.Echo]="procedural:"+m.id;break;
                        case "damage.percent":if(!Battle.Attack(card) || card.Code==13 || card.Code==16 || card.Code==17 || card.Code==18)return null;card.ProceduralDamage=Math.Min(30,card.ProceduralDamage+effect.Value);break;
                        case "shield.percent":if(card.Code!=3 && card.Code!=6)return null;card.ProceduralShield=Math.Min(30,card.ProceduralShield+effect.Value);break;
                        case "heat.reduce":if(native.Heat<=0)return null;card.Heat=Math.Max(0,card.Heat-effect.Value);break;
                        case "resource.extra":if(card.Code!=0 && card.Code!=8)return null;card.ProceduralResource=Math.Min(2,card.ProceduralResource+effect.Value);break;
                        default:return null;
                    }
                    card.Effects+="  "+ProceduralAbilityCatalog.Find(effect.Id).Label+(effect.Mechanism?"":" "+effect.Value);
                }
            }
            error="";return card;
        }
    }
}
