namespace NOEMA.Combat
{
    internal enum TimedProgramKind { None, Recursion, DiscardBlades, Repair, Cooling, Impact }
    internal sealed class TimedProgram
    {
        internal TimedProgramKind Kind {get;private set;}
        internal int Remaining {get;private set;}
        internal string Source {get;private set;}
        internal void Arm(TimedProgramKind kind,string source){Kind=kind;Remaining=2;Source=source;}
        internal void Advance(){if(Remaining>0 && --Remaining==0){Kind=TimedProgramKind.None;Source=null;}}
        internal void CopyFrom(TimedProgram other){Kind=other.Kind;Remaining=other.Remaining;Source=other.Source;}
        internal string Summary=>Remaining==0?"":Kind+" · "+Remaining+" 回合";
    }
}
