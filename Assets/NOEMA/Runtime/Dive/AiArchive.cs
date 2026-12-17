using System;
using System.Linq;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    // Each AI has its own permanent inventory. The two records and the run journal
    // share one atomic save so a reward cannot be recorded without its settlement.
    [Serializable]
    internal sealed class ArchivedChip
    {
        public string key;
        public Mod type;
        public int level,roll,pity,optimized,compressed;
    }

    [Serializable]
    internal sealed class RegionDepthRecord
    {
        public string regionId;
        public int depth;
    }

    [Serializable]
    internal sealed class AiProfile
    {
        public string aiId;
        public int[] ranks;
        public ArchivedChip[] inventory;
        public ProceduralModInstance[] proceduralInventory;
        public RegionDepthRecord[] regionDepths;
    }

    internal sealed partial class Expedition
    {
        // Test-region records only; legacy routes have no approved region identity.
        internal int RegionBestDepth(string aiId,string region)
        {
            if(string.IsNullOrWhiteSpace(region) || !Builds.Any(b=>b.AiId==aiId)) return 0;
            var prior=Record.profiles?.FirstOrDefault(p=>p.aiId==aiId)?.regionDepths;
            int best=prior==null?0:prior.Where(d=>d.regionId==region).Select(d=>d.depth).DefaultIfEmpty(0).Max();
            return RegionId==region?Math.Max(best,Depth):best;
        }

        RegionDepthRecord[] SnapshotDepths(string aiId)
        {
            var prior=Record.profiles?.FirstOrDefault(p=>p.aiId==aiId)?.regionDepths;
            var ids=(prior??Array.Empty<RegionDepthRecord>()).Select(d=>d.regionId).ToList();
            if(RegionId!=null) ids.Add(RegionId);
            return ids.Distinct().OrderBy(id=>id,StringComparer.Ordinal)
                .Select(id=>new RegionDepthRecord{regionId=id,depth=RegionBestDepth(aiId,id)}).ToArray();
        }

        internal int FirstReward {get;private set;}
        internal string BoundAi(int frame)=>Builds[frame].AiId;

        internal AiProfile[] Snapshot()
        {
            if(!Modern) return Array.Empty<AiProfile>();
            return Builds.Select(b=>new AiProfile{
                aiId=b.AiId,
                proceduralInventory=ProceduralInventory(Array.IndexOf(Builds,b)).inventory,
                regionDepths=SnapshotDepths(b.AiId),
                ranks=Enumerable.Range(0,3).Select(b.Rank).ToArray(),
                inventory=b.Owned.Where(c=>c.Serial>=8).Select(c=>new ArchivedChip{
                    key=c.Key??Run.RunId.ToString("N")+"-"+c.Serial,
                    type=c.Type,level=c.Level,pity=c.Pity,roll=c.Roll,
                    optimized=c.Optimized,compressed=c.Compressed
                }).ToArray()
            }).ToArray();
        }

        internal static Expedition Begin(uint seed,bool branches,int lead,Expedition previous,RegionRunPolicy testRegion=null)
        {
            var e=new Expedition(seed,branches,lead);
            if(testRegion!=null) e.ConfigureTestRegion(testRegion);
            e.Record.personal=true;
            e.Record.bestDepth=previous?.BestDepth??0;
            e.Record.profiles=previous?.Snapshot();
            e.Act("prepare");
            return e;
        }

        void RestoreProfiles()
        {
            foreach(var build in Builds) build.TrialExempt=Record.personal;
            var proceduralIds=new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            var profileIds=new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            if(Record.profiles!=null)
            foreach(var profile in Record.profiles)
            {
                if(profile==null || !profileIds.Add(profile.aiId) || profile.ranks==null || profile.ranks.Length!=3 || profile.inventory==null || profile.ranks.Any(r=>r<0 || r>3)) throw new InvalidOperationException("Invalid AI profile");
                int owner=Array.FindIndex(Builds,b=>b.AiId==profile.aiId);
                if(owner<0) throw new InvalidOperationException("Unknown AI");
                var build=Builds[owner];
                if(profile.regionDepths!=null && (profile.regionDepths.Any(d=>d==null || string.IsNullOrWhiteSpace(d.regionId) || d.depth<0) ||
                    profile.regionDepths.Select(d=>d.regionId).Distinct().Count()!=profile.regionDepths.Length))
                    throw new InvalidOperationException("Invalid AI region depth records");
                for(int i=0;i<3;i++)
                    for(int n=0;n<profile.ranks[i];n++)
                        if(!build.Train(i)) throw new InvalidOperationException("Invalid AI rank");
                foreach(var item in profile.inventory)
                {
                    if(item==null || string.IsNullOrEmpty(item.key) || Chips.Any(c=>c.Key==item.key))
                        throw new InvalidOperationException("Duplicate MOD");
                    Chips.Add(new Chip(item.type){Serial=Chips.Count,Owner=owner,Stored=true,
                        Key=item.key,Level=item.level,Roll=item.roll,Pity=item.pity,
                        Optimized=item.optimized,Compressed=item.compressed});
                }

                if(profile.proceduralInventory!=null)
                {
                    var state=new ProceduralLoadoutSnapshot{inventory=profile.proceduralInventory};
                    if(ProceduralLoadout.Validate(build,state)!="") throw new InvalidOperationException("Invalid procedural inventory");
                    if(state.inventory.Any(m=>!proceduralIds.Add(m.id))) throw new InvalidOperationException("Duplicate procedural identity across AI profiles");
                    procedural[owner]=new ProceduralLoadoutSnapshot{inventory=Array.ConvertAll(state.inventory,m=>m.Copy())};
                }
            }
            FirstReward=Chips.Count;
        }

        internal string ArchiveBlock(int offer,int frame)
        {
            if(!Modern || offer<0 || offer>=Offers.Count || frame<0 || frame>=Builds.Length) return "无效目标";
            var b=Builds[frame];
            return b.Storage+procedural[frame].inventory.Sum(m=>m.gb)+Offers[offer].GB>b.Capacity?"容量不足":"";
        }

        bool ClaimForAi(string cmd)
        {
            var parts=cmd.Split('/');
            if(parts.Length!=3 || !int.TryParse(parts[1],out int offer) ||
                !int.TryParse(parts[2],out int frame) || ArchiveBlock(offer,frame)!="") return false;
            int owner=Array.FindIndex(Builds,b=>b.AiId==BoundAi(frame));
            var c=Offers[offer];
            if(!Run.Resolve(Run.Current.Id,true)) return false;
            c.Owner=owner;
            c.Stored=true;
            c.Serial=Chips.Count;
            c.Key=Run.RunId.ToString("N")+"-"+c.Serial;
            Chips.Add(c);
            Offers.Clear();
            return true;
        }
    }
}



