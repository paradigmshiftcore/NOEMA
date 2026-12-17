using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    // Preview uses baseline frame hardware, not the current expedition's upgrades.
    internal static class PresetCompiler
    {
        internal static Loadout Baseline(PlayerProfile profile,BuildPreset preset)
        {
            var frame=profile.frames.Find(f=>f.id==preset.frameId);
            int slot=frame?.definitionId=="REI-07"?0:frame?.definitionId=="AEGIS-01"?1:-1;
            return slot<0?null:new Loadout(slot,new List<Chip>());
        }
        internal static ProceduralLoadoutSnapshot State(PlayerProfile profile,BuildPreset preset,Loadout baseline)
        {
            var ai=profile.ais.Find(a=>a.id==preset.aiId);
            if(ai==null || baseline==null)return null;
            // Detached projection for legacy compiler ownership checks only.
            var inventory=ai.inventory.Select(m=>{var copy=m.Copy();copy.ownerId=baseline.AiId;return copy;}).ToArray();
            return new ProceduralLoadoutSnapshot{aiCapacity=ai.Capacity,inventory=inventory,mounts=preset.mounts.Select(m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId}).ToArray()};
        }
        internal static string Validate(PlayerProfile profile,BuildPreset preset)
        {
            var baseline=Baseline(profile,preset);
            if(baseline==null)return "机体尚未开放";
            return ProceduralLoadout.Validate(baseline,State(profile,preset,baseline),true);
        }
        internal static string TryMount(PlayerProfile profile,string presetId,string modId,int cardId)
        {
            var preset=profile.presets.Find(p=>p.id==presetId);
            if(preset==null)return "构筑不存在";
            var ai=profile.ais.Find(a=>a.id==preset.aiId);
            if(ai==null || !ai.inventory.Any(m=>m.id==modId))return "MOD 不属于此 AI";
            if(cardId < -1 || cardId>=8)return "指令不存在";
            // A physical MOD can be referenced by alternative presets, but only
            // once within each preset. Moving it requires explicit unmounting.
            var existing=preset.mounts.Find(m=>m.instanceId==modId);
            if(cardId>=0 && existing!=null)
                return existing.cardId==cardId?"MOD 已搭载在此指令":"请先从原指令卸载 MOD";
            if(cardId==-1 && existing==null)return "MOD 尚未搭载";
            preset.mounts.RemoveAll(m=>m.instanceId==modId);
            if(cardId==-1)return "";
            preset.mounts.Add(new ProceduralMount{instanceId=modId,cardId=cardId});
            return Validate(profile,preset);
        }
    }
}
