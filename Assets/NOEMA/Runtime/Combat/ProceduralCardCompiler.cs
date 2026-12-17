using System;
using System.Collections.Generic;
namespace NOEMA.Combat
{
    // Explicit opt-in only. Never attaches effects to copied cards.
    internal static class ProceduralCardCompiler
    {
        internal static Card Compile(Card native,string owner,IEnumerable<ProceduralModInstance> mods,out string error,int powerLimit=36,bool allowAdapters=false)
        {
            error="不兼容的原生指令";
            if(native==null || native.Id<0 || native.Id>=8 || mods==null || string.IsNullOrEmpty(owner))return null;
            var card=new Card(native.Id,native.Code,false,false,false,false);
            var seen=new HashSet<string>();var abilities=new HashSet<string>();bool fieldRewrite=false,routeRewrite=false,primaryRewrite=false;int count=0,watts=0;
            foreach(var m in mods)
            {
                error="实例、归属或搭载数量无效";
                if(ProceduralModValidator.Validate(m)!="" || m.ownerId!=owner || !seen.Add(m.id) || ++count>2)return null;
                if(m.watts>powerLimit-watts){error="功耗超限";return null;}watts+=m.watts;
                foreach(var original in ProceduralEffectPlan.Compile(m))
                {
                    var effect=original;
                    if(allowAdapters)
                    {
                        if(!ModCompatibility.Resolve(original.Id,native.Code,out var resolved))
                        {error="目标指令不兼容："+original.Id;return null;}
                        if(resolved!=original.Id)effect=new ProceduralEffect(resolved,original.Value,original.Mechanism);
                    }
                    error="尚未支持或不兼容的能力："+effect.Id;
                    var definition=ProceduralMechanisms.Find(effect.Id);
                    bool primary=effect.Id.StartsWith("field.",StringComparison.Ordinal) || (definition!=null && definition.Operation!=MechanismOperation.RelayAttack && definition.Operation!=MechanismOperation.RelayCool && definition.Operation!=MechanismOperation.SwapGuard && definition.Operation!=MechanismOperation.SpawnBlade);
                    if(primary && primaryRewrite){error="每张指令只能搭载一种主改造机制";return null;}
                    if(primary)primaryRewrite=true;
                    switch(effect.Id)
                    {
                        case "field.recursive":
                        case "field.thermal":
                        case "field.guard":
                        case "field.energy":
                        case "field.timed":
                        case "field.discard":
                        case "field.ally":
                        case "field.spawn":
                            if(card.Code!=22 || fieldRewrite)return null;
                            fieldRewrite=true;
                            if(effect.Id=="field.recursive" || effect.Id=="field.timed")
                            {
                                if(routeRewrite)return null;routeRewrite=true;
                                var patch=new TraitPatch{Remove=InstructionTrait.Unique,Destination=effect.Id=="field.timed"?CardDestination.DrawTop:CardDestination.DrawPool};
                                if(!patch.TryApply(card.Properties,out var props))return null;card.Properties=props;
                                card.ProgramMode=effect.Id=="field.timed"?BladeProgramMode.Timed:BladeProgramMode.Recursive;
                            }
                            else card.ProgramMode=effect.Id=="field.thermal"?BladeProgramMode.Thermal:effect.Id=="field.guard"?BladeProgramMode.Guard:effect.Id=="field.energy"?BladeProgramMode.Energy:effect.Id=="field.discard"?BladeProgramMode.Discard:effect.Id=="field.ally"?BladeProgramMode.Ally:BladeProgramMode.Spawn;
                            break;
                        case "route.retain":
                            if(!abilities.Add(effect.Id))return null;
                            var retain=new TraitPatch{Add=InstructionTrait.Retain};
                            if(!retain.TryApply(card.Properties,out var retained))return null;card.Properties=retained;break;
                        case "route.top":
                            if(routeRewrite || card.Properties.Has(InstructionTrait.Unique) || card.Properties.Destination==CardDestination.Exhaust)return null;
                            routeRewrite=true;
                            var top=new TraitPatch{Destination=CardDestination.DrawTop};
                            if(!top.TryApply(card.Properties,out var routed))return null;card.Properties=routed;break;
                        case "damage.percent":if(card.BladeShield || card.DelayBlades || !Battle.Attack(card) || card.Code==13 || card.Code==16 || card.Code==17 || card.Code==18)return null;card.ProceduralDamage=Math.Min(30,card.ProceduralDamage+effect.Value);break;
                        case "shield.percent":if(card.Code!=3 && card.Code!=6)return null;card.ProceduralShield=Math.Min(30,card.ProceduralShield+effect.Value);break;
                        case "heat.reduce":if(native.Heat<=0)return null;card.Heat=Math.Max(0,card.Heat-effect.Value);break;
                        case "resource.extra":if(card.Code!=0 && card.Code!=8)return null;card.ProceduralResource=Math.Min(2,card.ProceduralResource+effect.Value);break;
                        default:if(!ProceduralMechanisms.Attach(card,effect.Id,"procedural:"+m.id))return null;break;
                    }
                    card.Effects+="  "+ProceduralAbilityCatalog.Find(effect.Id).Label+(effect.Mechanism?"":" "+effect.Value);
                }
            }
            error="";return card;
        }
    }
}
