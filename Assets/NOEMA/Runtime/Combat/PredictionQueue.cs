using System;
using System.Collections.Generic;
using System.Linq;

namespace NOEMA.Combat
{
    internal sealed class Prediction
    {
        internal readonly long Id;
        internal readonly string Source, Target;
        internal readonly int DueTurn, Damage;
        internal Prediction(long id,string source,string target,int dueTurn,int damage)
        { Id=id; Source=source; Target=target; DueTurn=dueTurn; Damage=damage; }
    }

    // NYX isolated queue primitive. Caller owns resource, heat and target checks.
    internal sealed class PredictionQueue
    {
        readonly List<Prediction> pending=new List<Prediction>();
        long nextId;
        internal Prediction Schedule(string source,string target,int currentTurn,int delay,int damage)
        {
            if(string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target) ||
                currentTurn<0 || delay<1 || damage<0) throw new ArgumentException("Invalid prediction");
            var due=checked(currentTurn+delay);
            var entry=new Prediction(checked(++nextId),source,target,due,damage);
            pending.Add(entry);
            return entry;
        }
        internal Prediction[] Snapshot()=>pending.OrderBy(p=>p.DueTurn).ThenBy(p=>p.Id).ToArray();
        internal Prediction[] TakeDue(int turn)
        {
            var due=Snapshot().Where(p=>p.DueTurn<=turn).ToArray();
            foreach(var p in due) pending.Remove(p);
            return due;
        }
    }
}
