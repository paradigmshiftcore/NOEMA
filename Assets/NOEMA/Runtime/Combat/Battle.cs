using System;
using System.Collections.Generic;
using NOEMA.Core;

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

    internal enum TargetRule { Self, Ally, Enemy }
    // 每张指令绑定独立规则；新协议无需修改 Battle 的出牌分发。
    // 单命令效果执行预算，与诊断日志预算独立。
    internal sealed class EffectBudget
    {
        internal const int Limit=32, DepthLimit=4;
        internal int Used {get;private set;}
        internal bool TryEnter(int depth)
        {
            if(depth<0 || depth>DepthLimit || Used>=Limit) return false;
            Used++; return true;
        }
    }
    internal sealed class EffectResult
    {
        internal int Damage, Hits, OriginalHits;
        internal readonly List<Card> FollowUps=new List<Card>();
        internal readonly List<StatusGrant> StatusGrants=new List<StatusGrant>();
        internal readonly List<DelayRequest> Delays=new List<DelayRequest>();
        // 通用效果组合按声明顺序执行，不使用全局注册表。
        internal static Action<Card,Pilot,Pilot,EffectResult> Compose(params Action<Card,Pilot,Pilot,EffectResult>[] steps)
        {
            if(steps==null || Array.Exists(steps,x=>x==null)) throw new ArgumentException("Invalid effect steps");
            var copy=(Action<Card,Pilot,Pilot,EffectResult>[])steps.Clone();
            return (c,p,t,r)=>{foreach(var step in copy) step(c,p,t,r);};
        }
    }
    internal sealed class CardRule
    {
        internal readonly TargetRule Target;
        internal readonly bool Exhaust, InjuredOnly;
        internal readonly Func<Pilot,Pilot[],string> Check;
        internal readonly Action<Card,Pilot,Pilot,EffectResult> Apply;
        internal CardRule(TargetRule target,Action<Card,Pilot,Pilot,EffectResult> apply,
            Func<Pilot,Pilot[],string> check=null,bool exhaust=false,bool injuredOnly=false)
        {
            Target=target; Apply=apply ?? throw new ArgumentNullException(nameof(apply));
            Check=check ?? ((p,t)=>""); Exhaust=exhaust; InjuredOnly=injuredOnly;
        }
    }
    internal static class NativeRules
    {
        static readonly Dictionary<int,CardRule> rules=new Dictionary<int,CardRule>
        {
            [0]=new CardRule(TargetRule.Self,(c,p,t,r)=>{
                int count=3+c.Extra;
                int extra=p.Field?(p.Generated+count)/3-p.Generated/3:0;
                p.Generated+=count; p.Resource=Math.Min(p.ResourceMax,p.Resource+count+extra);
            },(p,t)=>p.Resource>=p.ResourceMax?"飞剑已满":""),
            [1]=new CardRule(TargetRule.Enemy,(c,p,t,r)=>{
                r.OriginalHits=p.Resource; r.Hits=p.Resource+p.Resource*c.Repeat/100;
                r.Damage=r.Hits*35; p.Resource=p.Recursive?p.Resource/2:0; p.Recursive=false;
            },(p,t)=>p.Resource==0?"需要飞剑":""),
            [2]=new CardRule(TargetRule.Self,(c,p,t,r)=>p.Recursive=true,(p,t)=>p.Recursive?"已生效":""),
            [3]=new CardRule(TargetRule.Ally,(c,p,t,r)=>{p.Resource-=3;t.Shield+=150;},(p,t)=>p.Resource<3?"需要 3 剑":""),
            [4]=new CardRule(TargetRule.Self,(c,p,t,r)=>{p.Field=true;p.Generated=0;},exhaust:true),
            [5]=new CardRule(TargetRule.Self,(c,p,t,r)=>p.Resource-=2,(p,t)=>p.Resource<2?"需要 2 剑":""),
            [6]=new CardRule(TargetRule.Ally,(c,p,t,r)=>t.Shield+=150+c.Extra),
            [7]=new CardRule(TargetRule.Enemy,(c,p,t,r)=>{r.Damage=p.Resource+p.Resource*c.Repeat/100;p.Resource=0;},(p,t)=>p.Resource==0?"需要冲击":""),
            [8]=new CardRule(TargetRule.Self,(c,p,t,r)=>p.Resource=Math.Min(p.ResourceMax,p.Resource+100)),
            [9]=new CardRule(TargetRule.Ally,(c,p,t,r)=>{p.Resource-=50;t.Hp=Math.Min(t.MaxHp,t.Hp+100);},
                (p,t)=>p.Resource<50 || Array.TrueForAll(t,x=>x.Hp==0 || x.Hp==x.MaxHp)?"需损伤及 50 冲击":"",injuredOnly:true),
            [10]=new CardRule(TargetRule.Self,(c,p,t,r)=>{}),
            [11]=new CardRule(TargetRule.Enemy,(c,p,t,r)=>r.Damage=80)
        };
        internal static CardRule Get(int code)=>rules[code];
    }

    // 数据定义与运行时实例分离；定义不保存战斗中的可变状态。
    internal enum EffectOperation { Damage, Shield, Heal, GainResource, SpendResource, Status }
    [Serializable]
    internal sealed class EffectSpec
    {
        [UnityEngine.Tooltip("效果类型")] public EffectOperation Operation;
        [UnityEngine.Tooltip("效果数值")] public int Amount;
        [UnityEngine.Tooltip("状态叠层上限")] public int Cap=1;
        [UnityEngine.Tooltip("状态持续回合")] public int Duration=1;
        [UnityEngine.Tooltip("稳定状态键")] public string StatusKey;
        [UnityEngine.Tooltip("作用于目标而非来源")] public bool ToRecipient;
        internal Action<Card,Pilot,Pilot,EffectResult> Compile()
        {
            int amount=Amount, cap=Cap, duration=Duration;
            string key=StatusKey;
            bool recipient=ToRecipient;
            if(amount<0) throw new ArgumentException("Negative effect amount");
            switch(Operation)
            {
                case EffectOperation.Damage: return (c,p,t,r)=>r.Damage=checked(r.Damage+amount);
                case EffectOperation.Shield: return (c,p,t,r)=>{var x=recipient?t:p;if(x!=null)x.Shield=checked(x.Shield+amount);};
                case EffectOperation.Heal: return (c,p,t,r)=>{var x=recipient?t:p;if(x!=null)x.Hp=(int)Math.Min(x.MaxHp,(long)x.Hp+amount);};
                case EffectOperation.GainResource: return (c,p,t,r)=>p.Resource=(int)Math.Min(p.ResourceMax,(long)p.Resource+amount);
                case EffectOperation.SpendResource: return (c,p,t,r)=>p.Resource-=amount;
                case EffectOperation.Status:
                    var grant=new StatusGrant(key,amount,cap,StatusLifetime.Turn,duration,recipient);
                    return (c,p,t,r)=>r.StatusGrants.Add(grant);
                default: throw new ArgumentException("Unknown effect operation");
            }
        }
    }
    [Serializable]
    internal sealed class CardDefinition
    {
        [UnityEngine.Tooltip("唯一且稳定的定义键")] public string Key;
        [UnityEngine.Tooltip("显示名称")] public string Name;
        [UnityEngine.Tooltip("卡牌描述")] public string Description;
        [UnityEngine.Tooltip("兼容旧系统的数字代码")] public int Code;
        [UnityEngine.Tooltip("共享电量消耗")] public int Cost;
        [UnityEngine.Tooltip("温度变化")] public int Heat;
        [UnityEngine.Tooltip("目标规则")] public TargetRule Target;
        [UnityEngine.Tooltip("使用后进入消耗牌堆")] public bool Exhaust;
        public List<EffectSpec> Effects=new List<EffectSpec>();
        internal Card Create(int instanceId)
        {
            if(string.IsNullOrWhiteSpace(Key) || string.IsNullOrWhiteSpace(Name) || Cost<0 ||
                Effects==null || Effects.Count==0 || Effects.Count>32 ||
                !Enum.IsDefined(typeof(TargetRule),Target))
                throw new ArgumentException("Invalid card definition");
            var steps=new List<Action<Card,Pilot,Pilot,EffectResult>>();
            int spend=0;
            foreach(var spec in Effects)
            {
                if(spec==null) throw new ArgumentException("Missing effect");
                steps.Add(spec.Compile());
                if(spec.Operation==EffectOperation.SpendResource) spend=checked(spend+spec.Amount);
                if(spec.Operation==EffectOperation.Damage && Target!=TargetRule.Enemy)
                    throw new ArgumentException("Damage requires enemy target");
                if(spec.ToRecipient && Target==TargetRule.Enemy &&
                    (spec.Operation==EffectOperation.Heal || spec.Operation==EffectOperation.Shield))
                    throw new ArgumentException("Invalid support target");
            }
            int required=spend;
            var rule=new CardRule(Target,EffectResult.Compose(steps.ToArray()),
                (p,t)=>p.Resource<required?"协议资源不足":"",exhaust:Exhaust);
            return new Card(instanceId,Code,Name,Description??"",Cost,Heat,rule,Key);
        }
    }

    internal sealed class CardCatalog
    {
        readonly Dictionary<string,CardDefinition> definitions=new Dictionary<string,CardDefinition>(StringComparer.Ordinal);
        internal bool Add(CardDefinition definition)
        {
            if(definition==null || string.IsNullOrWhiteSpace(definition.Key) || definitions.ContainsKey(definition.Key)) return false;
            definition.Create(0); // 注册前验证，拒绝无效定义。
            // 保存快照，避免外部修改定义影响后续实例。
            var snapshot=UnityEngine.JsonUtility.FromJson<CardDefinition>(UnityEngine.JsonUtility.ToJson(definition));
            definitions.Add(snapshot.Key,snapshot);
            return true;
        }
        internal bool Contains(string key)=>key!=null && definitions.ContainsKey(key);
        internal Card Create(string key,int instanceId)=>definitions[key].Create(instanceId);
    }

    internal sealed class Card
    {
        internal readonly int Id, Code, Cost;
        internal readonly CardRule Rule;
        internal readonly string DefinitionKey;
        internal int Heat, Extra, Repeat, Refund;
        internal string Effects="";
        internal string Description=>Info+(Effects==""?"":"   "+Effects);
        internal readonly string Name, Info;
        // 独立定义入口：不依赖旧版 12 张原生牌数组。
        internal Card(int id,int code,string name,string info,int cost,int heat,CardRule rule,string definitionKey=null)
        {
            if(cost<0) throw new ArgumentOutOfRangeException(nameof(cost));
            Id=id; Code=code; Name=name; Info=info; Cost=cost; Heat=heat;
            Rule=rule ?? throw new ArgumentNullException(nameof(rule));
            DefinitionKey=definitionKey??("native."+code);
        }
        internal Card(int id,int code,bool boost,bool echo,bool cool,bool power)
        {
            Extra=boost?2:0; Repeat=echo?50:0; Refund=power && code==5?1:0;
            Id=id;
            Code=code;
            Rule=NativeRules.Get(code);
            DefinitionKey="native."+code;
            Name=new[]{"剑影生成","万象归一","递归剑式","剑影护体","无限剑域","回收协议","防御协议","反制执行","冲击解析","装甲重构","紧急散热","重装打击"}[code];
            Cost=new[]{1,2,1,1,2,0,1,1,1,1,0,1}[code];
            Heat=new[]{8,cool?8:15,12,5,20,-10,8,12,8,5,-15,8}[code];
            Info=new[]{boost?"生成 5 把飞剑":"生成 3 把飞剑",echo?"全释放，每剑 35\n追加一半剑击":"释放所有飞剑\n每把造成 35 伤害","下次释放后\n保留一半飞剑","消耗 3 剑\n获得 150 护盾","本回合每生成 3 剑\n额外生成 1 剑 · 消耗",power?"消耗 2 剑\n返还 1 Wh":"消耗 2 剑\n降低温度","获得 150 护盾","清空冲击\n造成等量伤害","记录 100 冲击","消耗 50 冲击\n修复目标 100","立即降温 15°C","造成 80 伤害"}[code];
        }
    }

    internal sealed class StatusGrant
    {
        internal readonly string Key;
        internal readonly int Amount, Cap, Duration;
        internal readonly StatusLifetime Lifetime;
        internal readonly bool ToRecipient;
        internal StatusGrant(string key,int amount,int cap,StatusLifetime lifetime,int duration=1,bool toRecipient=false)
        {
            if(string.IsNullOrWhiteSpace(key) || amount<=0 || cap<=0 || duration<=0)
                throw new ArgumentException("Invalid status grant");
            Key=key; Amount=amount; Cap=cap; Lifetime=lifetime; Duration=duration; ToRecipient=toRecipient;
        }
    }
    internal enum StatusLifetime { Battle, Turn }
    internal sealed class ProtocolStatus
    {
        internal readonly string Key;
        internal readonly int Stacks, ExpiresAt;
        internal ProtocolStatus(string key,int stacks,int expiresAt)
        { Key=key; Stacks=stacks; ExpiresAt=expiresAt; }
    }
    // 状态容器只负责叠层与生命周期，不硬编码角色机制。
    internal sealed class StatusSet
    {
        readonly Dictionary<string,ProtocolStatus> values=new Dictionary<string,ProtocolStatus>(StringComparer.Ordinal);
        internal int Stacks(string key)=>values.TryGetValue(key,out var status)?status.Stacks:0;
        internal void Add(string key,int amount,int cap,int turn,StatusLifetime lifetime,int duration=1)
        {
            if(string.IsNullOrWhiteSpace(key) || amount<=0 || cap<=0 || duration<=0 || turn<1)
                throw new ArgumentException("Invalid status");
            int expiry=lifetime==StatusLifetime.Battle?int.MaxValue:checked(turn+duration);
            if(values.TryGetValue(key,out var old)) expiry=Math.Max(expiry,old.ExpiresAt);
            values[key]=new ProtocolStatus(key,(int)Math.Min(cap,(long)Stacks(key)+amount),expiry);
        }
        internal bool Consume(string key,int amount)
        {
            if(amount<=0 || !values.TryGetValue(key,out var old) || old.Stacks<amount) return false;
            if(old.Stacks==amount) values.Remove(key);
            else values[key]=new ProtocolStatus(key,old.Stacks-amount,old.ExpiresAt);
            return true;
        }
        internal void Expire(int turn)
        {
            var expired=new List<string>();
            foreach(var pair in values) if(pair.Value.ExpiresAt<=turn) expired.Add(pair.Key);
            foreach(var key in expired) values.Remove(key);
        }
    }

    internal sealed class Pilot
    {
        internal readonly StatusSet Statuses=new StatusSet();
        internal int DamageDealt,Blocked,CardsPlayed;
        internal int MaxHp=1000,ResourceMax;
        internal int Hp, Heat=35, Shield, Resource, LockedUntil, Refunds, Generated;
        internal bool Recursive, Field;
        // 独立协议状态：稳定字符串键，按机体隔离；不依赖 UI。
        readonly Dictionary<string,int> protocolState=new Dictionary<string,int>(StringComparer.Ordinal);
        internal int ProtocolValue(string key)=>protocolState.TryGetValue(key,out int value)?value:0;
        internal void SetProtocolValue(string key,int value)
        {
            if(string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Protocol key required",nameof(key));
            if(value==0) protocolState.Remove(key);
            else protocolState[key]=value;
        }
        internal int Limit=100, Dissipation=12, AttackBonus;
        internal readonly List<Card> Hand=new List<Card>(), Draw=new List<Card>(), Discard=new List<Card>(), Exhaust=new List<Card>();
        internal readonly bool Rei;
        internal Pilot(bool rei,int hp,HashSet<Mod> mods,Loadout build=null)
        {
            Rei=rei;
            ResourceMax=rei?12:500;
            Hp=hp;
            if(build!=null)
            {
                AttackBonus=build.AttackBonus;
                Limit=build.Limit;
                Dissipation=build.Cooling;
                MaxHp=build.MaxHp;
                ResourceMax=build.ResourceMax;
                var cards=build.Deck();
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

        internal void Deal(IRandomSource rng,bool first)
        {
            Discard.AddRange(Hand);
            Hand.Clear();
            if(Hp==0) return;
            while(Hand.Count<5)
            {
                if(Draw.Count==0)
                {
                    Draw.AddRange(Discard);
                    Discard.Clear();
                }
                if(Draw.Count==0) break;
                int index=first && Hand.Count<3 ? 0 : rng.Next(Draw.Count);
                Hand.Add(Draw[index]);
                Draw.RemoveAt(index);
            }
        }
    }

    // 每个命令独立预算；事件编号在战斗内单调递增。
    // 延迟指令保存来源与目标，不依赖当前前排。
    internal sealed class ScheduledCard
    {
        internal readonly int Owner, Target, DueTurn;
        internal readonly Card Card;
        internal ScheduledCard(int owner,int target,int dueTurn,Card card)
        { Owner=owner; Target=target; DueTurn=dueTurn; Card=card; }
    }
    internal sealed class DelayRequest
    {
        internal readonly Card Card;
        internal readonly int Turns;
        internal DelayRequest(Card card,int turns)
        {
            Card=card ?? throw new ArgumentNullException(nameof(card));
            if(turns<1 || turns>20) throw new ArgumentOutOfRangeException(nameof(turns));
            Turns=turns;
        }
    }

    // 响应规则只读取事件快照并提出指令请求，不直接修改战斗状态。
    internal sealed class ReactionRule
    {
        internal readonly string Key, Kind;
        internal readonly int Owner;
        internal readonly Func<CombatTrace,Card> Request;
        internal readonly Func<Pilot,bool> Condition;
        internal ReactionRule(string key,string kind,int owner,Func<CombatTrace,Card> request,Func<Pilot,bool> condition=null)
        {
            if(string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(kind) || owner<0 || owner>1)
                throw new ArgumentException("Invalid reaction rule");
            Condition=condition;
            Key=key; Kind=kind; Owner=owner; Request=request ?? throw new ArgumentNullException(nameof(request));
        }
    }
    internal sealed class CombatTrace
    {
        internal readonly int Id, Parent, Depth, Turn, Source, Target, CardId, Energy, Heat, Resource, EnemyHp;
        internal readonly int Cause;
        internal readonly string Kind;
        internal CombatTrace(int id,int parent,int depth,int turn,int source,int target,int cardId,string kind,int energy,int heat,int resource,int enemyHp,int cause=0)
        {
            Cause=cause;
            Id=id; Parent=parent; Depth=depth; Turn=turn; Source=source; Target=target;
            CardId=cardId; Kind=kind; Energy=energy; Heat=heat; Resource=resource; EnemyHp=enemyHp;
        }
    }

    // Demo 规则：单目标，共享电量，敌方攻击前排，护盾在敌方行动后清空。
    internal sealed class Battle
    {
        readonly SeedStream rng;
        readonly HashSet<Mod> mods;
        readonly int attack;
        internal readonly int MaxHp;
        internal readonly Pilot[] Team;
        internal readonly StatusSet EnemyStatuses=new StatusSet();
        internal int Enemy {get;private set;}
        internal int Turn {get;private set;}=1;
        internal int Energy {get;private set;}=4;
        internal int Active {get;private set;}
        internal Pilot Front => Team[Active];
        internal bool Over => Enemy==0 || (Team[0].Hp==0 && Team[1].Hp==0);
        internal int Intent => attack + (Turn%3==0 ? 65 : Turn%3==2 ? 25 : 0) + 10*((Turn-1)/4);
        internal string Log {get;private set;}
        internal int Hits {get;private set;}
        readonly List<CombatTrace> trace=new List<CombatTrace>();
        internal IReadOnlyList<CombatTrace> Trace => trace.AsReadOnly();
        internal const int EventBudget=64;
        int sequence, remaining, rootIndex;
        internal int RefundedThisTurn {get;private set;}
        readonly HashSet<int> automaticOwners=new HashSet<int>();
        readonly List<ScheduledCard> scheduled=new List<ScheduledCard>();
        readonly List<ReactionRule> reactions=new List<ReactionRule>();
        readonly List<CombatTrace> reactionEvents=new List<CombatTrace>();
        bool resolvingReactions;
        internal bool RegisterReaction(ReactionRule rule)
        {
            if(rule==null || reactions.Count>=32 || reactions.Exists(x=>x.Owner==rule.Owner && x.Key==rule.Key)) return false;
            reactions.Add(rule); return true;
        }
        internal bool RemoveReaction(int owner,string key)=>reactions.RemoveAll(x=>x.Owner==owner && x.Key==key)>0;
        internal int PendingCards=>scheduled.Count;
        internal const int ScheduleLimit=32;
        internal int EffectsExecuted {get;private set;}
        internal const int MaxEventDepth=4;
        internal const int TraceLimit=4096;
        int Record(string kind,int source,int target,int cardId,int parent=0,int cause=0)
        {
            if(parent==0)
            {
                // 保留完整命令链，避免无限深潜时日志无限增长。
                while(trace.Count>TraceLimit-EventBudget)
                {
                    int next=trace.FindIndex(1,e=>e.Parent==0);
                    trace.RemoveRange(0,next<0?trace.Count:next);
                }
                rootIndex=trace.Count;
                remaining=EventBudget;
            }
            int depth=0;
            if(parent!=0)
            {
                int index=trace.FindIndex(rootIndex,e=>e.Id==parent);
                if(index<0) throw new InvalidOperationException("Unknown combat parent");
                depth=trace[index].Depth+1;
                if(depth>MaxEventDepth) throw new InvalidOperationException("Combat event depth exceeded");
            }
            if(remaining<=0) throw new InvalidOperationException("Combat trace budget exceeded");
            remaining--;
            var p=Team[source==EnemyTarget?target:source];
            int id=++sequence;
            var entry=new CombatTrace(id,parent,depth,Turn,source,target,cardId,kind,Energy,p.Heat,p.Resource,Enemy,cause);
            trace.Add(entry);
            if(!resolvingReactions && reactions.Count>0) reactionEvents.Add(entry);
            return id;
        }


        internal Battle(uint seed,int hp,int damage,int lead,int rei,int aegis,HashSet<Mod> effects,int initialShield=0,Loadout[] builds=null)
        {
            mods=effects;
            rng=new SeedStream(seed);
            MaxHp=Enemy=hp;
            attack=damage;
            Team=new[]{new Pilot(true,rei,mods,builds?[0]),new Pilot(false,aegis,mods,builds?[1])};
            Active=Team[lead].Hp>0 ? lead : 1-lead;
            Front.Shield=initialShield;
            foreach(var p in Team) p.Deal(rng,true);
            Log="先生成飞剑再释放，或让艾吉斯防御后反击。";
        }

        internal bool Execute(string cmd)
        {
            var parts=cmd.Split('/');
            if(parts.Length==3 && parts[0]=="cast" && int.TryParse(parts[1],out int id) && int.TryParse(parts[2],out int target) && target>=0)
                return Play(id,target);
            if(cmd=="swap") return Swap();
            if(cmd=="end") return End();
            return cmd.StartsWith("play") && int.TryParse(cmd.Substring(4),out var card) && Play(card);
        }

        internal bool Swap()
        {
            if(Over || Team[1-Active].Hp<=0) return false;
            int source=Active;
            Active=1-Active;
            Record("Swap",source,Active,-1);
            Log="已切换前排，剩余电量由两人共享。";
            ResolveReactions();
            return true;
        }

        internal int EnemyCount=>Enemy>0?1:0;
        internal const int EnemyTarget=2;
        internal static bool Attack(Card c) => c.Rule.Target==TargetRule.Enemy;
        internal static bool Support(Card c) => c.Rule.Target==TargetRule.Ally;

        internal bool Accepts(Card c,int target)
        {
            if(c==null || !Front.Hand.Contains(c)) return false;
            if(Attack(c)) return target==EnemyTarget;
            if(target<0 || target>=Team.Length || Team[target].Hp<=0) return false;
            if(c.Rule.InjuredOnly && Team[target].Hp>=Team[target].MaxHp) return false;
            return Support(c) || target==Active;
        }

        internal string Block(Card c) => Block(c,Active);
        internal string Block(Card c,int owner)
        {
            var p=Team[owner];
            if(Over || p.Hp<=0 || !p.Hand.Contains(c)) return "不可用";
            if(p.LockedUntil>=Turn) return "冷却中";
            if(Energy<c.Cost) return "电量不足";
            return c.Rule.Check(p,Team);
        }

        internal bool Play(int id,int target=-1)
        {
            var p=Front;
            var c=p.Hand.Find(item=>item.Id==id);
            if(c==null || Block(c)!="") return false;
            if(target==-1) target=Attack(c)?EnemyTarget:Active;
            if(!Accepts(c,target)) return false;
            var recipient=target==EnemyTarget?null:Team[target];
            int root=Record("Cast",Active,target,c.Id);
            var budget=new EffectBudget();
            budget.TryEnter(0);
            p.CardsPlayed++;
            Energy-=c.Cost;
            p.Hand.Remove(c);
            (c.Rule.Exhaust ? p.Exhaust : p.Discard).Add(c);
            Record("Cost",Active,target,c.Id,root);
            var result=new EffectResult();
            c.Rule.Apply(c,p,recipient,result);
            Hits=result.Hits;
            int damage=Settle(c,p,result,Active,target,root,result.FollowUps.Count>0?9:0,true);
            // 自动指令不移动牌堆；每机体每回合一次，追加不得再次追加。
            foreach(var follow in result.FollowUps)
            {
                if(Over || automaticOwners.Contains(Active) || p.LockedUntil>=Turn ||
                    follow==null || follow.Cost>Energy || follow.Rule.Check(p,Team)!="") continue;
                int autoTarget=follow.Rule.Target==TargetRule.Enemy?EnemyTarget:
                    follow.Rule.Target==TargetRule.Self?Active:(target==EnemyTarget?Active:target);
                var autoRecipient=autoTarget==EnemyTarget?null:Team[autoTarget];
                if(autoRecipient!=null && (autoRecipient.Hp<=0 ||
                    (follow.Rule.InjuredOnly && autoRecipient.Hp>=autoRecipient.MaxHp))) continue;
                if(remaining<9 || !budget.TryEnter(1)) break;
                automaticOwners.Add(Active);
                Energy-=follow.Cost;
                int automatic=Record("AutomaticEffect",Active,autoTarget,follow.Id,root);
                Record("Cost",Active,autoTarget,follow.Id,automatic);
                var autoResult=new EffectResult();
                follow.Rule.Apply(follow,p,autoRecipient,autoResult);
                Settle(follow,p,autoResult,Active,autoTarget,automatic,0,false);
            }
            EffectsExecuted=budget.Used;
            Log=c.Name+"   /   "+(damage>0 ? (Hits>0?$"{Hits} 次命中   ·   ":"")+$"造成 {damage} 伤害" : c.Info.Replace("\n","，"));
            if(Support(c)) Log+=(recipient.Rei?"  →  白夜":"  →  艾吉斯");
            if(p.LockedUntil>=Turn) Log+="    过热！切换机体或等待冷却";
            ResolveReactions();
            return true;
        }

        // 手动和自动指令共用伤害与温度结算；反馈仅根指令执行。
        int Settle(Card c,Pilot p,EffectResult result,int owner,int target,int root,int reserve,bool allowFeedback)
        {
            int damage=result.Damage, originalHits=result.OriginalHits;
            int hits=result.Hits;
            foreach(var grant in result.StatusGrants)
            {
                var receiver=grant.ToRecipient?(target==EnemyTarget?null:Team[target]):p;
                if(grant.ToRecipient && target==EnemyTarget && Enemy>0)
                    EnemyStatuses.Add(grant.Key,grant.Amount,grant.Cap,Turn,grant.Lifetime,grant.Duration);
                else if(receiver!=null && receiver.Hp>0)
                    receiver.Statuses.Add(grant.Key,grant.Amount,grant.Cap,Turn,grant.Lifetime,grant.Duration);
            }
            if(allowFeedback)
                foreach(var delay in result.Delays)
                {
                    if(scheduled.Count>=ScheduleLimit) break;
                    int destination=delay.Card.Rule.Target==TargetRule.Enemy?EnemyTarget:
                        delay.Card.Rule.Target==TargetRule.Self?owner:(target==EnemyTarget?owner:target);
                    scheduled.Add(new ScheduledCard(owner,destination,checked(Turn+delay.Turns),delay.Card));
                }
            int effect=Record("Effect",owner,target,c.Id,root);
            if(allowFeedback && c.Refund>0 && RefundedThisTurn<2)
            {
                int refund=Math.Min(c.Refund,2-RefundedThisTurn);
                p.Refunds++; RefundedThisTurn+=refund; Energy+=refund;
                Record("Refund",owner,target,c.Id,root);
            }
            damage=Math.Max(0,damage*(100+p.AttackBonus)/100);
            if(hits>0)
            {
                // 保持总伤害的整数舍入规则；追加剑击不再触发追加。
                int batch=Record("SwordBatch",owner,target,c.Id,effect);
                int detailed=Math.Min(hits,Math.Max(0,remaining-3-reserve));
                for(int i=0;i<detailed;i++)
                {
                    int hitDamage=(int)((long)damage*(i+1)/hits-(long)damage*i/hits);
                    ApplyDamage(p,hitDamage);
                    Record(i<originalHits?"SwordHit":"AdditionalSwordHit",owner,target,c.Id,batch);
                }
                if(detailed<hits)
                {
                    ApplyDamage(p,damage-(int)((long)damage*detailed/hits));
                    Record("RemainingSwordHits",owner,target,c.Id,batch);
                }
            }
            else if(damage>0) ApplyDamage(p,damage);
            Record("Damage",owner,target,c.Id,root);
            p.Heat=Math.Max(0,p.Heat+c.Heat);
            if(p.Heat>=p.Limit) p.LockedUntil=Turn+2;
            Record("Heat",owner,target,c.Id,root);
            return damage;
        }

        void ApplyDamage(Pilot p,int damage)
        {
            p.DamageDealt+=Math.Min(Enemy,damage);
            Enemy=Math.Max(0,Enemy-damage);
        }

        // 到期时按插入顺序处理；条件不满足则取消，不免费执行或无限延期。
        // 按事件顺序、注册顺序响应；响应产生的事件不再次进入响应队列。
        void ResolveReactions()
        {
            var events=reactionEvents.ToArray();
            reactionEvents.Clear();
            if(Over || events.Length==0) return;
            resolvingReactions=true;
            try
            {
                foreach(var entry in events)
                {
                    foreach(var rule in reactions.ToArray())
                    {
                        if(Over) return;
                        if(rule.Kind!=entry.Kind || automaticOwners.Contains(rule.Owner)) continue;
                        var p=Team[rule.Owner];
                        if(p.Hp<=0 || p.LockedUntil>=Turn || (rule.Condition!=null && !rule.Condition(p))) continue;
                        var c=rule.Request(entry);
                        if(c==null || c.Cost>Energy || c.Rule.Check(p,Team)!="") continue;
                        int target=c.Rule.Target==TargetRule.Enemy?EnemyTarget:rule.Owner;
                        var recipient=target==EnemyTarget?null:p;
                        if(c.Rule.InjuredOnly && recipient!=null && recipient.Hp>=recipient.MaxHp) continue;
                        int root=Record("ReactionCast",rule.Owner,target,c.Id,cause:entry.Id);
                        automaticOwners.Add(rule.Owner);
                        Energy-=c.Cost;
                        Record("Cost",rule.Owner,target,c.Id,root);
                        var result=new EffectResult();
                        c.Rule.Apply(c,p,recipient,result);
                        Settle(c,p,result,rule.Owner,target,root,0,false);
                    }
                }
            }
            finally { resolvingReactions=false; }
        }

        void ResolveScheduled()
        {
            var due=scheduled.FindAll(x=>x.DueTurn<=Turn);
            scheduled.RemoveAll(x=>x.DueTurn<=Turn);
            foreach(var item in due)
            {
                if(Over) break;
                var p=Team[item.Owner];
                var c=item.Card;
                var recipient=item.Target==EnemyTarget?null:Team[item.Target];
                if(p.Hp<=0 || p.LockedUntil>=Turn || automaticOwners.Contains(item.Owner) ||
                    Energy<c.Cost || c.Rule.Check(p,Team)!="" ||
                    (recipient!=null && (recipient.Hp<=0 || (c.Rule.InjuredOnly && recipient.Hp>=recipient.MaxHp))))
                {
                    Record("ScheduledCancelled",item.Owner,item.Target,c.Id);
                    continue;
                }
                int root=Record("ScheduledCast",item.Owner,item.Target,c.Id);
                automaticOwners.Add(item.Owner);
                Energy-=c.Cost;
                Record("Cost",item.Owner,item.Target,c.Id,root);
                var result=new EffectResult();
                c.Rule.Apply(c,p,recipient,result);
                Settle(c,p,result,item.Owner,item.Target,root,0,false);
            }
        }

        internal bool End()
        {
            if(Over) return false;
            int owner=Active;
            int root=Record("EndTurn",EnemyTarget,owner,-1);
            var target=Front;
            int absorbed=Math.Min(Intent,target.Shield);
            target.Blocked+=absorbed;
            if(!target.Rei) target.Resource=Math.Min(target.ResourceMax,target.Resource+absorbed);
            target.Hp=Math.Max(0,target.Hp-Intent+absorbed);
            Log=$"敌方攻击 {Intent}   /   护盾吸收 {absorbed}   /   损失 {Intent-absorbed} 完整度";
            Record("EnemyAttack",EnemyTarget,owner,-1,root);
            if(target.Hp==0) Active=1-Active;
            if(Over) { reactionEvents.Clear(); return true; }
            ResolveReactions();
            if(Over) return true;
            Turn++;
            EnemyStatuses.Expire(Turn);
            Energy=4;
            RefundedThisTurn=0;
            automaticOwners.Clear();
            foreach(var p in Team)
            {
                p.Shield=p.Generated=p.Refunds=0;
                p.Field=false;
                p.Statuses.Expire(Turn);
                p.Heat=Math.Max(0,p.Heat-(p.LockedUntil>=Turn-1?30:p.Dissipation));
                p.Deal(rng,false);
            }
            Record("TurnStart",Active,Active,-1,root);
            ResolveScheduled();
            ResolveReactions();
            return true;
        }
    }
}






