using System;

namespace NOEMA.Combat
{
    [Flags]
    internal enum InfectionCombination { None=0, Erosion=1, Replication=2, Obstruction=4 }
    // Tracks stacks only. Damage, propagation and consumption remain explicit caller policies.
    internal sealed class InfectionState
    {
        internal int Erosion {get;private set;}
        internal int Replication {get;private set;}
        internal int Obstruction {get;private set;}
        internal InfectionCombination Combination=>
            (Erosion>0?InfectionCombination.Erosion:InfectionCombination.None) |
            (Replication>0?InfectionCombination.Replication:InfectionCombination.None) |
            (Obstruction>0?InfectionCombination.Obstruction:InfectionCombination.None);
        internal void Add(int erosion,int replication,int obstruction)
        {
            if(erosion<0 || replication<0 || obstruction<0) throw new ArgumentOutOfRangeException();
            int e=checked(Erosion+erosion), r=checked(Replication+replication), o=checked(Obstruction+obstruction);
            Erosion=e; Replication=r; Obstruction=o;
        }
        internal bool TryConsume(int erosion,int replication,int obstruction)
        {
            if(erosion<0 || replication<0 || obstruction<0 ||
                erosion>Erosion || replication>Replication || obstruction>Obstruction) return false;
            Erosion-=erosion; Replication-=replication; Obstruction-=obstruction;
            return true;
        }
    }
}
