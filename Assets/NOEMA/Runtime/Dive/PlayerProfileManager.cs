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
        internal sealed class DiscardImpact
        {
            internal string PresetId,PresetName,FrameId;
            internal NOEMA.Combat.Card Before,After;
            internal int BeforeSlots,AfterSlots;
        }
        // Read-only preview of every affected card across all saved builds.
        internal bool PreviewDiscard(string aiId,string[] discardIds,out System.Collections.Generic.List<DiscardImpact> impacts)
        {
            impacts=new System.Collections.Generic.List<DiscardImpact>();
            var profile=Snapshot();
            var ai=profile?.ais.Find(a=>a.id==aiId);
            if(ai==null || discardIds==null){Error="无效库存";return false;}
            var ids=new System.Collections.Generic.HashSet<string>(discardIds);
            if(System.Linq.Enumerable.Any(ids,id=>!ai.inventory.Exists(m=>m.id==id)))
            {Error="无效抛弃对象";return false;}
            var after=JsonUtility.FromJson<PlayerProfile>(JsonUtility.ToJson(profile));
            after.ais.Find(a=>a.id==aiId).inventory.RemoveAll(m=>ids.Contains(m.id));
            foreach(var preset in profile.presets)
            {
                if(preset.aiId!=aiId || !preset.mounts.Exists(m=>ids.Contains(m.instanceId)))continue;
                var next=after.presets.Find(p=>p.id==preset.id);
                next.mounts.RemoveAll(m=>ids.Contains(m.instanceId));
                var baseline=PresetCompiler.Baseline(profile,preset);
                if(baseline==null){Error="无法预览未开放机体";impacts.Clear();return false;}
                var beforeState=PresetCompiler.State(profile,preset,baseline);
                var afterState=PresetCompiler.State(after,next,baseline);
                var before=NOEMA.Combat.ProceduralLoadout.CompileDeck(baseline,beforeState,out var reason,true);
                var deck=NOEMA.Combat.ProceduralLoadout.CompileDeck(baseline,afterState,out var nextReason,true);
                if(before==null || deck==null){Error=before==null?reason:nextReason;impacts.Clear();return false;}
                var affected=new System.Collections.Generic.HashSet<int>();
                foreach(var mount in preset.mounts)if(ids.Contains(mount.instanceId))affected.Add(mount.cardId);
                foreach(var id in affected)
                {
                    var oldCard=before.Find(c=>c.Id==id);var newCard=deck.Find(c=>c.Id==id);
                    if(oldCard==null || newCard==null){Error="无法预览受影响指令";impacts.Clear();return false;}
                    impacts.Add(new DiscardImpact{PresetId=preset.id,PresetName=preset.name,FrameId=preset.frameId,
                        Before=oldCard,After=newCard,BeforeSlots=preset.mounts.FindAll(m=>m.cardId==id).Count,
                        AfterSlots=next.mounts.FindAll(m=>m.cardId==id).Count});
                }
            }
            Error="";return true;
        }
        // Pure capacity quote for reward selection and overflow UI.
        internal bool PreviewCollection(string aiId,NOEMA.Combat.ProceduralModInstance reward,string[] discardIds,out long projected,out int capacity)
        {
            projected=0;capacity=0;
            var p=Snapshot();var ai=p?.ais.Find(a=>a.id==aiId);
            if(ai==null || discardIds==null || reward==null ||
               NOEMA.Combat.ProceduralModValidator.Validate(reward)!="" || !string.IsNullOrEmpty(reward.ownerId))
            {Error="无效奖励或库存";return false;}
            var ids=new System.Collections.Generic.HashSet<string>(discardIds);
            if(ids.Count!=discardIds.Length || System.Linq.Enumerable.Any(ids,id=>!ai.inventory.Exists(m=>m.id==id)) ||
               p.ais.Exists(a=>a.inventory.Exists(m=>m.id==reward.id)))
            {Error="无效抛弃对象或重复奖励";return false;}
            capacity=ai.Capacity;projected=reward.gb;
            foreach(var m in ai.inventory)if(!ids.Contains(m.id))projected+=m.gb;
            Error="";return true;
        }
        // Reward receipt survives later discard; retry after journal write failure is safe.
        internal bool CollectDiveReward(string aiId,NOEMA.Combat.ProceduralModInstance reward,string[] discardIds)
        {
            if(reward==null || discardIds==null || NOEMA.Combat.ProceduralModValidator.Validate(reward)!="" || !string.IsNullOrEmpty(reward.ownerId))
            {Error="无效奖励";return false;}
            string receipt=aiId+"|"+reward.id;
            return Edit(p=>{
                if(p.collectedRewards==null)p.collectedRewards=new System.Collections.Generic.List<string>();
                if(p.collectedRewards.Contains(receipt))return null;
                var ai=p.ais.Find(a=>a.id==aiId);
                var ids=new System.Collections.Generic.HashSet<string>(discardIds);
                if(ai==null || ids.Count!=discardIds.Length || System.Linq.Enumerable.Any(ids,id=>!ai.inventory.Exists(m=>m.id==id)) ||
                   p.ais.Exists(a=>a.inventory.Exists(m=>m.id==reward.id)) ||
                   p.collectedRewards.Exists(x=>x.EndsWith("|"+reward.id,System.StringComparison.Ordinal)))return "奖励或库存无效";
                ai.inventory.RemoveAll(m=>ids.Contains(m.id));
                foreach(var preset in p.presets)if(preset.aiId==aiId)preset.mounts.RemoveAll(m=>ids.Contains(m.instanceId));
                var copy=reward.Copy();copy.ownerId=aiId;ai.inventory.Add(copy);
                p.collectedRewards.Add(receipt);
                return p.Validate(out var reason)?null:reason;
            },false);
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
