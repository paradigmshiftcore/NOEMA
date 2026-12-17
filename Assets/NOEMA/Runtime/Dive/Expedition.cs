using System;
using System.Collections.Generic;
using System.Linq;
using NOEMA.Core;
using NOEMA.Combat;

namespace NOEMA.Dive
{
    internal sealed partial class Expedition
    {
        internal RunState Run {get;private set;}
        internal int Sector {get;private set;}
        internal int Depth=>Sector*7+Run.Cleared.Count;
        internal int BestDepth=>Math.Max(Depth,Record.bestDepth);
        internal bool Returned {get;private set;}
        internal bool BossChoice=>Modern && Run.Status==Phase.Victory && !Returned;
        internal readonly List<Chip> Chips=new List<Chip>();
        internal readonly List<Chip> Offers=new List<Chip>();
        internal readonly int[] Hp={1000,1000};
        internal int Lead {get;private set;}
        internal int Wins {get;private set;}
        internal int Shield {get;private set;}
        internal int Turns {get;private set;}
        internal bool Repaired {get;private set;}
        internal Battle Fight {get;private set;}
        internal Battle LastFight {get;private set;}
        internal int Storage => Chips.Where(c=>c.Stored).Sum(c=>c.GB);
        internal int Power => 60+Chips.Where(c=>c.Equipped).Sum(c=>c.Watts);
        internal readonly Journal Record;
        internal bool Finished => Run.Status==Phase.Victory || Run.Status==Phase.Defeat;
        internal bool At(Kind k) => Run.Status==Phase.Inside && Run.Current.Type==k;
        internal string EnemyName => At(Kind.Boss)?"深层核心":At(Kind.Risk)?"异常守卫":"游离残响";

        internal Expedition(uint seed,bool branches,int lead,Guid? id=null,ProfileDeployment deployment=null)
        {
            Lead=lead;
            Builds=new[]{new Loadout(0,Chips),new Loadout(1,Chips)};
            Run=new RunState(new DomainDefinition(seed,branches),lead==0?"REI-07":"AEGIS-01",id);
            Record=new Journal {seed=seed,branches=branches,lead=lead,id=Run.RunId.ToString()};
            if(deployment!=null)
            {
                var copy=UnityEngine.JsonUtility.FromJson<ProfileDeployment>(UnityEngine.JsonUtility.ToJson(deployment));
                if(!copy.TryCompile(Builds,out _,out var reason))throw new ArgumentException(reason);
                Record.deployment=copy;
                Record.version=3;
            }
        }

        RewardRule[] regionRules;
        internal string RegionId {get;private set;}

        internal void ConfigureTestRegion(RegionRunPolicy policy)
        {
            if(Record.steps.Count!=0 || regionRules!=null || policy==null)
                throw new InvalidOperationException("Region must be configured before the first command");
            // Copy the serialized policy so subsequent asset edits cannot alter replay.
            var copy=new RegionRunPolicy{regionId=policy.regionId,
                rules=policy.Snapshot().Select(r=>new RegionRuleRecord{
                    type=r.Type,region=r.Region,minimumDepth=r.MinimumDepth}).ToArray()};
            copy.Validate();
            regionRules=copy.Snapshot();
            RegionId=copy.regionId;
            Record.regionPolicy=copy;
            Record.version=Record.deployment==null?2:3;
        }

        // Export a fresh snapshot of the effective policy, not mutable journal input.
        internal RegionRunPolicy CaptureRegionPolicy()=>regionRules==null?null:new RegionRunPolicy{
            regionId=RegionId,
            rules=regionRules.Select(r=>new RegionRuleRecord{
                type=r.Type,region=r.Region,minimumDepth=r.MinimumDepth}).ToArray()
        };

        internal bool Act(string cmd)
        {
            if(!Apply(cmd)) return false;
            Record.steps.Add(cmd);
            return true;
        }

        bool Apply(string cmd)
        {
            if(string.IsNullOrEmpty(cmd)) return false;
            if(BossChoice)
            {
                if(cmd=="return") { Returned=true; return true; }
                if(cmd!="deeper") return false;
                Sector++;
                Run=new RunState(new DomainDefinition(unchecked(Record.seed+104729u*(uint)Sector),Record.branches),Run.Frame,Run.RunId);
                return true;
            }
            if(Finished) return false;
            if(cmd.StartsWith("procedural/")) return ProceduralCommand(cmd);
            if(cmd=="prepare" && Record.steps.Count==0) return Prepare();
            if(Modern && (Preparing || At(Kind.Rebuild)) && Edit(cmd,out bool accepted)) return accepted;
            if(Preparing) return false;
            if(Run.Status==Phase.Map)
            {
                if(!TryProceduralDecks(out var compiledDecks)) return false;
                if(!Run.Enter(cmd)) return false;
                Repaired=false;
                if(At(Kind.Conflict) || At(Kind.Risk) || At(Kind.Boss))
                {
                    var level=Run.Cleared.Count;
                    int hp=At(Kind.Boss)?900:At(Kind.Risk)?530:300+level*28;
                    int damage=At(Kind.Boss)?150:At(Kind.Risk)?130:85+level*6;
                    hp+=Sector*45;
                    damage+=Sector*3;
                    Fight=new Battle(Run.Domain.Seed+(uint)level*37,hp,damage,Lead,Hp[0],Hp[1],
                        Chips.Where(c=>c.Equipped).Select(c=>c.Type).ToHashSet(),Shield,Modern?Builds:null,compiledDecks:compiledDecks);
                    Shield=0;
                }
                return true;
            }
            if(Fight!=null)
            {
                if(!Fight.Execute(cmd)) return false;
                if(Fight.Over)
                {
                    Turns+=Fight.Turn;
                    for(int i=0;i<2;i++) Hp[i]=Fight.Team[i].Hp;
                    LastFight=Fight;
                    Fight=null;
                    if(Hp[0]+Hp[1]==0) return Run.Resolve(Run.Current.Id,false);
                    Wins++;
                    if(Hp[Lead]==0) Lead=1-Lead;
                    if(Modern)
                    {
                        Data+=At(Kind.Risk)?210:140;
                        Parts+=At(Kind.Risk)?80:40;
                        for(int i=0;i<2;i++) if(Hp[i]>0) Hp[i]=Math.Min(Builds[i].MaxHp,Hp[i]+Builds[i].Healing);
                    }
                    else if(Hp[0]>0 && Chips.Any(c=>c.Equipped && c.Type==Mod.Regen)) Hp[0]=Math.Min(1000,Hp[0]+50);
                    var sources=new string[2];
                    for(int i=0;i<2;i++)
                    {
                        var healing=Modern?Builds[i].Live.Where(c=>c.Type==Mod.Regen):
                            Chips.Where(c=>i==0 && c.Equipped && c.Type==Mod.Regen);
                        sources[i]=string.Join(",",healing.Select(c=>"mod:regen:"+
                            (Modern?Builds[i].AiId:"legacy")+":"+
                            (string.IsNullOrEmpty(c.Key)?"serial-"+c.Serial:c.Key)));
                    }
                    LastFight.TraceSettlement(Hp,sources);
                    Reward();
                }
                return true;
            }
            if(Offers.Count>0)
            {
                if(cmd=="recycle" && Modern && Offers.Exists(c=>Builds.All(b=>b.Storage+c.GB>b.Capacity)))
                {
                    Data+=40;
                    Offers.Clear();
                    return Run.Resolve(Run.Current.Id,true);
                }
                if(cmd.StartsWith("claim/")) return ClaimForAi(cmd);
                if(!cmd.StartsWith("take") || !int.TryParse(cmd.Substring(4),out var index) || index<0 || index>=Offers.Count) return false;
                Offers[index].Serial=Chips.Count;
                Chips.Add(Offers[index]);
                Offers.Clear();
                return Run.Resolve(Run.Current.Id,true);
            }
            if(At(Kind.Event))
            {
                if(cmd=="barrier") Shield+=180;
                else if(cmd=="salvage" && Hp[Lead]>80)
                {
                    Hp[Lead]-=80;
                    Reward();
                    return true;
                }
                else return false;
                return Run.Resolve(Run.Current.Id,true);
            }
            if(!At(Kind.Repair) && !At(Kind.Rebuild)) return false;
            if(cmd=="leave") return Run.Resolve(Run.Current.Id,true);
            if(cmd=="lead" && Hp[1-Lead]>0) { Lead=1-Lead; return true; }
            if(At(Kind.Repair) && !Repaired && (cmd=="fix0" || cmd=="fix1"))
            {
                int n=cmd=="fix0"?0:1;
                if(Hp[n]>=Builds[n].MaxHp) return false;
                Hp[n]=Math.Min(Builds[n].MaxHp,Hp[n]+Builds[n].MaxHp*3/10);
                Repaired=true;
                return true;
            }
            if(!Modern && At(Kind.Rebuild) && cmd.StartsWith("chip") && int.TryParse(cmd.Substring(4),out var slot) && slot>=0 && slot<Chips.Count)
            {
                var chip=Chips[slot];
                if(!chip.Stored)
                {
                    if(Storage+chip.GB>32) return false;
                    chip.Stored=true;
                }
                else if(chip.Equipped) chip.Equipped=false;
                else
                {
                    if(Power+chip.Watts>96 || Chips.Any(c=>c.Equipped && c.Type==chip.Type)) return false;
                    chip.Equipped=true;
                }
                return true;
            }
            return false;
        }

        void Reward()
        {
            var seed=Run.Domain.Seed+7919u*(uint)(Run.Cleared.Count+1);
            var allowed=Enum.GetValues(typeof(Mod)).Cast<Mod>().Where(m=>!Modern || Builds.Any(b=>b.Permitted(m)));
            var owned=Chips.Where(c=>!Modern || c.Serial>=FirstReward).Select(c=>c.Type);
            if(Offers.Count>=3) return;
            if(regionRules==null)
                Offers.AddRange(RewardService.Generate(seed,Modern,allowed,owned,3-Offers.Count));
            else
                Offers.AddRange(RewardService.GenerateGated(seed,Modern,regionRules,RegionId,Depth,allowed,owned,3-Offers.Count));
        }
    }

    [Serializable]
    internal sealed class Journal
    {
        public int version=1;
        public RegionRunPolicy regionPolicy;
        public ProfileDeployment deployment;
        public bool personal;
        public int bestDepth;
        public AiProfile[] profiles;
        public string id;
        public uint seed;
        public bool branches;
        public int lead;
        public List<string> steps=new List<string>();
    }
}









