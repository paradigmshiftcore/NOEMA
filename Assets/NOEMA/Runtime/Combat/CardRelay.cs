using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal enum RelayKind { Guard, Attack, Cooling }
    internal sealed class CardRelay
    {
        internal sealed class Entry
        {
            internal RelayKind Kind;
            internal int Owner, Turn, Value;
            internal bool Other;
            internal string Source;
        }
        readonly List<Entry> pending=new List<Entry>();
        internal void Arm(RelayKind kind,int owner,int turn,int value,bool other,string source)
        {
            pending.RemoveAll(e=>e.Turn!=turn || (e.Kind==kind && e.Owner==owner));
            pending.Add(new Entry{Kind=kind,Owner=owner,Turn=turn,Value=value,Other=other,Source=source});
        }
        internal Entry[] Consume(int owner,int turn,bool attack)
        {
            pending.RemoveAll(e=>e.Turn!=turn);
            var result=new List<Entry>();
            foreach(var e in pending)
                if((!e.Other || e.Owner!=owner) && (e.Kind!=RelayKind.Attack || attack)
                    && !result.Exists(r=>r.Kind==e.Kind))result.Add(e);
            foreach(var e in result)pending.Remove(e);
            return result.ToArray();
        }
        internal string Summary(int turn)
        {
            var labels=new List<string>();
            foreach(var e in pending)
                if(e.Turn==turn)labels.Add((e.Other?"其他AI":"任意AI")+" · "+(e.Kind==RelayKind.Guard?"护盾 +":e.Kind==RelayKind.Attack?"攻击增幅 %":"温升降低 ")+e.Value);
            return string.Join(" / ",labels);
        }
        internal void Clear()=>pending.Clear();
    }
}
