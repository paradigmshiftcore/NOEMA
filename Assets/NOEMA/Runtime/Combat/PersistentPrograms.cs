using System;
namespace NOEMA.Combat
{
    internal enum BladeProgramMode { Standard, Recursive, Thermal, Guard }
    internal sealed class PersistentPrograms
    {
        internal int Layers {get;private set;}
        internal BladeProgramMode Mode {get;private set;}
        internal bool CanInstall(BladeProgramMode mode)=>Layers==0 || (Mode==mode && mode==BladeProgramMode.Recursive && Layers<3);
        internal void Install(BladeProgramMode mode)
        {
            if(!CanInstall(mode))return;
            Mode=mode;Layers++;
        }
        internal void CopyFrom(PersistentPrograms source){Layers=source.Layers;Mode=source.Mode;}
        internal string Summary=>Layers==0?"无":Mode+" 剑域 ×"+Layers;
        internal int Tick(Pilot p,int turn)
        {
            if(Layers==0 || p.Hp<=0)return 0;
            int amount=Layers*(Mode==BladeProgramMode.Thermal?4:2);
            int actual=Math.Min(amount,Math.Max(0,p.ResourceMax-p.Resource));
            p.Resource+=actual;
            if(Mode==BladeProgramMode.Guard)p.Shield+=(amount-actual)*35;
            if(Mode==BladeProgramMode.Thermal){p.Heat+=12;if(p.Heat>=p.Limit)p.LockedUntil=Math.Max(p.LockedUntil,turn+2);}
            return actual;
        }
    }
}
