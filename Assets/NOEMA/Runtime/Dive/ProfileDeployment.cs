using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    [Serializable] internal sealed class DeploymentSlot
    {
        public string aiId, frameId, presetId;
        public int legacySlot;
        public ProceduralLoadoutSnapshot loadout;
    }
    [Serializable] internal sealed class ProfileDeployment
    {
        public int version=1;
        public DeploymentSlot[] slots=Array.Empty<DeploymentSlot>();

        // Capture detached configuration before starting a run. No profile mutation.
        internal static bool TryCapture(PlayerProfile profile,out ProfileDeployment deployment,out string reason)
        {
            deployment=null;reason="玩家档案不存在";
            if(profile==null || !profile.Validate(out reason))return false;
            var result=new List<DeploymentSlot>();
            foreach(var binding in profile.bindings)
            {
                var preset=profile.presets.Find(p=>p.id==binding.presetId && p.aiId==binding.aiId && p.frameId==binding.frameId);
                if(preset==null){reason="请选择生效构筑："+binding.aiId;return false;}
                var baseline=PresetCompiler.Baseline(profile,preset);
                if(baseline==null){reason="机体尚未开放";return false;}
                var state=PresetCompiler.State(profile,preset,baseline);
                reason=ProceduralLoadout.Validate(baseline,state,true);
                if(reason!="")return false;
                int slot=baseline.FrameId=="REI-07"?0:baseline.FrameId=="AEGIS-01"?1:-1;
                if(slot<0 || result.Any(s=>s.legacySlot==slot)){reason="战斗机体槽位冲突";return false;}
                result.Add(new DeploymentSlot{aiId=binding.aiId,frameId=binding.frameId,presetId=preset.id,legacySlot=slot,loadout=state});
            }
            if(result.Count!=2){reason="当前深潜需要两台已配置机体";return false;}
            deployment=new ProfileDeployment{slots=result.OrderBy(s=>s.legacySlot).ToArray()};
            reason="";return true;
        }

        internal bool TryCompile(Loadout[] builds,out List<Card>[] decks,out string reason)
        {
            decks=null;reason="出战快照无效";
            if(version!=1 || slots==null || slots.Length!=2 || builds==null || builds.Length!=2)return false;
            var result=new List<Card>[2];
            var ids=new HashSet<string>();
            var owners=new HashSet<string>();
            foreach(var slot in slots)
            {
                if(slot==null || slot.legacySlot<0 || slot.legacySlot>=2 || result[slot.legacySlot]!=null ||
                    string.IsNullOrEmpty(slot.aiId) || !owners.Add(slot.aiId) || slot.loadout?.inventory==null)return false;
                foreach(var mod in slot.loadout.inventory)
                    if(mod==null || !ids.Add(mod.id))return false;
                result[slot.legacySlot]=ProceduralLoadout.CompileDeck(builds[slot.legacySlot],slot.loadout,out reason,true);
                if(result[slot.legacySlot]==null)return false;
            }
            decks=result;reason="";return true;
        }
    }
}
