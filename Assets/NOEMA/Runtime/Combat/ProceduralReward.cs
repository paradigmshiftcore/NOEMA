using System;
using System.Linq;
namespace NOEMA.Combat
{
    internal static class ProceduralReward
    {
        internal static ProceduralModInstance Offer(string runId,int rewardIndex,uint seed)
        {
            if(string.IsNullOrWhiteSpace(runId)||rewardIndex<0)return null;
            return ProceduralModGenerator.Generate(runId+":procedural:"+rewardIndex,unchecked(seed ^ ((uint)rewardIndex+1)*0x9E3779B9u),true);
        }
        internal static ProceduralLoadoutSnapshot Archive(Loadout build,ProceduralLoadoutSnapshot state,ProceduralModInstance offer,out string error)
        {
            error=ProceduralLoadout.Validate(build,state);if(error!="")return null;
            if(ProceduralModValidator.Validate(offer)!="" || !string.IsNullOrEmpty(offer.ownerId)){error="奖励无效";return null;}
            var item=offer.Copy();item.ownerId=build.AiId;
            var next=new ProceduralLoadoutSnapshot{inventory=state.inventory.Select(m=>m.Copy()).Concat(new[]{item}).ToArray(),mounts=Array.ConvertAll(state.mounts,m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId})};
            error=ProceduralLoadout.Validate(build,next);return error==""?next:null;
        }
    }
}
