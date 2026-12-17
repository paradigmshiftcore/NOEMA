using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal sealed class DelayedMechanismQueue
    {
        internal sealed class Payload
        {
            internal int Owner, Due, Damage, Resource, Shield, Repair;
            internal string Source;
        }
        readonly List<Payload> pending=new List<Payload>();
        internal bool HasRoom=>pending.Count<8;
        internal bool Add(int owner,int due,int damage,string source)
        {
            if(!HasRoom || owner<0 || owner>1 || damage<=0)return false;
            pending.Add(new Payload{Owner=owner,Due=due,Damage=damage,Source=source});return true;
        }
        internal bool AddResource(int owner,int due,int amount,string source)
        {
            if(!HasRoom || owner<0 || owner>1 || amount<=0)return false;
            pending.Add(new Payload{Owner=owner,Due=due,Resource=amount,Source=source});return true;
        }
        internal bool AddShield(int owner,int due,int amount,string source)
        {
            if(!HasRoom || owner<0 || owner>1 || amount<=0)return false;
            pending.Add(new Payload{Owner=owner,Due=due,Shield=amount,Source=source});return true;
        }
        internal bool AddRepair(int owner,int due,int amount,string source)
        {
            if(!HasRoom || owner<0 || owner>1 || amount<=0)return false;
            pending.Add(new Payload{Owner=owner,Due=due,Repair=amount,Source=source});return true;
        }
        internal Payload[] TakeDue(int turn)
        {
            var due=pending.FindAll(p=>p.Due<=turn).ToArray();
            pending.RemoveAll(p=>p.Due<=turn);return due;
        }
    }
}
