using System.Collections.Generic;
using System.Linq;
using NOEMA.Combat;
using NOEMA.Dive;
using UnityEngine;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        Chip selection;
        string receipt="";
        static string ArchiveSummary(Expedition session)
        {
            return string.Join("       /       ",session.Builds.Select((b,i)=>
                $"{Calls[i]}  ·  {b.AiId}    {b.Owned.Count(c=>c.Serial>=8)} 枚 MOD    {b.Storage}/{b.Capacity} GB"));
        }

        List<Chip> ChipPage(List<Chip> all)
        {
            if(all.Count<=8) return all;
            int page=Mathf.Max(0,all.FindIndex(c=>c.Serial==chipIndex))/6;
            int last=(all.Count-1)/6;
            if(Button(696,325,139,"上一页",false,page>0,40)) chipIndex=all[--page*6].Serial;
            if(Button(1101,325,139,"下一页",false,page<last,40)) chipIndex=all[++page*6].Serial;
            Text(852,327,$"AI 库    {page+1} / {last+1}",16,Sky,232,36,true);
            return all.Skip(page*6).Take(6).ToList();
        }

        void ArchiveRewards()
        {
            if(!game.Offers.Contains(selection)) selection=null;
            int index=game.Offers.IndexOf(selection);
            Text(44,106,game.At(Kind.Event)?"数据回收":"战斗胜利",30,White,370,49);
            Text(405,115,"01    选择 MOD",19,index<0?Mint:Soft);
            Text(654,115,"02    选择 AI 并确认归档",19,index>=0?Mint:Soft);
            for(int i=0;i<game.Offers.Count;i++)
            {
                var item=game.Offers[i];
                int x=44+403*i;
                var rect=new Rect(x,180,386,197);
                Box(x,180,386,197,Panel);
                Frame(rect,i==index?Mint:Hover(rect)?Sky:Edge,i==index?3:1);
                Text(x+20,197,item.Name,23,White);
                Text(x+257,198,i==index?"已选中":"选择",17,i==index?Mint:Soft);
                Text(x+20,245,$"Lv.{item.Level}   {item.GB} GB   {item.Watts} W",16,Gold);
                for(int who=0;who<2;who++)
                    Text(x+20,286+who*36,Calls[who]+"   "+(game.Builds[who].Permitted(item.Type)?Loadout.Effect(item,who):"当前架构不兼容"),15,Sky,355);
                if(GUI.Button(rect,GUIContent.none,GUIStyle.none)) { selection=item; return; }
            }
            bool full=index>=0;
            for(int who=0;who<2;who++)
            {
                var b=game.Builds[who];
                int x=44+who*604;
                var rect=new Rect(x,405,588,183);
                string reason=index<0?"":game.ArchiveBlock(index,who);
                bool enabled=index>=0 && reason=="";
                if(enabled) full=false;
                Box(x,405,588,183,Dim);
                Frame(rect,enabled?Hover(rect)?White:Accent(who):Edge);
                Portrait(who,new Rect(x+17,424,114,114));
                Text(x+152,419,Frames[who]+"    /    "+b.AiId,20,White);
                Text(x+152,460,$"已用 {b.Storage} / {b.Capacity} GB"+(index<0?"":$"    →    {b.Storage+selection.GB} / {b.Capacity} GB"),16,Sky);
                Bar(x+152,503,407,b.Storage,b.Capacity,Accent(who));
                if(index>=0)
                {
                    int free=b.Capacity-b.Storage;
                    Box(x+152+407f*b.Storage/b.Capacity,503,407f*Mathf.Min(free,selection.GB)/b.Capacity,6,enabled?Mint:Red);
                }
                Text(x+152,530,index<0?"请先选择上方 MOD":!enabled?reason:b.Permitted(selection.Type)?"点击归档至 "+b.AiId:"可归档，当前架构不能搭载",17,enabled?Mint:Soft);
                if(enabled && GUI.Button(rect,GUIContent.none,GUIStyle.none))
                {
                    var session=game; var offer=selection; int recipient=who;
                    ConfirmAction("确认归档",$"{offer.Name} → {b.AiId}，占用 {offer.GB} GB。归档不会自动搭载。","确认",()=>
                    {
                        if(game!=session) return;
                        int current=game.Offers.IndexOf(offer);
                        if(current<0 || game.ArchiveBlock(current,recipient)!="") return;
                        Do($"claim/{current}/{recipient}");
                        if(game.Offers.Count==0)
                        {
                            receipt=$"{offer.Name} 已归档至 {Calls[recipient]} · {b.AiId}";
                            selection=null;
                        }
                    });
                    return;
                }
            }
            if(full)
            {
                Text(44,611,"两名 AI 容量均不足，可改选其他 MOD 或回收为数据。",17,Gold);
                if(Button(975,609,260,"回收为 40 数据",false,true,43)) { Do("recycle"); selection=null; }
            }
            else Text(44,610,"归档后跨局保留。搭载才会生效，可在重构站或下次出战前配置。",17,Soft);
        }
    }
}

