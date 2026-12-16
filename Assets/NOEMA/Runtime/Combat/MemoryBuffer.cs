using System;
using System.Collections.Generic;

namespace NOEMA.Combat
{
    internal sealed class MemoryEffect
    {
        internal readonly string Source, Operation, Target;
        internal readonly int Amount;
        internal MemoryEffect(string source,string operation,string target,int amount)
        { Source=source; Operation=operation; Target=target; Amount=amount; }
    }
    // Only explicitly approved effects enter the buffer; no card or MOD ownership is copied.
    internal sealed class MemoryBuffer
    {
        readonly List<MemoryEffect> entries=new List<MemoryEffect>();
        readonly int capacity;
        internal MemoryBuffer(int capacity)
        {
            if(capacity<1) throw new ArgumentOutOfRangeException(nameof(capacity));
            this.capacity=capacity;
        }
        internal bool TryRecord(MemoryEffect effect,Func<MemoryEffect,bool> replayable)
        {
            if(effect==null || replayable==null || entries.Count>=capacity ||
                string.IsNullOrWhiteSpace(effect.Source) || string.IsNullOrWhiteSpace(effect.Operation) ||
                !replayable(effect)) return false;
            entries.Add(effect);
            return true;
        }
        internal MemoryEffect[] Snapshot()=>entries.ToArray();
        internal bool TryTake(int index,out MemoryEffect effect)
        {
            effect=null;
            if(index<0 || index>=entries.Count) return false;
            effect=entries[index];
            entries.RemoveAt(index);
            return true;
        }
    }
}
