using System;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    [Serializable]
    internal sealed class RegionRuleRecord
    {
        public Mod type;
        public string region;
        public int minimumDepth;
    }

    [Serializable]
    internal sealed class RegionRunPolicy
    {
        public string regionId;
        public RegionRuleRecord[] rules;

        internal static RegionRunPolicy Capture(RegionRewardDefinition definition)
        {
            return new RegionRunPolicy{
                regionId=definition.RegionId,
                rules=definition.Snapshot().Select(r=>new RegionRuleRecord{
                    type=r.Type,region=r.Region,minimumDepth=r.MinimumDepth}).ToArray()
            };
        }

        internal RewardRule[] Snapshot()
        {
            if(string.IsNullOrWhiteSpace(regionId) || regionId=="*" || rules==null)
                throw new InvalidOperationException("Invalid region policy");
            return rules.Select(r=>{
                if(r==null || (r.region!="*" && r.region!=regionId))
                    throw new InvalidOperationException("Invalid regional rule");
                return new RewardRule(r.type,r.region,r.minimumDepth);
            }).ToArray();
        }

        // Conservative test policy: three types permitted by every current Loadout profile.
        // Later depth gates only add types, so profile edits cannot exhaust the pool.
        internal void Validate()
        {
            var issues=RewardService.Validate(Snapshot(),regionId,0,
                new[]{Mod.Boost,Mod.Cool,Mod.Regen});
            if(issues.Count>0) throw new InvalidOperationException(string.Join("; ",issues));
        }
    }
}
