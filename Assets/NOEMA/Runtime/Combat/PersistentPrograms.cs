using System;
namespace NOEMA.Combat
{
    internal enum BladeProgramMode { Standard, Recursive, Thermal, Guard, Energy, Timed, Discard, Ally, Spawn }
    internal sealed class PersistentPrograms
    {
        internal int Layers {get;private set;}
        internal int Remaining {get;private set;}
        internal int Progress {get;private set;}
        int triggered;
        internal BladeProgramMode Mode {get;private set;}
        internal bool CanInstall(BladeProgramMode mode)=>Layers==0 || (Mode==mode && mode==BladeProgramMode.Recursive && Layers<3) || (Mode==mode && mode==BladeProgramMode.Timed);
        internal void Install(BladeProgramMode mode)
        {
            if(!CanInstall(mode))return;
            Mode=mode;if(mode==BladeProgramMode.Timed){Layers=1;Remaining=2;}else Layers++;
        }
        internal void CopyFrom(PersistentPrograms source){Layers=source.Layers;Mode=source.Mode;Remaining=source.Remaining;Progress=source.Progress;triggered=source.triggered;}
        internal string Summary=>Layers==0?"无":Mode+" 剑域 ×"+Layers+(Mode==BladeProgramMode.Timed?" · 剩余"+Remaining+"回合":"");
        internal int OnEvent(Pilot p,BladeProgramMode mode,int count)
        {
            if(Layers==0 || Mode!=mode || p.Hp<=0)return 0;
            int amount=Math.Min(Math.Max(0,count),Math.Max(0,(mode==BladeProgramMode.Discard?5:4)-triggered));
            triggered+=amount;
            int actual=Math.Min(amount,Math.Max(0,p.ResourceMax-p.Resource));p.Resource+=actual;return actual;
        }
        internal int TakeEnergy()
        {
            if(Mode!=BladeProgramMode.Energy || Progress<3)return 0;
            Progress-=3;return 1;
        }
        internal int Tick(Pilot p,int turn)
        {
            if(Layers==0 || p.Hp<=0)return 0;
            triggered=0;
            if(Mode==BladeProgramMode.Discard || Mode==BladeProgramMode.Ally || Mode==BladeProgramMode.Spawn)return 0;
            int amount=Mode==BladeProgramMode.Energy?1:Layers*(Mode==BladeProgramMode.Thermal?4:2);
            int actual=Math.Min(amount,Math.Max(0,p.ResourceMax-p.Resource));
            p.Resource+=actual;
            if(Mode==BladeProgramMode.Energy)Progress+=actual;
            if(Mode==BladeProgramMode.Timed && --Remaining==0)Layers=0;
            if(Mode==BladeProgramMode.Guard)p.Shield+=(amount-actual)*35;
            if(Mode==BladeProgramMode.Thermal){p.Heat+=12;if(p.Heat>=p.Limit)p.LockedUntil=Math.Max(p.LockedUntil,turn+2);}
            return actual;
        }
    }
}
