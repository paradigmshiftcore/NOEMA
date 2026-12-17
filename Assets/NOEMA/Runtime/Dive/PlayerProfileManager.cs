using System;
using UnityEngine;

namespace NOEMA.Dive
{
    // Owns a detached home profile. Never changes an expedition journal.
    internal sealed class PlayerProfileManager
    {
        PlayerProfile current;
        internal string Error {get;private set;}
        internal bool Ready=>current!=null;
        internal bool Load()
        {
            if(current!=null)return true;
            if(!ProfileSave.TryLoad(out var loaded,out var reason))
            {Error=reason;return false;}
            current=loaded;Error="";return true;
        }
        internal PlayerProfile Snapshot()
        {
            return Load()?JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(current)):null;
        }
        internal bool Bind(string frameId,string aiId,bool expeditionLocked)
        {
            return Edit(p=>p.TryBind(frameId,aiId,out var reason)?null:reason,expeditionLocked);
        }
        internal bool Unbind(string frameId,bool expeditionLocked)
        {
            return Edit(p=>p.TryUnbind(frameId)?null:"No binding to remove",expeditionLocked);
        }
        internal bool CreatePreset(string aiId,string frameId,string name,bool expeditionLocked)
        {
            return Edit(p=>p.TryCreatePreset(aiId,frameId,name,out var reason)?null:reason,expeditionLocked);
        }
        internal bool MountPreset(string presetId,string modId,int cardId,bool expeditionLocked)
        {
            return Edit(p=>{var error=PresetCompiler.TryMount(p,presetId,modId,cardId);return error==""?null:error;},expeditionLocked);
        }
        internal bool Transfer(string aiId,string frameId,string presetId,bool expeditionLocked)
        {
            return Edit(p=>p.TryTransfer(aiId,frameId,presetId,out var reason)?null:reason,expeditionLocked);
        }
        internal bool CaptureDeployment(out ProfileDeployment deployment)
        {
            bool ok=ProfileDeployment.TryCapture(Snapshot(),out deployment,out var reason);
            Error=reason;return ok;
        }
        // Explicit import from a completed legacy run. Existing instances are never overwritten.
        internal bool ImportLegacyInventory(string aiId,NOEMA.Combat.ProceduralLoadoutSnapshot source,bool expeditionLocked)
        {
            return Edit(p=>{
                var ai=p.ais.Find(a=>a.id==aiId);
                if(ai==null || source==null || source.version!=1 || source.inventory==null)return "无效的迁移来源";
                var sourceIds=new System.Collections.Generic.HashSet<string>();
                foreach(var mod in source.inventory)
                {
                    if(mod==null || NOEMA.Combat.ProceduralModValidator.Validate(mod)!="" || !sourceIds.Add(mod.id) || mod.ownerId!=ai.definitionId)
                        return "旧库存实例或归属无效";
                    foreach(var other in p.ais)
                    {
                        if(other.id!=aiId && other.inventory.Exists(m=>m.id==mod.id))return "MOD 已属于其他 AI";
                    }
                    if(ai.inventory.Exists(m=>m.id==mod.id))continue;
                    var copy=mod.Copy();copy.ownerId=ai.id;ai.inventory.Add(copy);
                }
                return null;
            },expeditionLocked);
        }
        internal bool SavePresetMounts(string presetId,NOEMA.Combat.ProceduralMount[] mounts,bool expeditionLocked)
        {
            return Edit(p=>{
                var preset=p.presets.Find(x=>x.id==presetId);
                if(preset==null || mounts==null)return "构筑不存在";
                var next=new System.Collections.Generic.List<NOEMA.Combat.ProceduralMount>();
                foreach(var m in mounts)
                {
                    if(m==null)return "无效搭载";
                    next.Add(new NOEMA.Combat.ProceduralMount{instanceId=m.instanceId,cardId=m.cardId});
                }
                preset.mounts=next;
                if(!p.Validate(out var reason))return reason;
                var error=PresetCompiler.Validate(p,preset);
                return error==""?null:error;
            },expeditionLocked);
        }
        // Atomic inventory exchange: no reward is equipped automatically.
        internal bool ExchangeInventory(string aiId,NOEMA.Combat.ProceduralModInstance reward,string[] discardIds,bool expeditionLocked)
        {
            return Edit(p=>{
                var ai=p.ais.Find(a=>a.id==aiId);
                if(ai==null || discardIds==null)return "无效库存";
                var discard=new System.Collections.Generic.HashSet<string>(discardIds);
                if(discard.Count!=discardIds.Length || System.Linq.Enumerable.Any(discard,id=>!ai.inventory.Exists(m=>m.id==id)))return "无效抛弃对象";
                if(reward!=null)
                {
                    if(NOEMA.Combat.ProceduralModValidator.Validate(reward)!="" || !string.IsNullOrEmpty(reward.ownerId) ||
                       p.ais.Exists(a=>a.inventory.Exists(m=>m.id==reward.id)))return "奖励实例无效或已收纳";
                }
                ai.inventory.RemoveAll(m=>discard.Contains(m.id));
                foreach(var preset in p.presets)
                    if(preset.aiId==aiId)preset.mounts.RemoveAll(m=>discard.Contains(m.instanceId));
                if(reward!=null){var copy=reward.Copy();copy.ownerId=aiId;ai.inventory.Add(copy);}
                return p.Validate(out var reason)?null:reason;
            },expeditionLocked);
        }
        bool Edit(Func<PlayerProfile,string> change,bool expeditionLocked)
        {
            if(expeditionLocked){Error="An unfinished expedition locks profile editing";return false;}
            var candidate=Snapshot();
            if(candidate==null)return false;
            var failure=change(candidate);
            if(failure!=null){Error=failure;return false;}
            if(!ProfileSave.TrySave(candidate,out var reason)){Error=reason;return false;}
            current=candidate;Error="";return true;
        }
    }
}
