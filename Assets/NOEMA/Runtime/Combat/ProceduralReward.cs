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
        internal static ProceduralModInstance CompatibleOffer(string runId,int rewardIndex,uint seed,System.Collections.Generic.List<Card> cards)
        {
            if(string.IsNullOrWhiteSpace(runId)||rewardIndex<0||cards==null||cards.Count==0)return null;
            uint local=unchecked(seed ^ ((uint)rewardIndex+1)*0x9E3779B9u);
            var rng=new ProceduralRandom(local);
            int start=rng.Next(cards.Count);
            // Prefer a mechanism core when compatible with the rolled budget; fall back to ordinary cores.
            for(int pass=0;pass<2;pass++)
            for(int i=0;i<cards.Count;i++)
            {
                var item=ProceduralModGenerator.Generate(runId+":procedural:"+rewardIndex,unchecked(local+(uint)i*7919u),false,cards[(start+i)%cards.Count],pass==0);
                if(item!=null)return item;
            }
            return null;
        }
        internal static ProceduralLoadoutSnapshot Archive(Loadout build,ProceduralLoadoutSnapshot state,ProceduralModInstance offer,out string error,bool allowAdapters=false)
        {
            error=ProceduralLoadout.Validate(build,state,allowAdapters);if(error!="")return null;
            if(ProceduralModValidator.Validate(offer)!="" || !string.IsNullOrEmpty(offer.ownerId)){error="奖励无效";return null;}
            var item=offer.Copy();item.ownerId=build.AiId;
            var next=new ProceduralLoadoutSnapshot{aiCapacity=state.aiCapacity,inventory=state.inventory.Select(m=>m.Copy()).Concat(new[]{item}).ToArray(),mounts=Array.ConvertAll(state.mounts,m=>new ProceduralMount{instanceId=m.instanceId,cardId=m.cardId})};
            error=ProceduralLoadout.Validate(build,next,allowAdapters);return error==""?next:null;
        }
    }
}
