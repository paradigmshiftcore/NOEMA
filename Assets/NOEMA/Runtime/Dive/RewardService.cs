using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;
using NOEMA.Core;

namespace NOEMA.Dive
{
    // Candidate rules are supplied by callers; no unapproved regional assignments.
    internal sealed class RewardRule
    {
        internal readonly Mod Type;
        internal readonly string Region;
        internal readonly int MinimumDepth;
        internal RewardRule(Mod type,string region,int minimumDepth)
        {
            if(!Enum.IsDefined(typeof(Mod),type) || string.IsNullOrWhiteSpace(region) || minimumDepth<0)
                throw new ArgumentException("Invalid reward gate");
            Type=type; Region=region; MinimumDepth=minimumDepth;
        }
        internal bool Allows(string region,int depth)=>
            (Region=="*" || string.Equals(Region,region,StringComparison.Ordinal)) && depth>=MinimumDepth;
    }

    internal static class RewardService
    {
        // Preserve enum ordering and random calls for legacy journal replay.
        internal static List<Chip> Generate(uint seed,bool modern,IEnumerable<Mod> allowed,
            IEnumerable<Mod> owned,int count=3)
        {
            if(count<1) throw new ArgumentOutOfRangeException(nameof(count));
            var all=allowed.Distinct().ToList();
            var existing=new HashSet<Mod>(owned);
            var pool=all.Where(m=>!existing.Contains(m)).ToList();
            if(pool.Count<count) pool=all;
            if(pool.Count<count) throw new InvalidOperationException("Insufficient eligible rewards");
            var rng=new SeedStream(seed);
            var result=new List<Chip>();
            while(result.Count<count)
            {
                var m=pool[rng.Next(pool.Count)];
                result.Add(new Chip(m){Roll=modern && m!=Mod.Copy && m!=Mod.Trim?rng.Next(3):0});
                pool.Remove(m);
            }
            return result;
        }

        internal static List<string> Validate(IEnumerable<RewardRule> rules,string region,int depth,
            IEnumerable<Mod> compatible,int count=3)
        {
            if(count<1) throw new ArgumentOutOfRangeException(nameof(count));
            var list=rules.ToList();
            var issues=new List<string>();
            if(list.Any(r=>r==null)) { issues.Add("Null reward rule"); return issues; }
            foreach(var duplicate in list.GroupBy(r=>new {r.Type,r.Region,r.MinimumDepth}).Where(g=>g.Count()>1))
                issues.Add("Duplicate rule: "+duplicate.Key.Type+"/"+duplicate.Key.Region+"/"+duplicate.Key.MinimumDepth);
            int eligible=Eligible(list,region,depth,compatible).Count;
            if(eligible<count) issues.Add("Insufficient eligible rewards: "+eligible+"/"+count);
            return issues;
        }

        internal static List<Chip> GenerateGated(uint seed,bool modern,IEnumerable<RewardRule> rules,
            string region,int depth,IEnumerable<Mod> compatible,IEnumerable<Mod> owned,int count=3)
        {
            var list=rules.ToList();
            var permitted=compatible.ToList();
            var issues=Validate(list,region,depth,permitted,count);
            if(issues.Count>0) throw new InvalidOperationException(string.Join("; ",issues));
            return Generate(seed,modern,Eligible(list,region,depth,permitted),owned,count);
        }

        internal static List<Mod> Eligible(IEnumerable<RewardRule> rules,string region,int depth,
            IEnumerable<Mod> compatible)
        {
            if(string.IsNullOrWhiteSpace(region) || depth<0) throw new ArgumentException("Invalid reward context");
            var permitted=new HashSet<Mod>(compatible);
            return rules.Where(r=>r.Allows(region,depth) && permitted.Contains(r.Type))
                .Select(r=>r.Type).Distinct().OrderBy(m=>m).ToList();
        }
    }
}
