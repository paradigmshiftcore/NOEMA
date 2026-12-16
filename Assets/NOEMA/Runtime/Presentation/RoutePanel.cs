using UnityEngine;
using NOEMA.Dive;
using NOEMA.Combat;
using System.Linq;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        string Health(int i)=>Frames[i]+"     "+game.Hp[i]+" / "+game.Builds[i].MaxHp+(game.Lead==i?"    首发":"");

        string selectedNode;
        Expedition mapSession;
        static readonly string[] NodeDescriptions={"普通战斗，胜利后进入奖励流程。","高危战斗，进入前检查机体状态。","意识事件，进入后选择处理方式。","修复机体完整度。","调整模块与机体配置。","深层核心，首领战。"};
        void Map()
        {
            if(mapSession!=game) { mapSession=game; selectedNode=null; }
            Text(44,119,"回声深井 / 路线规划",29,White,780,48);
            Text(880,119,$"深度 {game.Depth} / 首领 {game.Sector*7+7}",20,Gold,356,48);
            Text(44,191,Health(0),18,Mint);
            Text(483,191,Health(1),18,Mint);
            Text(958,191,$"胜利   {game.Wins}    /    MOD   {game.Chips.Count(c=>c.Equipped)}",18,Gold);
            Text(44,229,"青色：可进入    灰色：未开放    已过：已完成    金色：首领",16,Soft);
            Box(120,389,1040,2,Edge);
            for(int i=0;i<7;i++)
            {
                int x=44+i*172;
                Text(x,256,"LAYER   "+(game.Sector*7+i+1).ToString("D2"),15,Soft);
                var second=Run.Domain.Find(i+"b");
                if(second!=null)
                {
                    Box(x+76,350,2,98,Edge);
                    if(Node(second,x,405)) return;
                }
                if(Node(Run.Domain.Find(i+"a"),x,second==null?357:308)) return;
            }
            var selected=string.IsNullOrEmpty(selectedNode)?null:Run.Domain.Find(selectedNode);
            if(selected!=null)
            {
                Box(44,482,900,112,Panel);
                Text(60,490,Names[(int)selected.Type],21,Mint,260);
                Text(60,530,NodeDescriptions[(int)selected.Type],16,Soft,600);
                if(Button(720,520,208,"进入节点",true,Run.CanEnter(selected.Id)))
                { selectedNode=null; Do(selected.Id); return; }
            }
            if(game.Modern && Button(968,505,268,"查看机体与卡组")) { SelectPilot(game.Lead); inspecting=true; return; }
            if(selected==null) Text(44,515,"选择节点查看详情；战后不会自动恢复完整度。",18,Soft);
            if(game.Modern && !game.Chips.Any(c=>!c.Stored) && game.Shield==0)
            {
                Text(44,610,ArchiveSummary(game),18,Gold);
                return;
            }
            Text(44,568,game.Shield>0?$"下一战首发护盾   +{game.Shield}":"待归档    /    "+(game.Chips.Any(c=>!c.Stored)?string.Join("    ",game.Chips.Where(c=>!c.Stored).Select(c=>c.Name)):"暂无"),18,Gold);
        }

        bool Node(NodeDefinition n,int x,int y)
        {
            if(n==null) return false;
            bool can=Run.CanEnter(n.Id);
            bool cleared=Run.Cleared.Contains(n.Id);
            Box(x,y,160,66,selectedNode==n.Id?Edge:Panel);
            Box(x,y,160,3,(int)n.Type==Names.Length-1?Gold:can?Mint:Edge);
            Text(x,y+6,Names[(int)n.Type],18,can?Mint:cleared?Soft:White,160,30,true);
            Text(x,y+35,cleared?"已完成":can?"可进入":"未开放",14,Soft,160,24,true);
            if(GUI.Button(new Rect(x,y,160,66),GUIContent.none,GUIStyle.none)) selectedNode=n.Id;
            return false;
        }

        Battle reviewedFight;
        void BattleSettlement()
        {
            var fight=game.LastFight;
            Text(44,119,fight.Enemy==0?"战斗胜利 / 战斗报告":"战斗失败 / 战斗报告",32,fight.Enemy==0?Mint:Red,1100,52);
            Text(44,185,$"战斗回合 {fight.Turn}    敌方损伤 {fight.MaxHp-fight.Enemy} / {fight.MaxHp}",21,White);
            for(int i=0;i<2;i++)
            {
                var p=fight.Team[i]; int x=44+i*600;
                Box(x,250,576,290,Panel);
                Text(x+24,270,p.Frame.Name+" / "+p.Frame.Id,25,Accent(i));
                Text(x+24,325,$"出牌次数 {p.CardsPlayed}    有效伤害 {p.DamageDealt}",20,White);
                Text(x+24,375,$"抵挡伤害 {p.Blocked}",20,Soft);
                Text(x+24,425,$"战斗结束完整度 {p.Hp} / {p.MaxHp}",20,White);
                Bar(x+24,472,528,p.Hp,p.MaxHp,Mint);
                Text(x+24,490,$"结算后完整度 {game.Hp[i]}",18,Soft);
            }
            if(Button(932,590,304,"继续",true)) { reviewedFight=fight; }
        }

        void Rewards()
        {
            if(game.LastFight!=null && reviewedFight!=game.LastFight && !game.At(Kind.Event))
            { BattleSettlement(); return; }
            if(game.Modern) { ArchiveRewards(); return; }
            Text(44,122,game.At(Kind.Event)?"数据回收成功":"战斗胜利",32,Mint,1100,52);
            Text(44,199,"选择一枚 MOD 放入待归档区。仅在重构节点归档并搭载后生效，本局结束时清空。",18,Soft);
            for(int i=0;i<3;i++)
            {
                var c=game.Offers[i];
                int x=44+403*i;
                Box(x,278,386,286,Panel);
                Box(x,278,386,4,Mint);
                Text(x+20,306,c.Name,24,White);
                if(game.Modern)
                {
                    Text(x+20,354,"白夜    "+(game.Builds[0].Permitted(c.Type)?Loadout.Effect(c,0):"当前架构不兼容"),15,Soft,355);
                    Text(x+20,386,"艾吉斯    "+(game.Builds[1].Permitted(c.Type)?Loadout.Effect(c,1):"当前架构不兼容"),15,Soft,355);
                }
                else Text(x+20,361,c.Detail,17,Soft,350,60);
                Text(x+20,425,$"{c.GB} GB     /     {c.Watts} W",17,Gold);
                if(Button(x+20,486,346,"收取",true)) { Do("take"+i); return; }
            }
            Text(44,599,Health(0)+"           "+Health(1),17,Soft);
        }

        void Encounter()
        {
            Text(44,138,"意识事件    /    遗落的数据匣",30,Mint,1100,50);
            Text(44,247,"一段受损的意识缓存仍在运转。你可以抽取其中的能量，也可以强行解码。",21,White);
            Text(44,315,Health(game.Lead),18,Soft);
            if(Button(44,418,530,"抽取能量    /    下一战首发获得 180 护盾",true)) Do("barrier");
            else if(Button(604,418,530,"强行解码    /    首发损失 80 完整度，选择 MOD",false,game.Hp[game.Lead]>80)) Do("salvage");
        }

        void Rest()
        {
            bool repair=game.At(Kind.Repair);
            Text(44,105,repair?"修复站":"重构站    /    白夜",28,Mint,700,45);
            if(!repair) Text(542,110,$"归档   {game.Storage} / 32 GB      供电   {game.Power} / 96 W",18,Gold);
            Text(44,169,Health(0),17,White);
            Text(451,169,Health(1),17,White);
            if(Button(998,163,238,"调整首发",false,game.Hp[1-game.Lead]>0)) Do("lead");
            if(repair)
            {
                Text(44,260,game.Repaired?"本次维修已完成。":"选择一台机体恢复 300 完整度，每站仅一次。",21,White);
                for(int i=0;i<2;i++)
                    if(Button(44+i*437,344,415,"修复    "+Frames[i],true,!game.Repaired && game.Hp[i]<game.Builds[i].MaxHp)) Do("fix"+i);
            }
            else
            {
                Text(44,222,"先归档，再搭载。相同类型只能生效一次。卸载释放供电，归档容量不变。",16,Soft);
                for(int i=0;i<game.Chips.Count;i++)
                {
                    var c=game.Chips[i];
                    int y=269+i*60;
                    Box(44,y,1192,54,Panel);
                    Text(60,y+9,c.Name,18,c.Equipped?Mint:White);
                    Text(238,y+9,c.Detail,16,Soft);
                    Text(680,y+9,$"{c.GB} GB   /   {c.Watts} W",16,Gold);
                    string label=!c.Stored?"归档":c.Equipped?"已搭载    /    卸载":"搭载";
                    if(!c.Stored && game.Storage+c.GB>32) label="容量不足";
                    else if(c.Stored && !c.Equipped && game.Power+c.Watts>96) label="供电不足";
                    else if(c.Stored && !c.Equipped && game.Chips.Any(t=>t.Type==c.Type && t.Equipped)) label="同类已搭载";
                    if(Button(998,y+5,218,label,!c.Equipped,label=="归档" || label=="搭载" || c.Equipped,44)) Do("chip"+i);
                }
            }
            if(Button(998,600,238,"返回地图",true)) Do("leave");
        }

        void BossGate()
        {
            if(game.LastFight!=null && reviewedFight!=game.LastFight)
            { settlementOpen=true; BattleSettlement(); return; }
            Text(44,127,$"第 {game.Depth} 层    /    首领已击破",33,Mint,1110,58);
            Text(44,214,$"下一个首领    第 {game.Depth+7} 层      ·      历史最深   {game.BestDepth} 层",21,White);
            Text(44,288,Health(0)+"          "+Health(1),18,Sky);
            Text(44,352,ArchiveSummary(game),18,Gold);
            Text(44,420,"继续深入将保留当前伤势、构筑和材料。主动回归后保留两人的 AI 档案。",18,Soft);
            if(Button(44,520,370,"继续深入    /    第 "+(game.Depth+1)+" 层",true)) Do("deeper");
            else if(Button(440,520,296,"主动回归")) Do("return");
        }

        void Report()
        {
            if(game.LastFight!=null && reviewedFight!=game.LastFight)
            { settlementOpen=true; BattleSettlement(); return; }
            bool won=Run.Status==Phase.Victory;
            Text(44,119,"深潜报告    /    01",18,Soft);
            Text(44,183,won?"核心已击破，成功回归":"信号中断，深潜失败",38,won?Mint:Red,1100,62);
            Text(44,292,$"通过节点   {game.Depth} 层          战斗胜利   {game.Wins}          总战斗回合   {game.Turns}",22,White);
            Text(44,357,Health(0)+"           "+Health(1),18,Soft);
            Text(44,420,"本局收集    /    "+(game.Chips.Count==(game.Modern?game.FirstReward:0)?"无":string.Join("   ",game.Chips.Skip(game.Modern?game.FirstReward:0).GroupBy(c=>c.Type).Select(g=>g.First().Name+" ×"+g.Count()))),18,Gold);
            Text(44,485,game.Modern?"已归档的奖励 MOD 和 AI 培养随人物保留，试用模块与本局搭载重置。":"旧版存档，开始新深潜可启用个人 AI 档案。",17,Soft);
            if(Button(44,558,310,"返回出战准备",true)) game=null;
        }
    }
}





