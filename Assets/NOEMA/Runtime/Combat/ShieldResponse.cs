namespace NOEMA.Combat
{
    internal enum ShieldResponseKind { None, Counter, BreakRefund, Carry }
    internal sealed class ShieldResponse
    {
        internal ShieldResponseKind Kind {get;private set;}
        internal string Source {get;private set;}
        internal void Arm(ShieldResponseKind kind,string source){Kind=kind;Source=source;}
        internal int CounterDamage(int absorbed)=>Kind==ShieldResponseKind.Counter?absorbed/2:0;
        internal bool Refund(int before,int absorbed)=>Kind==ShieldResponseKind.BreakRefund && before>0 && absorbed>=before;
        internal int Carry(int remaining)=>Kind==ShieldResponseKind.Carry?remaining/2:0;
        internal void Clear(){Kind=ShieldResponseKind.None;Source=null;}
        internal void CopyFrom(ShieldResponse other){Kind=other.Kind;Source=other.Source;}
    }
}
