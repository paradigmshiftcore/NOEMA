using System;
using System.Collections.Generic;
using NOEMA.Core;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("NOEMA.Editor")]

namespace NOEMA.Combat
{
    internal enum Mod { Boost, Echo, Copy, Trim, Regen, Cool, Power }
    internal sealed class Chip
    {
        internal static readonly string[] Names = {"数量增幅","递归释放","指令复制","指令剔除","自我修复","热优化","能源回收"};
        internal static readonly string[] Info = {"主剑影生成额外生成 2 把","主万象归一追加 50% 剑击","复制一张无强化的剑影生成","移除一张回收协议","白夜每次胜利恢复 50 完整度","主万象归一温升减半","回收协议返 1 Wh，每回合至多两次"};
        internal readonly Mod Type;
        internal string Key;
        internal bool Stored, Equipped;
        internal int Owner=-1, Target=-1, Level=1, Pity, Serial, Roll;
        internal bool Structural=>Type==Mod.Copy || Type==Mod.Trim;
        internal int Value=>Level-1+Roll;
        internal int Rate=>Level>=10?0:Math.Min(100,new[]{100,95,85,75,60,45,30,20,10}[Level-1]+Pity);
        internal int Cost=>Level>=10?0:new[]{50,80,120,180,260,360,500,700,1000}[Level-1];
        internal Chip(Mod type) => Type=type;
        internal int Compressed,Optimized;
        internal int GB => new[]{3,8,10,5,4,4,5}[(int)Type]-Compressed;
        internal int Watts => new[]{8,16,12,6,12,8,8}[(int)Type]+Level-1-Optimized;
        internal string Name => Names[(int)Type];
        internal string Detail => Info[(int)Type];
    }

    internal sealed class Card
    {
        internal readonly int Id, Code, Cost;
        internal int Heat, Extra, Repeat, Refund;
        internal int GenerationMode, ReleaseMode, SupportMode, UtilityMode;
        internal string UtilitySource;
        internal ShieldResponseKind ShieldMode;
        internal string ShieldSource;
        internal TimedProgramKind TimedMode;
        internal string TimedSource;
        internal int FieldMode, AdvancedMode;
        internal string AdvancedSource;
        internal string FieldSource;
        internal string SupportSource;
        internal string ReleaseSource;
        internal string GenerationSource;
        internal int ProceduralDamage, ProceduralShield, ProceduralResource;
        internal bool RetainBlades, ShieldImpact, BladeRecovery, RetainImpact, BladeShield, DiscardBlades, DelayBlades, HeatStrike, SwapGuard, SpawnBlade;
        internal string SwapSource, SpawnSource;
        internal string RelayAttackSource, RelayCoolSource;
        internal bool Temporary;
        internal int SpawnCode;
        internal InstructionProperties Properties;
        internal BladeProgramMode ProgramMode;
        internal string DelaySource;
        internal string DiscardSource;
        internal string Effects="";
        internal readonly Dictionary<Mod,string> ModSources=new Dictionary<Mod,string>();
        internal string ModSource(Mod type)=>ModSources.TryGetValue(type,out var source)?source:"mod:"+type.ToString().ToLowerInvariant();
        internal string Description=>Properties.Summary()+" · "+(Code==22?(ProgramMode==BladeProgramMode.Recursive?"每次建立1层剑域，最多3层，每层每回合2剑":ProgramMode==BladeProgramMode.Thermal?"每回合4剑并升温12":ProgramMode==BladeProgramMode.Guard?"每回合2剑，溢出每剑转35护盾":ProgramMode==BladeProgramMode.Energy?"每回合1剑，累计实际生成3剑返1电量":ProgramMode==BladeProgramMode.Timed?"持续2回合，每回合2剑，重复刷新":ProgramMode==BladeProgramMode.Discard?"换手每弃置1张原生指令生成1剑，最多5剑":ProgramMode==BladeProgramMode.Ally?"其他AI每次出牌生成1剑，每回合最多4剑":ProgramMode==BladeProgramMode.Spawn?"每回合生成1张临时剑影生成":Info):BladeShield?"消耗全部飞剑，每剑生成30自身护盾":DelayBlades?"消耗全部飞剑，下回合每剑造成45伤害":Info)+(Effects==""?"":"   "+Effects);
        internal readonly string Name, Info;
        internal Card(int id,int code,bool boost,bool echo,bool cool,bool power)
        {
            Extra=boost?2:0; Repeat=echo?50:0; Refund=power && code==5?1:0;
            Id=id;
            Code=code;
            Properties=InstructionProperties.Native(code);
            if(code==22){Name="永恒剑域";Cost=2;Heat=15;Info="每回合开始生成2把飞剑";return;}
            if(code>=19 && code<=21)
            {
                Name=new[]{"反应堆启动","热能冲击","紧急排热"}[code-19];
                Cost=1; Heat=new[]{30,10,-60}[code-19];
                Info=new[]{"升温30°C","按当前温度增伤","降温60°C"}[code-19];
                return;
            }
            if(code>=16 && code<=18)
            {
                Name=new[]{"程序注入","自我复制","逻辑阻塞"}[code-16];
                Cost=1; Heat=10;
                Info=new[]{"施加3层侵蚀","施加2层复制","施加2层阻塞"}[code-16];
                return;
            }
            if(code==14 || code==15)
            {
                Name=code==14?"记忆读取":"镜像执行";
                Cost=1; Heat=10;
                Info=code==14?"记录队友最近直接伤害":"重放70%记录伤害";
                return;
            }
            if(code==12 || code==13)
            {
                Name=code==12?"即时狙击":"未来坐标";
                Cost=2; Heat=20; // isolated NYX test policy, not formal balance
                Info=code==12?"造成180伤害":"两回合后造成300伤害";
                return;
            }
            Name=new[]{"剑影生成","万象归一","递归剑式","剑影护体","无限剑域","回收协议","防御协议","反制执行","冲击解析","装甲重构","紧急散热","重装打击"}[code];
            Cost=new[]{1,2,1,1,2,0,1,1,1,1,0,1}[code];
            Heat=new[]{8,cool?8:15,12,5,20,-10,8,12,8,5,-15,8}[code];
            Info=new[]{boost?"生成 5 把飞剑":"生成 3 把飞剑",echo?"全释放，每剑 35\n追加一半剑击":"释放所有飞剑\n每把造成 35 伤害","下次释放后\n保留一半飞剑","消耗 3 剑\n获得 150 护盾","本回合每生成 3 剑\n额外生成 1 剑 · 消耗",power?"消耗 2 剑\n返还 1 Wh":"消耗 2 剑\n降低温度","获得 150 护盾","清空冲击\n造成等量伤害","记录 100 冲击","消耗 50 冲击\n修复目标 100","立即降温 15°C","造成 80 伤害"}[code];
        }
    }

    internal sealed class Pilot
    {
        internal int DamageDealt,Blocked,CardsPlayed;
        internal int MaxHp=1000,ResourceMax;
        internal int Hp, Heat=35, Shield, Resource, LockedUntil, Refunds, Generated;
        internal bool Recursive, Field, PermanentRecursion;
        internal string PermanentRecursionSource;
        internal int ActiveFieldMode, FieldActual;
        internal string ActiveFieldSource;
        internal int Limit=100, Dissipation=12, AttackBonus;
        internal readonly List<Card> Hand=new List<Card>(), Draw=new List<Card>(), Discard=new List<Card>(), Exhaust=new List<Card>();
        internal readonly TimedProgram Timed=new TimedProgram();
        internal readonly ShieldResponse ShieldEvents=new ShieldResponse();
        internal readonly PersistentPrograms Programs=new PersistentPrograms();
        internal readonly CardZoneManager Zones=new CardZoneManager();
        internal readonly bool Rei;
        internal readonly FrameIdentity Frame;
        internal Pilot(bool rei,int hp,HashSet<Mod> mods,Loadout build=null,bool testNyx=false,bool testEcho=false,bool testIris=false,bool testVera=false,List<Card> compiledDeck=null)
        {
            Rei=rei;
            Frame=FrameCatalog.Find(testVera?"VERA-05":testIris?"IRIS-09":testEcho?"ECHO-03":testNyx?"NYX-02":rei?"REI-07":"AEGIS-01");
            ResourceMax=rei?12:500;
            Hp=hp;
            if(testVera)
            {
                ResourceMax=0; Limit=180;
                for(int i=0;i<8;i++) Draw.Add(new Card(i,19+i%3,false,false,false,false));
                return;
            }
            if(testIris)
            {
                ResourceMax=0;
                for(int i=0;i<8;i++) Draw.Add(new Card(i,16+i%3,false,false,false,false));
                return;
            }
            if(testEcho)
            {
                ResourceMax=0;
                for(int i=0;i<8;i++) Draw.Add(new Card(i,i%2==0?14:15,false,false,false,false));
                return;
            }
            if(testNyx)
            {
                ResourceMax=0;
                for(int i=0;i<8;i++) Draw.Add(new Card(i,i%2==0?12:13,false,false,false,false));
                return;
            }
            if(build!=null)
            {
                AttackBonus=build.AttackBonus;
                Limit=build.Limit;
                Dissipation=build.Cooling;
                MaxHp=build.MaxHp;
                ResourceMax=build.ResourceMax;
                var cards=compiledDeck??build.Deck();
                foreach(int id in build.Opening())
                {
                    var opening=cards.Find(c=>c.Id==id);
                    Draw.Add(opening);
                    cards.Remove(opening);
                }
                Draw.AddRange(cards);
                return;
            }
            var codes=rei ? new[]{0,1,0,2,3,4,5,1} : new[]{6,7,8,9,10,11,6,11};
            for(int i=0;i<codes.Length;i++)
            {
                if(rei && i==6 && mods.Contains(Mod.Trim)) continue;
                Draw.Add(new Card(i,codes[i],i==0 && mods.Contains(Mod.Boost),i==1 && mods.Contains(Mod.Echo),
                    i==1 && mods.Contains(Mod.Cool),mods.Contains(Mod.Power)));
            }
            if(rei && mods.Contains(Mod.Copy)) Draw.Add(new Card(8,0,false,false,false,false));
        }

        // Play mutates piles and pilot state, never the card definitions.
        internal Pilot(Pilot p)
        {
            Rei=p.Rei; Frame=p.Frame; MaxHp=p.MaxHp; ResourceMax=p.ResourceMax;
            Hp=p.Hp; Heat=p.Heat; Shield=p.Shield; Resource=p.Resource;
            LockedUntil=p.LockedUntil; Refunds=p.Refunds; Generated=p.Generated;
            Recursive=p.Recursive; Field=p.Field; PermanentRecursion=p.PermanentRecursion; PermanentRecursionSource=p.PermanentRecursionSource; ActiveFieldMode=p.ActiveFieldMode; FieldActual=p.FieldActual; ActiveFieldSource=p.ActiveFieldSource; Limit=p.Limit;
            Dissipation=p.Dissipation; AttackBonus=p.AttackBonus;
            Hand.AddRange(p.Hand);
            Zones.CopyFrom(p.Zones);Programs.CopyFrom(p.Programs);ShieldEvents.CopyFrom(p.ShieldEvents);Timed.CopyFrom(p.Timed);
        }

        internal void Deal(IRandomSource rng,bool first)
        {
            Discard.AddRange(Hand.FindAll(c=>!c.Temporary && !c.Properties.Has(InstructionTrait.Transient) && !c.Properties.Has(InstructionTrait.Retain)));
            Hand.RemoveAll(c=>c.Temporary || c.Properties.Has(InstructionTrait.Transient) || !c.Properties.Has(InstructionTrait.Retain));
            if(Hp==0) return;
            while(Hand.Count<5)
            {
                if(Draw.Count==0)
                {
                    Draw.AddRange(Discard);
                    Discard.Clear();
                }
                if(Draw.Count==0) break;
                int index=Zones.PriorityIndex(Draw);
                if(index<0)index=first && Hand.Count<3 ? 0 : rng.Next(Draw.Count);
                Hand.Add(Draw[index]);
                Draw.RemoveAt(index);
            }
        }
    }

    // Demo 规则：单目标，共享电量，敌方攻击前排，护盾在敌方行动后清空。
    internal sealed class CombatTrace
    {
        internal readonly long Id, Parent;
        internal readonly int Turn, Actor, Target, Amount, Depth;
        internal readonly string Kind, Source;
        internal CombatTrace(long id,long parent,int turn,int actor,int target,string kind,string source,int amount,int depth)
        { Id=id; Parent=parent; Turn=turn; Actor=actor; Target=target; Kind=kind; Source=source; Amount=amount; Depth=depth; }
    }

    // Command-local execution guard. A rejected child never invokes its effect.
    internal sealed class EffectBudget
    {
        readonly int limit, maxDepth;
        int used;
        internal EffectBudget(int limit,int maxDepth)
        {
            if(limit<1 || maxDepth<0) throw new ArgumentOutOfRangeException();
            this.limit=limit; this.maxDepth=maxDepth;
        }
        internal bool TryExecute(int depth,Action effect)
        {
            if(effect==null || depth<0 || depth>maxDepth || used>=limit) return false;
            used++;
            effect();
            return true;
        }
    }

    // Synchronous four-stage dispatch. Nested calls share the command budget.
    internal sealed class EffectDispatcher
    {
        readonly EffectBudget budget;
        readonly HashSet<string> active=new HashSet<string>();
        int depth;
        readonly int maxDepth;
        internal EffectDispatcher(int limit,int maxDepth)
        { budget=new EffectBudget(limit,maxDepth); this.maxDepth=maxDepth; }

        internal bool Dispatch(string source,Func<bool> trigger,Func<bool> condition,Action execute,Action feedback)
        {
            if(string.IsNullOrEmpty(source) || execute==null || active.Contains(source) || depth>maxDepth) return false;
            // Guard predicates too: callbacks must not bypass ancestry protection.
            active.Add(source);
            int currentDepth=depth++;
            try
            {
                if(trigger!=null && !trigger()) return false;
                if(condition!=null && !condition()) return false;
                return budget.TryExecute(currentDepth,()=>{ execute(); feedback?.Invoke(); });
            }
            finally { depth--; active.Remove(source); }
        }
    }

    internal sealed class Battle
    {
        // Bounded diagnostic trace per accepted command; never drives gameplay.
        internal const int TraceBudget=128;
        internal const int CommandEffectBudget=32, CommandEffectDepth=4;
        readonly List<CombatTrace> trace=new List<CombatTrace>();
        internal IReadOnlyList<CombatTrace> Trace=>trace.AsReadOnly();
        internal bool TraceTruncated {get;private set;}
        // Keep complete recent command groups, never orphan a child by eviction.
        internal const int HistoryCommands=64;
        readonly Queue<IReadOnlyList<CombatTrace>> history=new Queue<IReadOnlyList<CombatTrace>>();
        internal IEnumerable<IReadOnlyList<CombatTrace>> History
        {
            get
            {
                foreach(var group in history) yield return group;
                if(trace.Count>0) yield return Array.AsReadOnly(trace.ToArray());
            }
        }
        internal bool HistoryTruncated {get;private set;}
        long nextEvent;
        long BeginTrace(string kind,int actor,int target,string source)
        {
            if(trace.Count>0)
            {
                history.Enqueue(Array.AsReadOnly(trace.ToArray()));
                if(history.Count>=HistoryCommands) { history.Dequeue(); HistoryTruncated=true; }
            }
            trace.Clear();
            TraceTruncated=false;
            return Record(0,actor,target,kind,source,0);
        }
        long Record(long parent,int actor,int target,string kind,string source,int amount)
        {
            if(trace.Count>=TraceBudget) { TraceTruncated=true; return 0; }
            int depth=0;
            if(parent!=0)
            {
                var p=trace.Find(e=>e.Id==parent);
                if(p==null) { TraceTruncated=true; return 0; }
                depth=p.Depth+1;
            }
            long id=++nextEvent;
            trace.Add(new CombatTrace(id,parent,Turn,actor,target,kind,source,amount,depth));
            return id;
        }
        readonly SeedStream rng;
        readonly HashSet<Mod> mods;
        readonly int attack;
        internal readonly int MaxHp;
        internal readonly Pilot[] Team;
        internal int Enemy {get;private set;}
        internal int Turn {get;private set;}=1;
        internal int Energy {get;private set;}=4;
        internal int SharedRefundWh {get;private set;}
        readonly bool sharedRefund;
        internal int Active {get;private set;}
        internal Pilot Front => Team[Active];
        internal bool Over => Enemy==0 || (Team[0].Hp==0 && Team[1].Hp==0);
        internal int Intent => attack + (Turn%3==0 ? 65 : Turn%3==2 ? 25 : 0) + 10*((Turn-1)/4);
        internal string Log {get;private set;}
        internal int Hits {get;private set;}
        readonly ThermalHistory thermal=new ThermalHistory(64);
        internal ThermalHistory.Sample[] ThermalSamples=>thermal.Snapshot();
        readonly InfectionState infection=new InfectionState();
        internal int Erosion=>infection.Erosion;
        internal int Replication=>infection.Replication;
        internal int Obstruction=>infection.Obstruction;
        internal InfectionCombination Infection=>infection.Combination;
        readonly MemoryBuffer memory=new MemoryBuffer(4);
        MemoryEffect lastAllyDamage;
        internal MemoryEffect[] Memories=>memory.Snapshot();
        readonly PredictionQueue predictions=new PredictionQueue();
        internal Prediction[] PendingPredictions=>predictions.Snapshot();

        internal Battle(uint seed,int hp,int damage,int lead,int rei,int aegis,HashSet<Mod> effects,int initialShield=0,Loadout[] builds=null,bool sharedRefund=false,bool testNyx=false,bool testEcho=false,bool testIris=false,bool testVera=false,List<Card>[] compiledDecks=null)
        {
            if((testNyx?1:0)+(testEcho?1:0)+(testIris?1:0)+(testVera?1:0)>1 || ((testNyx || testEcho || testIris || testVera) && builds!=null)) throw new ArgumentException("NYX test cannot use legacy loadout");
            this.sharedRefund=sharedRefund;
            mods=effects;
            rng=new SeedStream(seed);
            MaxHp=Enemy=hp;
            attack=damage;
            Team=new[]{new Pilot(true,rei,mods,builds?[0],compiledDeck:compiledDecks?[0]),new Pilot(false,aegis,mods,builds?[1],testNyx,testEcho,testIris,testVera,compiledDecks?[1])};
            Active=Team[lead].Hp>0 ? lead : 1-lead;
            Front.Shield=initialShield;
            foreach(var p in Team) p.Deal(rng,true);
            Log="先生成飞剑再释放，或让艾吉斯防御后反击。";
        }

        // A single cast never draws cards or advances time. Keep queues, RNG,
        // trace and statistics isolated from the live expedition.
        Battle(Battle source,int actor)
        {
            Team=Array.ConvertAll(source.Team,p=>new Pilot(p));
            Active=actor; Enemy=source.Enemy; MaxHp=source.MaxHp; Turn=source.Turn;
            Energy=source.Energy; SharedRefundWh=source.SharedRefundWh;
            sharedRefund=source.sharedRefund; attack=source.attack;
            lastAllyDamage=source.lastAllyDamage;
            foreach(var entry in source.Memories) memory.TryRecord(entry,_=>true);
            infection.Add(source.Erosion,source.Replication,source.Obstruction);
        }

        internal long Revision=>nextEvent;
        internal Battle Preview(int actor,Card card,int target)
        {
            if(card==null || actor<0 || actor>=Team.Length || Block(card,actor)!="") return null;
            var copy=new Battle(this,actor);
            return copy.Play(card.Id,target)?copy:null;
        }

        internal bool Execute(string cmd)
        {
            var parts=cmd.Split('/');
            if(parts.Length==4 && parts[0]=="cast" && int.TryParse(parts[1],out int owner) && int.TryParse(parts[2],out int ownedId) && int.TryParse(parts[3],out int ownedTarget) && ownedTarget>=0)
                return PlayOwned(owner,ownedId,ownedTarget);
            if(parts.Length==3 && parts[0]=="cast" && int.TryParse(parts[1],out int id) && int.TryParse(parts[2],out int target) && target>=0)
                return Play(id,target);
            if(cmd=="swap") return Swap();
            if(cmd=="end") return End();
            return cmd.StartsWith("play") && int.TryParse(cmd.Substring(4),out var card) && Play(card);
        }

        internal bool Swap()
        {
            if(Over || Team[1-Active].Hp<=0) return false;
            long root=BeginTrace("swap",Active,1-Active,"command");
            Active=1-Active;
            Log="已切换前排，剩余电量由两人共享。";
            return true;
        }

        internal int EnemyCount=>Enemy>0?1:0;
        internal const int EnemyTarget=2;
        internal static bool Attack(Card c) => c.Code!=22 && !c.BladeShield && (c.AdvancedMode==3 || NativeSkillTargets.For(c.Code)==NativeTarget.Enemy);
        internal static bool Support(Card c) => c.Code!=22 && NativeSkillTargets.For(c.Code)==NativeTarget.Ally;

        internal bool Accepts(Card c,int target)
        {
            return Accepts(c,target,Active);
        }
        internal bool Accepts(Card c,int target,int owner)
        {
            if(owner<0 || owner>=Team.Length || c==null || !Team[owner].Hand.Contains(c) || Team[owner].Hp<=0) return false;
            if(c.Code==22)return target==owner;
            if(Attack(c)) return target==EnemyTarget;
            if(target<0 || target>=Team.Length || Team[target].Hp<=0) return false;
            if(c.Code==9 && c.UtilityMode!=10 && Team[target].Hp>=Team[target].MaxHp) return false;
            return Support(c) || target==owner;
        }

        internal string Block(Card c) => Block(c,Active);
        internal string Block(Card c,int owner)
        {
            var p=Team[owner];
            if(Over || p.Hp<=0 || !p.Hand.Contains(c)) return "不可用";
            if(!p.Zones.CanUse(c))return "唯一指令已使用";
            if(p.LockedUntil>=Turn) return "冷却中";
            if(Energy<c.Cost) return "电量不足";
            if((c.UtilityMode==4 || c.UtilityMode==5 || c.UtilityMode==11 || c.FieldMode==2 || c.AdvancedMode==2) && !delayedMechanisms.HasRoom)return "延迟队列已满";
            switch(c.Code)
            {
                case 22: if(!p.Rei || !p.Programs.CanInstall(c.ProgramMode))return "剑域已达上限";break;
                case 14: if(lastAllyDamage==null || memory.Snapshot().Length>=4) return "无可读取记忆或缓存已满"; break;
                case 15: if(memory.Snapshot().Length==0) return "需要记忆"; break;
                case 0: if(p.Resource>=p.ResourceMax) return "飞剑已满"; if(c.GenerationMode==5 && !delayedMechanisms.HasRoom)return "延迟队列已满"; break;
                case 1: if(c.ReleaseMode==2?p.Resource>=p.ResourceMax:p.Resource==0) return c.ReleaseMode==2?"需要空余飞剑容量":"需要飞剑"; if(c.DelayBlades && !delayedMechanisms.HasRoom)return "延迟队列已满"; break;
                case 2: if(c.AdvancedMode==4?p.PermanentRecursion:p.Recursive) return "已生效"; if(c.SupportMode==2 && !delayedMechanisms.HasRoom)return "延迟队列已满"; break;
                case 3: if(p.Resource<3) return "需要 3 剑"; if(c.SupportMode==4 && !delayedMechanisms.HasRoom)return "延迟队列已满"; break;
                case 5: if(p.Resource<2) return "需要 2 剑"; break;
                case 7: if(p.Resource==0) return "需要冲击"; break;
                case 9: if(p.Resource<50 || (c.UtilityMode!=10 && Array.TrueForAll(Team,t=>t.Hp==0 || t.Hp==t.MaxHp))) return "需损伤及 50 冲击"; break;
            }
            return "";
        }

        internal bool Play(int id,int target=-1)
        {
            return PlayOwned(Active,id,target);
        }
        readonly CardRelay relays=new CardRelay();
        internal string RelaySummary=>relays.Summary(Turn);
        internal bool PlayOwned(int owner,int id,int target=-1)
        {
            if(owner<0 || owner>=Team.Length)return false;
            var p=Team[owner];
            var c=p.Hand.Find(item=>item.Id==id);
            if(c==null || Block(c,owner)!="") return false;
            if(target==-1) target=Attack(c)?EnemyTarget:owner;
            if(!Accepts(c,target,owner)) return false;
            var recipient=target==EnemyTarget?null:Team[target];
            int actor=owner;
            string source="card:"+c.Id;
            long root=BeginTrace("cast",actor,target,source);
            int oldResource=p.Resource, oldHeat=p.Heat, oldEnergy=Energy;
            int oldShield=recipient?.Shield??0, oldHp=recipient?.Hp??0;
            int relayDamage=0, relayCooling=0;
            foreach(var relay in relays.Consume(actor,Turn,Attack(c) && !c.DelayBlades && c.Code!=13 && c.Code!=16 && c.Code!=17 && c.Code!=18))
            {
                switch(relay.Kind)
                {
                    case RelayKind.Guard:p.Shield+=relay.Value;break;
                    case RelayKind.Attack:relayDamage=relay.Value;break;
                    case RelayKind.Cooling:relayCooling=relay.Value;break;
                }
                Record(root,actor,actor,"relay-"+relay.Kind,relay.Source,relay.Value);
            }
            // Relay shield is separate from the native shield multiplier.
            oldShield=recipient?.Shield??0;
            p.CardsPlayed++;
            if(c.TimedMode!=TimedProgramKind.None){p.Timed.Arm(c.TimedMode,c.TimedSource);Record(root,actor,actor,"timed-program",c.TimedSource,2);}
            for(int i=0;i<Team.Length;i++)if(i!=actor){int gain=Team[i].Programs.OnEvent(Team[i],BladeProgramMode.Ally,1);if(gain>0)Record(root,i,i,"program-ally","program:blade-field",gain);}
            Energy-=c.Cost;
            p.Hand.Remove(c);
            p.Zones.Route(p,c);
            int damage=0;
            var dispatcher=new EffectDispatcher(CommandEffectBudget,CommandEffectDepth);
            Hits=0;
            dispatcher.Dispatch(source,null,null,()=>{
                damage=ExecuteNative(c,p,recipient,dispatcher,root,actor,target,source);
            },null);
            int requestedRefund=c.Refund;
            string refundSource=c.ModSource(Mod.Power);
            if(c.Code==0 && p.Field && p.ActiveFieldMode==5 && p.FieldActual>=6 && mechanismTriggers.TryFire(Turn,actor,"infinite.energy")){requestedRefund++;refundSource=p.ActiveFieldSource;}
            if(c.UtilityMode==8 && oldResource-p.Resource>=100 && mechanismTriggers.TryFire(Turn,actor,"counter.energy")){requestedRefund++;refundSource=c.UtilitySource;}
            if(c.UtilityMode==3 && mechanismTriggers.TryFire(Turn,actor,"recovery.energy")){requestedRefund++;refundSource=c.UtilitySource;}
            if(c.Code==0 && c.GenerationMode==4 && p.Resource-oldResource>=3 && mechanismTriggers.TryFire(Turn,actor,"generation.energy"))
            {requestedRefund++;refundSource=c.GenerationSource;}
            // Only actual consumed blades count; reuse the existing refund policy.
            if(c.BladeRecovery && c.Code==1) requestedRefund+=Math.Max(0,oldResource-p.Resource)/4;
            int refund=sharedRefund?Math.Min(requestedRefund,Math.Max(0,2-SharedRefundWh)):
                (c.BladeRecovery && c.Code==1 ? Math.Min(requestedRefund,1) : requestedRefund);
            dispatcher.Dispatch(refundSource,()=>refund>0,()=>sharedRefund || p.Refunds<2,
                ()=>{ p.Refunds++; Energy+=refund; if(sharedRefund) SharedRefundWh+=refund; },
                ()=>Record(root,actor,actor,"refund",refundSource,refund));
            damage=damage*(100+p.AttackBonus)/100;
            if(c.ProceduralDamage>0)damage=(int)Math.Min(int.MaxValue,(long)damage*(100+c.ProceduralDamage)/100);
            if(relayDamage>0)damage=(int)Math.Min(int.MaxValue,(long)damage*(100+relayDamage)/100);
            if(c.ProceduralShield>0 && recipient!=null && recipient.Shield>oldShield)
                recipient.Shield+=(recipient.Shield-oldShield)*c.ProceduralShield/100;
            if(c.ProceduralResource>0 && (c.Code==0 || c.Code==8))
                p.Resource=Math.Min(p.ResourceMax,p.Resource+c.ProceduralResource);
            if(c.SwapGuard && mechanismTriggers.TryFire(Turn,actor,"swap.guard"))
            {relays.Arm(RelayKind.Guard,actor,Turn,80,true,c.SwapSource);Record(root,actor,actor,"handoff-ready",c.SwapSource,1);}
            if(c.RelayAttackSource!=null && mechanismTriggers.TryFire(Turn,actor,"relay.attack"))
            {relays.Arm(RelayKind.Attack,actor,Turn,30,true,c.RelayAttackSource);Record(root,actor,actor,"relay-ready",c.RelayAttackSource,30);}
            if(c.RelayCoolSource!=null && mechanismTriggers.TryFire(Turn,actor,"relay.cool"))
            {relays.Arm(RelayKind.Cooling,actor,Turn,8,false,c.RelayCoolSource);Record(root,actor,actor,"relay-ready",c.RelayCoolSource,8);}
            if(c.SpawnBlade && !c.Temporary && p.Hand.Count<6 && !p.Hand.Exists(x=>x.Id==1000+actor) && mechanismTriggers.TryFire(Turn,actor,"blade.spawn"))
            {
                p.Hand.Add(new Card(1000+actor,c.SpawnCode,false,false,false,false){Temporary=true});
                Record(root,actor,actor,"temporary-card",c.SpawnSource,1);
            }
            if(damage>0) Record(root,actor,EnemyTarget,"damage",source,Math.Min(Enemy,damage));
            if(actor==0 && damage>0) lastAllyDamage=new MemoryEffect(p.Frame.Id,"damage","enemy",Math.Min(Enemy,damage));
            p.DamageDealt+=Math.Min(Enemy,damage);
            Enemy=Math.Max(0,Enemy-damage);
            dispatcher.Dispatch("protocol:heat",null,null,()=>{
                p.Heat=Math.Max(0,p.Heat+c.Heat-Math.Min(Math.Max(0,c.Heat),relayCooling));
                if(c.UtilityMode==12){int guard=Math.Max(0,oldHeat-p.Heat)*5;p.Shield+=guard;Record(root,actor,actor,"cooling-shield",c.UtilitySource,guard);}
                if(p.Heat>=p.Limit) p.LockedUntil=Turn+2;
            },null);
            if(c.Extra>0) Record(root,actor,target,"modifier",c.ModSource(Mod.Boost),c.Extra);
            if(c.Repeat>0 && c.Code==7) Record(root,actor,target,"modifier",c.ModSource(Mod.Echo),c.Repeat);
            if(c.ModSources.ContainsKey(Mod.Cool)) Record(root,actor,actor,"heat-modifier",c.ModSource(Mod.Cool),c.Heat);
            if(p.Resource!=oldResource) Record(root,actor,actor,"resource",source,p.Resource-oldResource);
            if(p.Heat!=oldHeat)
            {
                Record(root,actor,actor,"heat",source,p.Heat-oldHeat);
                if(p.Frame.Mechanism==NativeMechanism.Thermal) thermal.Record(Turn,oldHeat,p.Heat);
            }
            if(Energy!=oldEnergy) Record(root,actor,actor,"energy-net",source,Energy-oldEnergy);
            if(recipient!=null && recipient.Shield!=oldShield) Record(root,actor,target,"shield",source,recipient.Shield-oldShield);
            if(recipient!=null && recipient.Hp!=oldHp) Record(root,actor,target,"repair",source,recipient.Hp-oldHp);
            Log=c.Name+"   /   "+(damage>0 ? (Hits>0?$"{Hits} 次命中   ·   ":"")+$"造成 {damage} 伤害" : c.Description.Replace("\n","，"));
            if(Support(c)) Log+=(recipient.Rei?"  →  白夜":"  →  艾吉斯");
            if(Enemy==0) Record(root,actor,EnemyTarget,"victory","battle",0);
            if(p.LockedUntil>=Turn) Log+="    过热！可使用其他AI指令或等待冷却";
            return true;
        }

        // Native execution is isolated from command validation, payment and feedback.
        int ExecuteNative(Card c,Pilot p,Pilot recipient,EffectDispatcher dispatcher,long root,int actor,int target,string source)
        {
            int damage=0;
            switch(c.Code)
            {
                case 0:
                    int beforeGeneration=p.Resource;
                    int count=3+c.Extra+(c.GenerationMode==1?1:c.GenerationMode==2?3:0);
                    int divisor=p.ActiveFieldMode==3?2:3;
                    int extra=p.Field?((p.Generated+count)/divisor-p.Generated/divisor)*(p.ActiveFieldMode==4?2:1):0;
                    p.Generated+=count;
                    p.Resource=Math.Min(p.ResourceMax,p.Resource+count+extra);
                    if(p.Field)p.FieldActual+=p.Resource-beforeGeneration;
                    if(c.GenerationMode==5)
                    {delayedMechanisms.AddResource(actor,Turn+1,3,c.GenerationSource);Record(root,actor,actor,"resource-scheduled",c.GenerationSource,3);}
                    if(c.GenerationMode==3)
                    {
                        int guard=(p.Resource-beforeGeneration)*25;p.Shield+=guard;
                        Record(root,actor,actor,"generation-guard",c.GenerationSource,guard);
                    }
                    break;
                case 1:
                    // Only original blades trigger follow-ups. No recursive dispatch.
                    int original=p.Resource;
                    if(c.ReleaseMode==2)
                    {Hits=p.ResourceMax-p.Resource;damage=Hits*35;Record(root,actor,target,"inverse-release",c.ReleaseSource,Hits);break;}
                    if(c.DelayBlades)
                    {
                        delayedMechanisms.Add(actor,Turn+1,original*45,c.DelaySource);
                        p.Resource=0;p.Recursive=false;
                        Record(root,actor,target,"delay-scheduled",c.DelaySource,original*45);
                        break;
                    }
                    if(c.BladeShield)
                    {
                        p.Shield+=original*30;p.Resource=0;p.Recursive=false;
                        Record(root,actor,actor,"blade-shield",source,original*30);
                        break;
                    }
                    long release=Record(root,actor,target,"release",source,original);
                    Hits=original;
                    // One aggregate follow-up preserves legacy rounding and damage.
                    // The follow-up is terminal: it cannot dispatch itself.
                    dispatcher.Dispatch(c.ModSource(Mod.Echo),()=>c.Repeat>0,()=>original>0,
                        ()=>Hits+=original*c.Repeat/100,null);
                    if(release!=0)
                    {
                        for(int i=0;i<original && !TraceTruncated;i++) Record(release,actor,target,"blade-hit",source,35);
                        for(int i=original;i<Hits && !TraceTruncated;i++) Record(release,actor,target,"blade-hit",c.ModSource(Mod.Echo),35);
                    }
                    damage=Hits*35;
                    if(c.ReleaseMode==1)
                    {int spent=Math.Min(30,p.Heat);p.Heat-=spent;damage+=spent*2;Record(root,actor,actor,"thermal-release",c.ReleaseSource,spent);}
                    bool permanentRetain=p.PermanentRecursion && mechanismTriggers.TryFire(Turn,actor,"recursive.permanent");
                    p.Resource=(p.Recursive || c.RetainBlades || permanentRetain)?p.Resource/2:0;
                    if(permanentRetain)Record(root,actor,actor,"permanent-retain",p.PermanentRecursionSource,p.Resource);
                    p.Recursive=false;
                    break;
                case 2:
                    if(c.AdvancedMode==4){p.PermanentRecursion=true;p.PermanentRecursionSource=c.AdvancedSource;Record(root,actor,actor,"permanent-recursion",c.AdvancedSource,1);}
                    else p.Recursive=true;
                    if(c.SupportMode==1){p.Shield+=100;Record(root,actor,actor,"recursive-guard",c.SupportSource,100);}
                    if(c.SupportMode==2){delayedMechanisms.AddResource(actor,Turn+1,2,c.SupportSource);Record(root,actor,actor,"resource-scheduled",c.SupportSource,2);}
                    break;
                case 3:
                    p.Resource-=3;recipient.Shield+=150;
                    if(c.ShieldMode!=ShieldResponseKind.None)recipient.ShieldEvents.Arm(c.ShieldMode,c.ShieldSource);
                    if(c.SupportMode==3){p.Resource=Math.Min(p.ResourceMax,p.Resource+1);Record(root,actor,actor,"blade-refund",c.SupportSource,1);}
                    if(c.SupportMode==4){delayedMechanisms.AddShield(actor,Turn+1,100,c.SupportSource);Record(root,actor,actor,"shield-scheduled",c.SupportSource,100);}
                    break;
                case 22: p.Programs.Install(c.ProgramMode);Record(root,actor,actor,"program-install",source,p.Programs.Layers);break;
                case 4:
                    p.Field=true;p.Generated=0;p.FieldActual=0;p.ActiveFieldMode=c.FieldMode;p.ActiveFieldSource=c.FieldSource;
                    if(c.FieldMode==1){p.Shield+=100;Record(root,actor,actor,"field-shield",c.FieldSource,100);}
                    if(c.FieldMode==2){delayedMechanisms.AddResource(actor,Turn+1,3,c.FieldSource);Record(root,actor,actor,"resource-scheduled",c.FieldSource,3);}
                    break;
                case 5:
                    p.Resource-=2;
                    if(c.AdvancedMode==3){int spent=Math.Min(20,p.Heat);p.Heat-=spent;damage=spent*2;Record(root,actor,actor,"recovery-heat",c.AdvancedSource,spent);}
                    if(c.UtilityMode==1){p.Resource++;Record(root,actor,actor,"blade-refund",c.UtilitySource,1);}
                    if(c.UtilityMode==2){p.Shield+=100;Record(root,actor,actor,"recovery-shield",c.UtilitySource,100);}
                    break;
                case 6:
                    recipient.Shield+=150+c.Extra;
                    if(c.ShieldMode!=ShieldResponseKind.None)recipient.ShieldEvents.Arm(c.ShieldMode,c.ShieldSource);
                    if(c.UtilityMode==4){delayedMechanisms.AddShield(actor,Turn+1,100,c.UtilitySource);Record(root,actor,actor,"shield-scheduled",c.UtilitySource,100);}
                    if(c.ShieldImpact)p.Resource=Math.Min(p.ResourceMax,p.Resource+50);
                    break;
                case 7:
                    int beforeCounter=p.Resource;
                    damage=p.Resource;
                    dispatcher.Dispatch(c.ModSource(Mod.Echo),()=>c.Repeat>0,()=>p.Resource>0,
                        ()=>damage+=p.Resource*c.Repeat/100,null);
                    p.Resource=c.RetainImpact?p.Resource/2:0;
                    if(c.UtilityMode==7){int guard=(beforeCounter-p.Resource)/2;p.Shield+=guard;Record(root,actor,actor,"counter-shield",c.UtilitySource,guard);}
                    break;
                case 8:
                    int beforeImpact=p.Resource;
                    p.Resource=Math.Min(p.ResourceMax,p.Resource+100);
                    if(c.UtilityMode==5){delayedMechanisms.AddResource(actor,Turn+1,100,c.UtilitySource);Record(root,actor,actor,"resource-scheduled",c.UtilitySource,100);}
                    if(c.UtilityMode==6){int shield=p.Resource-beforeImpact;p.Shield+=shield;Record(root,actor,actor,"impact-shield",c.UtilitySource,shield);}
                    break;
                case 9:
                    p.Resource-=50;
                    int actualRepair=Math.Min(100,recipient.MaxHp-recipient.Hp);
                    recipient.Hp+=actualRepair;
                    if(c.UtilityMode==9){p.Resource=Math.Min(p.ResourceMax,p.Resource+25);Record(root,actor,actor,"impact-refund",c.UtilitySource,25);}
                    if(c.UtilityMode==10){recipient.Shield+=100-actualRepair;Record(root,actor,target,"repair-overflow",c.UtilitySource,100-actualRepair);}
                    if(c.UtilityMode==11){delayedMechanisms.AddRepair(actor,Turn+1,50,c.UtilitySource);Record(root,actor,actor,"repair-scheduled",c.UtilitySource,50);}
                    break;
                case 11:
                    damage=80;
                    if(c.AdvancedMode==1){int spent=Math.Min(100,p.Shield);p.Shield-=spent;damage+=spent;Record(root,actor,actor,"shield-spent",c.AdvancedSource,spent);}
                    if(c.AdvancedMode==2){delayedMechanisms.Add(actor,Turn+1,40,c.AdvancedSource);Record(root,actor,target,"delay-scheduled",c.AdvancedSource,40);}
                    if(c.HeatStrike){int spent=Math.Min(40,p.Heat);p.Heat-=spent;damage+=spent*2;}
                    break;
                case 20: damage=p.Heat<60?100:p.Heat<120?130:p.Heat<160?180:250; break;
                case 16: infection.Add(3,0,0); Record(root,actor,target,"infection-erosion",source,3); break;
                case 17: infection.Add(0,2,0); Record(root,actor,target,"infection-replication",source,2); break;
                case 18: infection.Add(0,0,2); Record(root,actor,target,"infection-obstruction",source,2); break;
                case 14:
                    if(memory.TryRecord(lastAllyDamage,e=>e.Operation=="damage"))
                        Record(root,actor,actor,"memory-record",source,lastAllyDamage.Amount);
                    break;
                case 15:
                    if(memory.TryTake(0,out var remembered)) damage=(int)((long)remembered.Amount*70/100);
                    break;
                case 12: damage=180; break;
                case 13:
                    predictions.Schedule(p.Frame.Id,"enemy",Turn,2,300);
                    Record(root,actor,target,"prediction-scheduled",source,Turn+2);
                    break;
            }
            return damage;
        }

        // Settlement is diagnostic only; Expedition remains the owner of persistent HP.
        internal void TraceSettlement(int[] finalHp,string[] sources)
        {
            if(Enemy!=0 || finalHp==null || sources==null ||
                finalHp.Length!=Team.Length || sources.Length!=Team.Length || settlementTraced) return;
            settlementTraced=true;
            long root=BeginTrace("victory-settlement",Active,Active,"battle");
            var dispatcher=new EffectDispatcher(CommandEffectBudget,CommandEffectDepth);
            for(int i=0;i<Team.Length;i++)
            {
                int delta=finalHp[i]-Team[i].Hp;
                dispatcher.Dispatch("settlement:repair:"+i,null,()=>delta>0,
                    ()=>Record(root,i,i,"post-battle-repair",sources[i],delta),null);
            }
        }
        bool settlementTraced;

        readonly DelayedMechanismQueue delayedMechanisms=new DelayedMechanismQueue();
        readonly MechanismTriggerLedger mechanismTriggers=new MechanismTriggerLedger();
        internal bool End()
        {
            if(Over) return false;
            var target=Front;
            bool shieldBreakRefund=false;
            string shieldBreakSource=null;
            long root=BeginTrace("end-turn",EnemyTarget,Active,"enemy");
            var dispatcher=new EffectDispatcher(CommandEffectBudget,CommandEffectDepth);
            // Isolated IRIS policy: erosion ticks before enemy action, 10 damage per stack.
            if(infection.Erosion>0)
            {
                int actual=(int)Math.Min(Enemy,10L*infection.Erosion);
                Enemy-=actual;
                int owner=Array.FindIndex(Team,p=>p.Frame.Mechanism==NativeMechanism.Infection);
                if(owner>=0) Team[owner].DamageDealt+=actual;
                Record(root,owner,EnemyTarget,"infection-tick","protocol:erosion",actual);
                if(Enemy==0) { Record(root,owner,EnemyTarget,"victory","battle",0); return true; }
            }
            dispatcher.Dispatch("enemy:attack",null,null,()=>{
            int shieldBefore=target.Shield;
            int absorbed=Math.Min(Intent,target.Shield);
            target.Shield-=absorbed;
            shieldBreakRefund=target.ShieldEvents.Refund(shieldBefore,absorbed);
            shieldBreakSource=target.ShieldEvents.Source;
            Record(root,EnemyTarget,Active,"shield-absorbed","enemy",absorbed);
            Record(root,EnemyTarget,Active,"damage","enemy",Math.Min(target.Hp,Intent-absorbed));
            target.Blocked+=absorbed;
            int oldImpact=target.Resource;
            if(target.Frame.Mechanism==NativeMechanism.Impact) target.Resource=Math.Min(target.ResourceMax,target.Resource+absorbed);
            if(target.Resource!=oldImpact) Record(root,Active,Active,"resource","protocol:impact",target.Resource-oldImpact);
            target.Hp=Math.Max(0,target.Hp-Intent+absorbed);
            Log=$"敌方攻击 {Intent}   /   护盾吸收 {absorbed}   /   损失 {Intent-absorbed} 完整度";
            if(target.Hp>0)
            {
                int counter=Math.Min(Enemy,target.ShieldEvents.CounterDamage(absorbed));
                if(counter>0){Enemy-=counter;target.DamageDealt+=counter;Record(root,Active,EnemyTarget,"shield-counter",target.ShieldEvents.Source,counter);}
            }
            if(target.Hp==0)
            {
                Record(root,EnemyTarget,Active,"death","enemy",0);
                Active=1-Active;
                if(!Over) Record(root,1-Active,Active,"forced-swap","command",0);
            }
            },null);
            if(Enemy==0){Record(root,Active,EnemyTarget,"victory","battle",0);return true;}
            if(Over) { Record(root,EnemyTarget,Active,"defeat","battle",0); return true; }
            dispatcher.Dispatch("turn:reset",null,null,()=>{
            Turn++;
            relays.Clear();
            long start=Record(root,Active,Active,"turn-start","command",Turn);
            int oldEnergy=Energy;
            Energy=4;
            SharedRefundWh=0;
            if(shieldBreakRefund && target.Hp>0){Energy++;SharedRefundWh++;Record(start,Active,Active,"shield-break-refund",shieldBreakSource,1);}
            Record(start,Active,Active,"energy-reset","command",Energy-oldEnergy);
            for(int i=0;i<Team.Length;i++)
            {
                var p=Team[i];
                dispatcher.Dispatch("turn:pilot:"+i,null,null,()=>{
                int oldShield=p.Shield, oldHeat=p.Heat, oldRefunds=p.Refunds;
                bool wasField=p.Field, wasLocked=p.LockedUntil>=Turn-1;
                var oldCards=p.Hand.FindAll(c=>!c.Temporary && !c.Properties.Has(InstructionTrait.Transient) && !c.Properties.Has(InstructionTrait.Retain)).ToArray();
                int[] oldHand=Array.ConvertAll(oldCards,c=>c.Id);
                int carried=p.Hp>0?p.ShieldEvents.Carry(oldShield):0;
                p.Shield=carried;p.Generated=p.Refunds=0;
                p.ShieldEvents.Clear();
                if(wasField && p.ActiveFieldMode==6 && p.Hp>0)
                {
                    int gain=Math.Min(Math.Min(3,oldCards.Length),Math.Max(0,p.ResourceMax-p.Resource));
                    p.Resource+=gain;Record(start,i,i,"field-discard",p.ActiveFieldSource,gain);
                }
                p.Field=false;p.ActiveFieldMode=0;p.FieldActual=0;p.ActiveFieldSource=null;
                p.Heat=Math.Max(0,p.Heat-(wasLocked?30:p.Dissipation));
                p.Deal(rng,false);
                if(p.Hp>0)
                {
                    foreach(var program in p.Timed.Snapshot())
                    {
                    int amount=0;
                    switch(program.Kind)
                    {
                        case TimedProgramKind.Recursion:p.Recursive=true;amount=1;break;
                        case TimedProgramKind.DiscardBlades:
                            if(oldCards.Length>0){amount=Math.Min(2,p.ResourceMax-p.Resource);p.Resource+=amount;}break;
                        case TimedProgramKind.Repair:amount=Math.Min(50,p.MaxHp-p.Hp);p.Hp+=amount;break;
                        case TimedProgramKind.Cooling:amount=Math.Min(10,p.Heat);p.Heat-=amount;break;
                        case TimedProgramKind.Impact:amount=Math.Min(50,p.ResourceMax-p.Resource);p.Resource+=amount;break;
                    }
                    Record(start,i,i,"timed-"+program.Kind,program.Source,amount);
                    }
                    p.Timed.Advance();
                }
                if(p.Programs.Layers>0 && p.Hp>0){int beforeHeat=p.Heat,beforeShield=p.Shield;int generated=p.Programs.Tick(p,Turn);Record(start,i,i,"program-resource","program:blade-field",generated);if(p.Heat!=beforeHeat)Record(start,i,i,"program-heat","program:blade-field",p.Heat-beforeHeat);if(p.Shield!=beforeShield)Record(start,i,i,"program-shield","program:blade-field",p.Shield-beforeShield);}
                if(p.Hp>0 && p.Programs.Layers>0)
                {
                    int gain=p.Programs.OnEvent(p,BladeProgramMode.Discard,Array.FindAll(oldCards,c=>c.Id>=0 && c.Id<8).Length);
                    if(gain>0)Record(start,i,i,"program-discard","program:blade-field",gain);
                    if(p.Programs.Mode==BladeProgramMode.Energy && SharedRefundWh<2 && p.Programs.TakeEnergy()>0){Energy++;SharedRefundWh++;Record(start,i,i,"program-refund","program:blade-field",1);}
                    if(p.Programs.Mode==BladeProgramMode.Spawn && p.Hand.Count<6 && !p.Hand.Exists(x=>x.Id==1100+i)){p.Hand.Add(new Card(1100+i,0,false,false,false,false){Temporary=true});Record(start,i,i,"temporary-card","program:blade-field",1);}
                }
                if(oldShield!=0) Record(start,i,i,"shield-reset","turn",carried-oldShield);
                if(oldRefunds!=0) Record(start,i,i,"refund-reset","turn",-oldRefunds);
                if(wasField) Record(start,i,i,"field-expired","turn",0);
                if(oldHeat!=p.Heat)
                {
                    Record(start,i,i,"heat","turn",p.Heat-oldHeat);
                    if(p.Frame.Mechanism==NativeMechanism.Thermal) thermal.Record(Turn,oldHeat,p.Heat);
                }
                if(wasLocked && p.LockedUntil<Turn) Record(start,i,i,"cooldown-ended","turn",0);
                foreach(int id in oldHand) Record(start,i,i,"discard","card:"+id,1);
                foreach(var discarded in oldCards)
                {
                    if(p.Hp<=0 || !discarded.DiscardBlades || p.Resource>=p.ResourceMax || !mechanismTriggers.TryFire(Turn,i,"blade.discard"))continue;
                    int before=p.Resource;
                    p.Resource=Math.Min(p.ResourceMax,p.Resource+2);
                    Record(start,i,i,"discard-resource",discarded.DiscardSource,p.Resource-before);
                }
                foreach(var card in p.Hand) Record(start,i,i,"draw","card:"+card.Id,1);
                },null);
            }
            foreach(var payload in delayedMechanisms.TakeDue(Turn))
            {
                if(Enemy==0)break;
                var owner=Team[payload.Owner];if(owner.Hp<=0)continue;
                if(payload.Repair>0){int repaired=Math.Min(payload.Repair,owner.MaxHp-owner.Hp);owner.Hp+=repaired;Record(start,payload.Owner,payload.Owner,"delayed-repair",payload.Source,repaired);continue;}
                if(payload.Shield>0){owner.Shield+=payload.Shield;Record(start,payload.Owner,payload.Owner,"delayed-shield",payload.Source,payload.Shield);continue;}
                if(payload.Resource>0)
                {int gained=Math.Min(payload.Resource,Math.Max(0,owner.ResourceMax-owner.Resource));owner.Resource+=gained;Record(start,payload.Owner,payload.Owner,"delayed-resource",payload.Source,gained);continue;}
                int actual=Math.Min(Enemy,payload.Damage);Enemy-=actual;owner.DamageDealt+=actual;
                Record(start,payload.Owner,EnemyTarget,"delayed-damage",payload.Source,actual);
                if(Enemy==0)Record(start,payload.Owner,EnemyTarget,"victory","battle",0);
            }
            foreach(var prediction in predictions.TakeDue(Turn))
            {
                if(Enemy==0) break;
                // Test policy: resolve at turn start even while the source is in the rear.
                int owner=Array.FindIndex(Team,p=>p.Frame.Id==prediction.Source);
                if(owner<0 || Team[owner].Hp==0) continue;
                int actual=Math.Min(Enemy,prediction.Damage);
                Enemy-=actual; Team[owner].DamageDealt+=actual;
                Record(start,owner,EnemyTarget,"prediction-damage",prediction.Source,actual);
                if(Enemy==0) Record(start,owner,EnemyTarget,"victory","battle",0);
            }
            },null);
            return true;
        }
    }
}
