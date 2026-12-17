using System;
namespace NOEMA.Combat
{
    [Flags]
    internal enum InstructionTrait { None=0, Unique=1, Persistent=2, Retain=4, Initialize=8, Transient=16 }
    internal enum CardDestination { Discard, Exhaust, DrawPool, DrawTop, Removed }
    [Flags]
    internal enum ModTrait { None=0, Amplifier=1, Rewrite=2, Reconstruct=4, Extension=8, Conversion=16, Trigger=32, Routing=64, Synergy=128, Parasite=256, Evolution=512, Keystone=1024, Exclusive=2048 }
    internal struct InstructionProperties
    {
        internal InstructionTrait Traits;
        internal CardDestination Destination;
        internal bool Has(InstructionTrait trait)=>(Traits&trait)==trait;
        internal static InstructionProperties Native(int code)=>new InstructionProperties{Traits=code==22?InstructionTrait.Unique|InstructionTrait.Persistent:InstructionTrait.None,Destination=code==4 || code==22?CardDestination.Exhaust:CardDestination.Discard};
        internal string Summary()=> (Has(InstructionTrait.Unique)?"唯一 · ":"")+(Has(InstructionTrait.Persistent)?"常驻 · ":"")+(Has(InstructionTrait.Retain)?"保留 · ":"")+(Has(InstructionTrait.Transient)?"瞬态 · ":"")+(Destination==CardDestination.Exhaust?"销毁":Destination==CardDestination.DrawPool?"回流":Destination==CardDestination.DrawTop?"回溯":Destination==CardDestination.Removed?"移除":"常规");
    }
    internal struct TraitPatch
    {
        internal InstructionTrait Add, Remove;
        internal CardDestination? Destination;
        internal bool TryApply(InstructionProperties original,out InstructionProperties result)
        {
            result=original;
            if(original.Has(InstructionTrait.Transient) || (Add&Remove)!=0 || ((Add|Remove)&InstructionTrait.Transient)!=0)return false;
            // Only properties with runtime support may be patched in this phase.
            const InstructionTrait supported=InstructionTrait.Unique|InstructionTrait.Retain;
            if(((Add|Remove)&~supported)!=0)return false;
            if(Destination.HasValue && !Enum.IsDefined(typeof(CardDestination),Destination.Value))return false;
            result.Traits=(original.Traits&~Remove)|Add;
            if(Destination.HasValue)result.Destination=Destination.Value;
            return true;
        }
    }
}
