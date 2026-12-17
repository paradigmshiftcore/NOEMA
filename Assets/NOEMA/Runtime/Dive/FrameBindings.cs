using System;
using System.Collections.Generic;
using System.Linq;

namespace NOEMA.Dive
{
    internal sealed class FrameBindings
    {
        readonly HashSet<string> ais, frames;
        readonly Dictionary<string,string> bindings=new Dictionary<string,string>(StringComparer.Ordinal);
        internal FrameBindings(IEnumerable<string> aiIds,IEnumerable<string> frameIds)
        {
            ais=ValidateIds(aiIds);
            frames=ValidateIds(frameIds);
        }

        static HashSet<string> ValidateIds(IEnumerable<string> ids)
        {
            if(ids==null) throw new ArgumentNullException(nameof(ids));
            var result=new HashSet<string>(StringComparer.Ordinal);
            foreach(var id in ids)
                if(string.IsNullOrWhiteSpace(id) || !result.Add(id))
                    throw new ArgumentException("Invalid or duplicate identity");
            return result;
        }

        internal string FrameOf(string aiId)=>aiId!=null && bindings.TryGetValue(aiId,out var frame)?frame:null;
        internal string AiOf(string frameId)=>bindings.FirstOrDefault(p=>p.Value==frameId).Key;

        // Reject occupied frames rather than silently evict another AI.
        // The caller supplies the existing expedition lock and compatibility validation.
        internal bool TryBind(string aiId,string frameId,bool locked,Func<string,string,bool> compatible)
        {
            if(locked || !ais.Contains(aiId) || !frames.Contains(frameId) || compatible==null) return false;
            var owner=AiOf(frameId);
            if(owner!=null && owner!=aiId) return false;
            if(FrameOf(aiId)==frameId || !compatible(aiId,frameId)) return false;
            bindings[aiId]=frameId;
            return true;
        }

        internal bool TryUnbind(string aiId,bool locked)=>!locked && aiId!=null && bindings.Remove(aiId);

        internal KeyValuePair<string,string>[] Snapshot()=>bindings.OrderBy(p=>p.Key,StringComparer.Ordinal).ToArray();
    }
}
