using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    [Serializable] internal sealed class OwnedFrame
    {
        public string id, definitionId;
    }
    [Serializable] internal sealed class OwnedAI
    {
        public string id, definitionId;
    }
    [Serializable] internal sealed class ProfileBinding
    {
        public string frameId, aiId;
    }
    [Serializable] internal sealed class PlayerProfile
    {
        public int version=1;
        public List<OwnedFrame> frames=new List<OwnedFrame>();
        public List<OwnedAI> ais=new List<OwnedAI>();
        public List<ProfileBinding> bindings=new List<ProfileBinding>();

        internal static PlayerProfile CreateDefault()
        {
            var p=new PlayerProfile();
            for(int i=0;i<2;i++)
            {
                var b=AiCatalog.LegacyBinding(i);
                p.frames.Add(new OwnedFrame{id=b.Frame.Id,definitionId=b.Frame.Id});
                p.ais.Add(new OwnedAI{id=b.Ai.Id,definitionId=b.Ai.Id});
                p.bindings.Add(new ProfileBinding{frameId=b.Frame.Id,aiId=b.Ai.Id});
            }
            return p;
        }

        internal bool Validate(out string reason)
        {
            reason="";
            if(version!=1 || frames==null || ais==null || bindings==null)
            {reason="Unsupported profile schema";return false;}
            if(frames.Any(f=>f==null || string.IsNullOrWhiteSpace(f.id) || FrameCatalog.Find(f.definitionId)==null) ||
                ais.Any(a=>a==null || string.IsNullOrWhiteSpace(a.id) || AiCatalog.Find(a.definitionId)==null))
            {reason="Invalid owned asset";return false;}
            if(frames.Select(f=>f.id).Distinct().Count()!=frames.Count ||
                ais.Select(a=>a.id).Distinct().Count()!=ais.Count)
            {reason="Duplicate asset identity";return false;}
            if(bindings.Any(b=>b==null || !frames.Any(f=>f.id==b.frameId) || !ais.Any(a=>a.id==b.aiId)))
            {reason="Unknown binding asset";return false;}
            if(bindings.Select(b=>b.frameId).Distinct().Count()!=bindings.Count ||
                bindings.Select(b=>b.aiId).Distinct().Count()!=bindings.Count)
            {reason="Duplicate binding";return false;}
            return true;
        }

        // Detached profile editing only. Combat still uses the legacy journal.
        internal bool TryBind(string frameId,string aiId,out string reason)
        {
            if(!Validate(out reason))return false;
            var frame=frames.Find(f=>f.id==frameId);
            if(frame==null || !ais.Any(a=>a.id==aiId))
            {reason="Unknown owned asset";return false;}
            if(!FrameCatalog.Find(frame.definitionId).DemoPlayable)
            {reason="Frame is not playable";return false;}
            if(bindings.Any(b=>b.aiId==aiId && b.frameId!=frameId))
            {reason="AI already bound to another frame";return false;}
            var current=bindings.Find(b=>b.frameId==frameId);
            if(current!=null && current.aiId==aiId)
            {reason="Already bound";return false;}
            if(current!=null)current.aiId=aiId;
            else bindings.Add(new ProfileBinding{frameId=frameId,aiId=aiId});
            return true;
        }
        internal bool TryUnbind(string frameId)
        {
            if(!Validate(out _))return false;
            return bindings.RemoveAll(b=>b.frameId==frameId)==1;
        }
    }
}
