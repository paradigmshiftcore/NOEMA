using System;
namespace NOEMA.Combat
{
    // Snapshot for a future atomic save transaction. No live inventory writes.
    [Serializable] internal sealed class ProceduralRewrite
    {
        public ProceduralModInstance original, candidate;
        public int remainingData, cost;
        public bool resolved;
        internal static ProceduralRewrite Begin(ProceduralModInstance source,int index,string owner,int data)
        {
            if(ProceduralModValidator.Validate(source)!="" || string.IsNullOrEmpty(owner) || source.ownerId!=owner || source.attempts==int.MaxValue)return null;
            int cost=ProceduralModRules.RewriteCost(source.rarity,source.attempts);
            if(data<cost)return null;
            uint seed=unchecked(source.seed ^ ((uint)source.attempts+1u)*0x9E3779B9u);
            var next=ProceduralModGenerator.Choose(source,index,true,new ProceduralRandom(seed));
            if(next==null)return null;
            var old=source.Copy();old.attempts++;next.attempts=old.attempts;
            return new ProceduralRewrite{original=old,candidate=next,cost=cost,remainingData=data-cost};
        }
        internal ProceduralModInstance Resolve(bool accept)
        {
            if(resolved || ProceduralModValidator.Validate(original)!="" || ProceduralModValidator.Validate(candidate)!="")return null;
            if(original.id!=candidate.id || original.ownerId!=candidate.ownerId || original.coreId!=candidate.coreId || original.rarity!=candidate.rarity)return null;
            resolved=true;return (accept?candidate:original).Copy();
        }
    }
}
