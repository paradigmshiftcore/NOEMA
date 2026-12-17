using System;
namespace NOEMA.Combat
{
    internal enum ModCompatibilityKind { Universal, Adaptive, Exclusive, Unsupported }
    // Explicit effect-level routes. Original rolled instance is never mutated.
    internal static class ModCompatibility
    {
        internal static ModCompatibilityKind Kind(string id)
        {
            switch(id)
            {
                case "route.retain":case "route.top":case "damage.percent":
                case "shield.percent":case "heat.reduce":case "resource.extra":
                    return ModCompatibilityKind.Universal;
                case "generation.future":case "impact.future":
                case "aegis.counter":case "defense.counter":
                case "aegis.break":case "defense.break":
                    return ModCompatibilityKind.Adaptive;
                default:
                    return id!=null && (id.StartsWith("field.",StringComparison.Ordinal) || ProceduralMechanisms.Find(id)!=null)
                        ?ModCompatibilityKind.Exclusive:ModCompatibilityKind.Unsupported;
            }
        }
        internal static bool Resolve(string id,int nativeCode,out string resolved)
        {
            resolved=id;
            switch(Kind(id))
            {
                case ModCompatibilityKind.Universal:return true;
                case ModCompatibilityKind.Adaptive:
                    switch(id)
                    {
                        case "generation.future":case "impact.future":
                            resolved=nativeCode==0?"generation.future":nativeCode==8?"impact.future":null;break;
                        case "aegis.counter":case "defense.counter":
                            resolved=nativeCode==3?"aegis.counter":nativeCode==6?"defense.counter":null;break;
                        case "aegis.break":case "defense.break":
                            resolved=nativeCode==3?"aegis.break":nativeCode==6?"defense.break":null;break;
                    }
                    return resolved!=null && ProceduralMechanisms.Find(resolved)!=null && ProceduralAbilityCatalog.Find(resolved)!=null;
                case ModCompatibilityKind.Exclusive:
                    if(id.StartsWith("field.",StringComparison.Ordinal))return nativeCode==22;
                    return ProceduralMechanisms.Find(id)?.Code==nativeCode;
                default:return false;
            }
        }
    }
}
