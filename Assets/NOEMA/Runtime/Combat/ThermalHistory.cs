using System;
using System.Collections.Generic;

namespace NOEMA.Combat
{
    // VERA diagnostic history; the battle owns actual temperature and lock state.
    internal sealed class ThermalHistory
    {
        internal readonly struct Sample
        {
            internal readonly int Turn, Before, After;
            internal Sample(int turn,int before,int after)
            { Turn=turn; Before=before; After=after; }
        }
        readonly List<Sample> samples=new List<Sample>();
        readonly int capacity;
        internal ThermalHistory(int capacity)
        {
            if(capacity<1) throw new ArgumentOutOfRangeException(nameof(capacity));
            this.capacity=capacity;
        }
        internal void Record(int turn,int before,int after)
        {
            if(turn<0 || before<0 || after<0 ||
                (samples.Count>0 && turn<samples[samples.Count-1].Turn)) throw new ArgumentException("Invalid thermal sample");
            if(samples.Count==capacity) samples.RemoveAt(0);
            samples.Add(new Sample(turn,before,after));
        }
        internal Sample[] Snapshot()=>samples.ToArray();
        internal static bool AtLimit(int temperature,int frameLimit)
        {
            if(temperature<0 || frameLimit<=0) throw new ArgumentOutOfRangeException();
            return temperature>=frameLimit;
        }
    }
}
