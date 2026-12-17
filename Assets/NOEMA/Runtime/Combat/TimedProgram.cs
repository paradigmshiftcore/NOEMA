using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal enum TimedProgramKind { None, Recursion, DiscardBlades, Repair, Cooling, Impact }
    internal sealed class TimedProgram
    {
        internal sealed class Entry
        {
            internal TimedProgramKind Kind;
            internal int Remaining;
            internal string Source;
        }
        readonly List<Entry> entries=new List<Entry>();
        internal void Arm(TimedProgramKind kind,string source)
        {
            if(kind==TimedProgramKind.None)return;
            var e=entries.Find(x=>x.Kind==kind);
            if(e==null){e=new Entry{Kind=kind};entries.Add(e);}
            e.Remaining=2;e.Source=source;
        }
        internal Entry[] Snapshot()=>entries.ToArray();
        internal void Advance(){foreach(var e in entries)e.Remaining--;entries.RemoveAll(e=>e.Remaining<=0);}
        internal void CopyFrom(TimedProgram other)
        {
            entries.Clear();foreach(var e in other.entries)entries.Add(new Entry{Kind=e.Kind,Remaining=e.Remaining,Source=e.Source});
        }
        internal string Summary=>entries.Count==0?"无":string.Join(" / ",entries.ConvertAll(e=>e.Kind+" · "+e.Remaining+"回合"));
    }
}
