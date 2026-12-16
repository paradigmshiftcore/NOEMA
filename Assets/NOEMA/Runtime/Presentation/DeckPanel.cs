using System.Linq;
using UnityEngine;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        int workPage,pileOwner=-1;
        static readonly string[] Tabs={"指令搭载","起手与卡组","硬件升级","AI 与 MOD 培养"};
        void WorkshopTabs()
        {
            for(int i=0;i<4;i++)
            {
                if(i>=2 && !game.At(Kind.Rebuild)) break;
                if(Button(222+i*176,22,166,Tabs[i],workPage==i,true,42))
                {
                    workPage=i;
                    training=i==3;
                    workshopHint="";
                }
            }
        }

        void OpeningPage(Loadout build,bool edit)
        {
            var start=build.Opening();
            var deck=build.Deck().OrderBy(c=>c.Id).ToList();
            Text(318,147,"固定起手    /    "+string.Join("    →    ",start.Select(id=>build.NativeCard(id).Name)),20,Mint);
            if(edit && Button(1070,147,163,"恢复默认",false,true,38)) Configure("first",-1);
            Text(318,193,edit?"点击置顶，将该牌移到第一位。前三张必抽，另两张随机。无强化副本只参与随机抽取。":"查看当前生效卡组。可在重构站调整起手顺序。",16,Soft);
            for(int i=0;i<deck.Count;i++)
            {
                Card item=deck[i];
                int y=241+i*38;
                int pos=System.Array.IndexOf(start,item.Id);
                bool copy=item.Id>=100;
                Box(318,y,915,35,pos>=0?Edge:Panel);
                Text(331,y,copy?"副本":pos<0?"随机":"起手 "+(pos+1),15,pos>=0?Mint:Soft);
                Text(410,y,item.Name,16,White);
                Text(530,y,$"{item.Cost} Wh   {item.Heat:+0;-0;0}°C",15,Gold);
                Text(660,y,item.Description.Replace("\n","，"),14,Sky,461);
                if(edit && !copy && Button(1127,y+2,96,pos==0?"首张":"置顶",false,pos!=0,31))
                { Configure("first",item.Id); return; }
            }
            Text(318,627,$"当前 {deck.Count} 张    ·    起手顺序仅影响首回合    ·    两名角色独立保存",16,Soft);
        }

        void HardwarePage(Loadout build)
        {
            Text(318,145,"本局硬件升级    /    "+Calls[pilot],22,Mint);
            Text(961,145,$"共享硬件元件    {game.Parts}",19,Gold);
            Text(318,194,"每次消耗 40 元件。升级上限不会修复损伤。普通战斗获得 40 元件，高危战斗获得 80。",17,Soft);
            string[] names={"供电上限","过热阈值","回合散热","完整度上限",pilot==0?"飞剑上限":"冲击上限"};
            int[] values={build.Supply,build.Limit,build.Cooling,build.MaxHp,build.ResourceMax};
            int[] increments={30,10,5,200,pilot==0?3:100};
            string[] units={" W","°C","°C","",""};
            for(int i=0;i<5;i++)
            {
                int y=250+i*73;
                int rank=build.HardwareRank(i);
                Box(318,y,915,63,Panel);
                Text(338,y+13,names[i],19,White);
                Text(558,y+13,values[i]+units[i]+(rank<3?"    →    "+(values[i]+increments[i])+units[i]:""),18,Mint);
                Text(853,y+13,$"等级   {rank} / 3",16,Sky);
                if(Button(1020,y+10,194,rank>=3?"已满级":game.Parts<40?"元件不足":"升级   −40",true,rank<3 && game.Parts>=40,43))
                    Configure("hardware",i);
            }
            Text(318,623,workshopHint,16,Gold);
        }

        void ShowPiles(Battle b)
        {
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
            { pileOwner=-1; Event.current.Use(); return; }
            Text(44,32,"战斗牌堆",27,Mint);
            for(int i=0;i<2;i++)
                if(Button(272+i*220,26,206,Frames[i],pileOwner==i)) pileOwner=i;
            if(Button(1012,26,221,"返回战斗",true)) { pileOwner=-1; return; }
            var p=b.Team[pileOwner];
            var piles=new[]{p.Hand,p.Draw,p.Discard,p.Exhaust};
            string[] names={"手牌","抽牌堆","弃牌堆","消耗区"};
            int row=0;
            Text(44,105,"抽牌堆按指令编号展示，不代表抽取顺序。带有「副本」标记的卡牌不继承原牌强化。",17,Soft);
            for(int i=0;i<piles.Length;i++)
            foreach(var card in piles[i].OrderBy(c=>c.Id))
            {
                int y=165+row++*47;
                Box(44,y,1190,42,Panel);
                Text(60,y+3,names[i],17,i==0?Mint:Soft);
                Text(188,y+3,card.Name+(card.Id>=100?" · 副本":"  #"+(card.Id+1)),17,White);
                Text(391,y+3,$"{card.Cost} Wh    {card.Heat:+0;-0;0}°C",16,Gold);
                Text(560,y+3,card.Description.Replace("\n","，"),16,Sky,655);
            }
            Text(44,651,$"共 {row} 张     /     手牌 {p.Hand.Count}     抽牌堆 {p.Draw.Count}     弃牌堆 {p.Discard.Count}     消耗区 {p.Exhaust.Count}",17,White);
        }
    }
}
