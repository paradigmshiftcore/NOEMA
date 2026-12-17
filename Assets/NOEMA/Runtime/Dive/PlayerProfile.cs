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
        public int storageRank;
        internal int Capacity=>48+8*storageRank;
        internal long Storage=>inventory.Sum(m=>(long)m.gb);
        public List<ProceduralModInstance> inventory=new List<ProceduralModInstance>();
    }
    [Serializable] internal sealed class BuildPreset
    {
        public string id, name, aiId, frameId;
        public List<ProceduralMount> mounts=new List<ProceduralMount>();
    }
    [Serializable] internal sealed class ProfileBinding
    {
        public string frameId, aiId, presetId;
    }
    [Serializable] internal sealed class PlayerProfile
    {
        public int version=1;
        public List<OwnedFrame> frames=new List<OwnedFrame>();
        public List<OwnedAI> ais=new List<OwnedAI>();
        public List<ProfileBinding> bindings=new List<ProfileBinding>();

        public List<string> collectedRewards=new List<string>();
        public List<BuildPreset> presets=new List<BuildPreset>();

        internal static PlayerProfile CreateDefault()
        {
            var p=new PlayerProfile();
            for(int i=0;i<2;i++)
            {
                var b=AiCatalog.LegacyBinding(i);
                p.frames.Add(new OwnedFrame{id=b.Frame.Id,definitionId=b.Frame.Id});
                p.ais.Add(new OwnedAI{id=b.Ai.Id,definitionId=b.Ai.Id});
                var preset=new BuildPreset{id="default-"+b.Frame.Id,name="初始构筑",aiId=b.Ai.Id,frameId=b.Frame.Id};
                p.presets.Add(preset);
                p.bindings.Add(new ProfileBinding{frameId=b.Frame.Id,aiId=b.Ai.Id,presetId=preset.id});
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
            if(presets==null || ais.Any(a=>a.inventory==null)) {reason="Missing preset or inventory";return false;}
            var modIds=new HashSet<string>();
            foreach(var ai in ais)
                foreach(var mod in ai.inventory)
                    if(mod==null || ProceduralModValidator.Validate(mod)!="" || mod.ownerId!=ai.id || !modIds.Add(mod.id))
                    {reason="Invalid shared MOD inventory";return false;}
            if(ais.Any(a=>a.storageRank<0 || a.storageRank>3 || a.Storage>a.Capacity))
            {reason="AI 存储容量不足或等级无效";return false;}
            var presetIds=new HashSet<string>();
            foreach(var preset in presets)
            {
                if(preset==null || string.IsNullOrWhiteSpace(preset.id) || string.IsNullOrWhiteSpace(preset.name) || !presetIds.Add(preset.id) || preset.mounts==null || !frames.Any(f=>f.id==preset.frameId))
                {reason="Invalid preset";return false;}
                var ai=ais.Find(a=>a.id==preset.aiId);
                if(ai==null || preset.mounts.Any(m=>m==null || m.cardId<0 || m.cardId>=8 || !ai.inventory.Any(i=>i.id==m.instanceId)) || preset.mounts.Select(m=>m.instanceId).Distinct().Count()!=preset.mounts.Count)
                {reason="Invalid preset mount";return false;}
            }
            if(bindings.Any(b=>!string.IsNullOrEmpty(b.presetId) && !presets.Any(p=>p.id==b.presetId && p.aiId==b.aiId && p.frameId==b.frameId)))
            {reason="Invalid active preset";return false;}
            return true;
        }

        internal bool TryCreatePreset(string aiId,string frameId,string name,out string reason)
        {
            if(!Validate(out reason))return false;
            if(string.IsNullOrWhiteSpace(name) || !ais.Any(a=>a.id==aiId) || !frames.Any(f=>f.id==frameId))
            {reason="Invalid preset owner or name";return false;}
            presets.Add(new BuildPreset{id=Guid.NewGuid().ToString("N"),name=name.Trim(),aiId=aiId,frameId=frameId});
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
            if(current!=null){current.aiId=aiId;current.presetId=null;}
            else bindings.Add(new ProfileBinding{frameId=frameId,aiId=aiId});
            return true;
        }
        // Atomic reassignment: occupied target is rejected, never silently displaced.
        internal bool TryTransfer(string aiId,string frameId,string presetId,out string reason)
        {
            if(!Validate(out reason))return false;
            var frame=frames.Find(f=>f.id==frameId);
            if(frame==null || !ais.Any(a=>a.id==aiId) || !FrameCatalog.Find(frame.definitionId).DemoPlayable)
            {reason="目标机体或 AI 不可用";return false;}
            if(bindings.Any(b=>b.frameId==frameId && b.aiId!=aiId))
            {reason="目标机体已绑定其他 AI，请先解绑";return false;}
            var preset=presets.Find(p=>p.id==presetId && p.aiId==aiId && p.frameId==frameId);
            if(preset==null){reason="请选择目标机体的构筑";return false;}
            reason=PresetCompiler.Validate(this,preset);
            if(reason!="")return false;
            bindings.RemoveAll(b=>b.aiId==aiId);
            bindings.Add(new ProfileBinding{aiId=aiId,frameId=frameId,presetId=preset.id});
            return true;
        }
        internal bool TryUnbind(string frameId)
        {
            if(!Validate(out _))return false;
            return bindings.RemoveAll(b=>b.frameId==frameId)==1;
        }
    }
}
