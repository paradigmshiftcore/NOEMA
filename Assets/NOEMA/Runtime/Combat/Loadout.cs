using System;
using System.Collections.Generic;
using System.Linq;

namespace NOEMA.Combat
{
    // 演示版固定两组 AI / Frame。每组只读取已归档给该 AI 的实例。
    internal sealed class Loadout
    {
        readonly int owner;
        internal string AiId=>owner==0?"AI-07":"AI-01";
        readonly List<Chip> inventory;
        internal readonly int[] Native;
        internal int Profile {get;private set;}
        internal static readonly string[] Profiles={"自由","递归","精简","恒温"};
        static readonly Mod[][] Kits={
            new[]{Mod.Boost,Mod.Echo,Mod.Copy,Mod.Trim},
            new[]{Mod.Boost,Mod.Echo,Mod.Copy,Mod.Regen},
            new[]{Mod.Boost,Mod.Copy,Mod.Trim,Mod.Cool},
            new[]{Mod.Boost,Mod.Cool,Mod.Power,Mod.Regen}
        };

        // 出战前切换试用配置。只替换本局借用的四个初始实例。
        internal bool SelectProfile(int index)
        {
            if(index<0 || index>=Kits.Length || Profile==index) return false;
            foreach(var c in Owned) { c.Equipped=false; c.Target=-1; }
            Profile=index;
            for(int i=0;i<4;i++)
            {
                int key=owner*4+i;
                inventory[key]=new Chip(Kits[index][i]){Owner=owner,Stored=true,Serial=key};
            }
            return true;
        }

        internal bool Permitted(Mod type)
        {
            if(Profile==0) return true;
            if(type==Mod.Trim) return Profile==2;
            if(type==Mod.Copy) return Profile!=3;
            if(type==Mod.Echo) return Profile==1;
            if(type==Mod.Power) return Profile==3;
            return true;
        }
        internal int Tuning {get;private set;}
        internal Loadout(int index,List<Chip> source)
        {
            owner=index;
            inventory=source;
            Native=index==0?new[]{0,1,0,2,3,4,5,1}:new[]{6,7,8,9,10,11,6,11};
        }
        readonly int[] ranks=new int[3];
        internal int Capacity=>48+8*ranks[0];
        internal int BasePower=>60-5*ranks[1];
        internal int AttackBonus=>5*ranks[2];
        internal int Rank(int index)=>ranks[index];
        internal bool Train(int index)
        {
            if(index<0 || index>=ranks.Length || ranks[index]>=3) return false;
            ranks[index]++;
            return true;
        }
        internal IEnumerable<Chip> Owned=>inventory.Where(c=>c.Stored && c.Owner==owner);
        internal IEnumerable<Chip> Live=>Owned.Where(c=>c.Equipped);
        internal bool TrialExempt;
        internal int Storage=>Owned.Where(c=>!TrialExempt || c.Serial>=8).Sum(c=>c.GB);
        internal int Power=>BasePower+Live.Sum(c=>c.Watts);
        readonly int[] hardware=new int[5];
        readonly List<int> priority=new List<int>();
        internal int Supply=>(Tuning==1?112:96)+30*hardware[0];
        internal int MaxHp=>1000+200*hardware[3];
        internal int ResourceMax=>owner==0?12+3*hardware[4]:500+100*hardware[4];
        internal int HardwareRank(int i)=>hardware[i];
        internal bool UpgradeHardware(int i)
        {
            if(i<0 || i>=hardware.Length || hardware[i]>=3) return false;
            hardware[i]++;
            return true;
        }

        internal int[] Opening()
        {
            return priority.Concat(Enumerable.Range(0,Native.Length)).Distinct().Where(id=>!Removed(id)).Take(3).ToArray();
        }
        internal bool Prioritize(int id)
        {
            if(id == -1) { priority.Clear(); return true; }
            if(id<0 || id>=Native.Length || Removed(id)) return false;
            var current=Opening();
            priority.Clear();
            priority.Add(id);
            priority.AddRange(current.Where(n=>n!=id).Take(2));
            return true;
        }
        internal int Limit=>(Tuning==2?120:100)+10*hardware[1];
        internal int Cooling=>(Tuning==3?20:12)+5*hardware[2];
        internal int Healing=>Live.Where(c=>c.Type==Mod.Regen).Sum(c=>50+c.Value*10);
        internal bool Tune(int value)
        {
            if(value<0 || value>3 || value==Tuning || Power>(value==1?112:96)+30*hardware[0]) return false;
            Tuning=value;
            return true;
        }
        internal static string Effect(Chip chip,int who)
        {
            int n=chip.Value;
            switch(chip.Type)
            {
                case Mod.Boost: return who==0?$"生成额外 {2+n} 把飞剑":$"防御协议额外获得 {50+n*15} 盾";
                case Mod.Echo: return (who==0?"追加剑击 ":"反制增伤 ")+(50+n*5)+"%";
                case Mod.Copy: return "加入一张无强化的原生副本";
                case Mod.Trim: return "移除该牌，卸载后恢复";
                case Mod.Regen: return $"胜利后恢复 {50+n*10} 完整度";
                case Mod.Cool: return $"正温升降低 {Math.Min(95,50+n*4)}%";
                default:return (who==0?"回收协议":"紧急散热")+$"返 {1+n/4} Wh，额外降温 {n}°C";
            }
        }

        internal bool Removed(int id)=>Live.Any(c=>c.Target==id && c.Type==Mod.Trim);
        internal string Check(Chip c,int id)
        {
            if(!Permitted(c.Type)) return "当前试用架构不兼容"; 
            if(!Owned.Contains(c)) return "请先归档给当前 AI";
            if(c.Equipped) return "请先卸载";
            if(Power+c.Watts>Supply) return "供电不足，可改造供电或卸载其他 MOD";
            if(c.Type==Mod.Regen) return Live.Any(t=>t.Type==Mod.Regen)?"已搭载自我修复":"";
            if(id<0 || id>=Native.Length) return "请选择原生指令";
            int code=Native[id];
            if(definitionSlots.ContainsKey(id) && (c.Type==Mod.Boost || c.Type==Mod.Echo || c.Type==Mod.Power)) return "数据指令尚未声明此 MOD 兼容性";
            if(Removed(id)) return "该指令已剔除";
            if(Live.Any(t=>t.Target==id && t.Type==c.Type)) return "该牌已有同类 MOD";
            if(c.Structural && Live.Count(t=>t.Structural)>=2) return "结构槽已满（2）";
            if(c.Type==Mod.Trim)
            {
                if(Live.Any(t=>t.Target==id)) return "请先卸载此牌的其他 MOD";
                var kept=Deck().Where(t=>t.Id!=id).ToList();
                if(kept.Count<6) return "至少保留 6 张牌";
                if(!kept.Any(t=>t.Id<8 && Battle.Attack(t))) return "必须保留攻击牌";
                if(owner==0 && !kept.Any(t=>t.Id<8 && t.Code==0)) return "必须保留剑影生成";
            }
            if(!c.Structural && Live.Count(t=>!t.Structural && t.Target==id)>=2) return "单张指令最多搭载两个技能 MOD";
            if(c.Type==Mod.Boost && code!=0 && code!=6) return "仅兼容剑影生成或防御协议";
            if(c.Type==Mod.Echo && code!=1 && code!=7) return "仅兼容万象归一或反制执行";
            if(c.Type==Mod.Power && code!=5 && code!=10) return "仅兼容回收协议或紧急散热";
            if(c.Type==Mod.Cool && NativeCard(id).Heat<=0) return "只能优化发热指令";
            return "";
        }

        // 数据定义可替换原生槽位，槽位ID保持稳定，复制始终重新实例化。
        readonly Dictionary<int,string> definitionSlots=new Dictionary<int,string>();
        CardCatalog catalog;
        internal bool BindDefinition(int slot,CardCatalog source,string key)
        {
            if(slot<0 || slot>=Native.Length || source==null || Live.Any(c=>c.Target==slot)) return false;
            if(catalog!=null && catalog!=source) return false;
            if(!source.Contains(key)) return false;
            catalog=source; definitionSlots[slot]=key; return true;
        }
        internal Card NativeCard(int id)=>CreateNative(id,id);
        Card CreateNative(int slot,int instanceId)=>definitionSlots.TryGetValue(slot,out var key)?
            catalog.Create(key,instanceId):new Card(instanceId,Native[slot],false,false,false,false);
        // 先编译数值，再编译温度；顺序不依赖归档列表排列。
        internal Card Compile(int id)
        {
            var card=NativeCard(id);
            var modules=Live.Where(t=>t.Target==id && !t.Structural).OrderBy(t=>t.Type).ThenBy(t=>t.Serial).ToArray();
            foreach(var c in modules)
            {
                switch(c.Type)
                {
                    case Mod.Boost: card.Extra=owner==0?2+c.Value:50+c.Value*15; break;
                    case Mod.Echo: card.Repeat=50+c.Value*5; break;
                    case Mod.Power: card.Refund=1+c.Value/4; break;
                }
            }
            // 保留原有冷却先于返电降温的常见顺序，固定为确定性规则。
            foreach(var c in modules.Where(t=>t.Type==Mod.Cool))
                card.Heat=(card.Heat*(100-Math.Min(95,50+c.Value*4))+99)/100;
            foreach(var c in modules.Where(t=>t.Type==Mod.Power)) card.Heat-=c.Value;
            foreach(var c in modules) card.Effects+="  "+Effect(c,owner);
            return card;
        }

        internal List<Card> Deck()
        {
            var cards=new List<Card>();
            for(int id=0;id<Native.Length;id++) if(!Removed(id)) cards.Add(Compile(id));
            foreach(var c in Live.Where(t=>t.Type==Mod.Copy))
                cards.Add(CreateNative(c.Target,100+c.Serial));
            return cards;
        }
    }
}






