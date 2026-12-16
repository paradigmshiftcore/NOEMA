using System.Collections.Generic;
using UnityEngine;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        readonly Dictionary<(Card,int),Battle> forecasts=new Dictionary<(Card,int),Battle>();
        Battle sourceBattle;
        long revision;
        Battle Forecast(Battle b,int owner,Card c,out int target)
        {
            if(sourceBattle!=b || revision!=b.Revision)
            {
                forecasts.Clear();
                sourceBattle=b;
                revision=b.Revision;
            }
            target=Battle.Attack(c)?Battle.EnemyTarget:owner;
            if(Battle.Support(c))
            {
                if(c.Code==9 && b.Team[owner].Hp==b.Team[owner].MaxHp) target=1-owner;
                if(c==chosen)
                    for(int i=0;i<2;i++) if(Hover(Targets[i])) target=i;
            }
            if(!forecasts.TryGetValue((c,target),out var next))
                forecasts[(c,target)]=next=b.Preview(owner,c,target);
            return next;
        }

        static string Modules(Card c)
        {
            var tags=new List<string>();
            if(c.Extra>0) tags.Add("增幅+"+c.Extra);
            if(c.Repeat>0) tags.Add("递归+"+c.Repeat+"%");
            if(c.ModSources.ContainsKey(Mod.Cool)) tags.Add("热优化");
            if(c.Refund>0) tags.Add("回能");
            return string.Join(" · ",tags);
        }

        static string Outcome(Battle b,Battle next,Card c,int owner,int target)
        {
            if(next==null)
            {
                string reason=b.Block(c,owner);
                return reason==""?"目标无效":reason;
            }
            var p=next.Team[owner];
            int resource=p.Resource-b.Team[owner].Resource;
            int heat=p.Heat-b.Team[owner].Heat;
            switch(c.Code)
            {
                case 0:return $"飞剑 +{resource}";
                case 2:return "下次留剑一半";
                case 3:case 6:return (c.Code==3?"耗3剑 ":"")+$"护盾 +{next.Team[target].Shield-b.Team[target].Shield}";
                case 4:return "每生成3剑多1剑";
                case 5:case 10:
                    int refund=next.Energy-b.Energy+c.Cost;
                    return (c.Code==5?"耗2剑 ":"")+$"{heat:+0;-0;0}°C"+(refund>0?$" +{refund}Wh":"");
                case 8:return $"冲击 +{resource}";
                case 9:return $"耗50冲击 修复 +{next.Team[target].Hp-b.Team[target].Hp}";
                case 13:var queued=next.PendingPredictions[0]; return $"第{queued.DueTurn}回合 {queued.Damage}";
                case 14:return $"记忆 +{next.Memories.Length-b.Memories.Length}";
                case 16:return $"侵蚀 {next.Erosion} 层";
                case 17:return $"复制 {next.Replication} 层";
                case 18:return $"阻塞 {next.Obstruction} 层";
                case 19:case 21:return $"温度 {p.Heat}°C";
                case 1:return $"{next.Hits}击 伤害{b.Enemy-next.Enemy}";
                case 7:return $"清空冲击 伤害 {b.Enemy-next.Enemy}";
                default:return $"伤害 {b.Enemy-next.Enemy}";
            }
        }

        static string Changes(Battle b,Battle next,int owner,int target)
        {
            var p=next.Team[owner];
            string recipient=target==2?$"敌方 {b.Enemy} → {next.Enemy}":next.Team[target].Frame.Name;
            return $"{recipient}    电量 {next.Energy} Wh    {ResourceLabel(next,owner)}    {p.Heat}°C"+
                (p.LockedUntil>=next.Turn?"  过热":"");
        }

        static void Health(float x,float y,float w,int hp,int after,int max,Color tint)
        {
            Bar(x,y,w,hp,max,tint);
            if(hp!=after) Box(x+w*Mathf.Min(hp,after)/max,y,w*Mathf.Abs(after-hp)/max,6,
                Color.Lerp(after<hp?Red:Mint,White,.48f+.36f*Mathf.Sin(Time.unscaledTime*8)));
        }

        void DrawHud(Battle b)
        {
            if(chosen!=null && !b.Front.Hand.Contains(chosen)) ClearChoice();
            Card focus=chosen;
            int owner=b.Active;
            if(chosen==null) focus=CardAt(b,Event.current.mousePosition,out owner);
            int target=-1;
            var after=chosen==null?null:Forecast(b,b.Active,chosen,out target);
            bool invalid=dragging && (Hover(Targets[0]) || Hover(Targets[1]) || Hover(Targets[2])) &&
                (target<0 || !Hover(Targets[target]));
            if(invalid) after=null;
            int enemy=after?.Enemy??b.Enemy;
            Icon(Symbol.Core,779,18,39,Red);
            Text(832,9,practice!=null?"训练目标":game.EnemyName,20,White,200);
            Text(1050,9,enemy==b.Enemy?$"{enemy} / {b.MaxHp}":$"{b.Enemy} → {enemy}",18,White,135);
            Health(832,44,353,b.Enemy,enemy,b.MaxHp,Red);
            int shield=after?.Front.Shield??b.Front.Shield;
            Icon(Symbol.Blade,835,58,20,Rose);
            Text(865,51,$"攻击 {b.Intent}   ·   {b.Front.Frame.Name} 预计损伤 {Mathf.Max(0,b.Intent-shield)}",15,White);
            Box(1200,17,1,48,Alpha(White,.65f));
            Text(1207,9,"回合",15,Sky,62,26,true);
            Text(1207,32,b.Turn.ToString("D2"),23,White,62,34,true);

            for(int i=0;i<2;i++)
            {
                var p=b.Team[i];
                var q=after?.Team[i]??p;
                var r=Targets[i];
                Color tint=Accent(i);
                Box(r.x,r.y,r.width,r.height,Alpha(Night,.49f));
                if(p.Frame.DemoPlayable) Portrait(i,new Rect(20,r.y+5,58,58));
                if(i==b.Active) Box(18,r.y+4,3,60,tint);
                Text(86,r.y,p.Hp+(q.Hp!=p.Hp?" → "+q.Hp:" / "+p.MaxHp),16,White,117,27);
                Icon(Symbol.Heat,202,r.y+6,14,Gold);
                Text(221,r.y,p.Heat+(p.Heat!=q.Heat?"→"+q.Heat:"")+"°",13,Gold,66,26);
                Health(86,r.y+28,188,p.Hp,q.Hp,p.MaxHp,Mint);
                Icon(Symbol.Shield,86,r.y+42,16,Ice);
                Text(106,r.y+37,p.Shield+(q.Shield!=p.Shield?"→"+q.Shield:""),13,Ice,69,25);
                if(q.LockedUntil>=b.Turn || p.Hp<=0)
                    Text(177,r.y+38,p.Hp==0?"停机":"冷却中",13,Rose,72,25);
                else if(p.Frame.Mechanism==NativeMechanism.Swords)
                    for(int j=0;j<q.ResourceMax;j++)
                        Box(175+71f*j/q.ResourceMax,r.y+45,48f/q.ResourceMax,10,j<q.Resource?tint:Edge);
                else if(p.Frame.Mechanism==NativeMechanism.Impact)
                    Bar(175,r.y+47,70,q.Resource,q.ResourceMax,tint);
                Icon(Symbol.Cards,257,r.y+42,16,Sky);
                if(GUI.Button(new Rect(254,r.y+36,31,32),GUIContent.none,GUIStyle.none) && !dragging)
                { ClearChoice(); pileOwner=i; return; }
                if(after!=null && target==i)
                {
                    Frame(r,tint);
                    if(q.Shield>p.Shield) Box(86,r.y+34,188,3,Ice);
                }
                else if(chosen!=null && Battle.Support(chosen) && b.Accepts(chosen,i))
                    Frame(r,Alpha(tint,.65f),1);
            }
            Box(17,644,304,52,Alpha(Night,.65f));
            Icon(Symbol.Bolt,25,655,26,Ice);
            Text(59,650,after==null?$"{b.Energy}/4 Wh":$"{b.Energy}→{after.Energy} Wh",16,White,94);
            for(int j=0;j<4;j++)
                Box(144+11*j,663,8,13,j<(after??b).Energy?Accent(0):Edge);
            Box(195,654,1,30,Soft);
            Icon(b.Active==0?Symbol.Blade:Symbol.Shield,204,659,19,Accent(b.Active));
            Text(229,650,ResourceLabel(after??b,b.Active),13,White,97);
            if(ActionKey(1100,607,164,"结束回合   "))
            { ClearChoice(); feedbackUntil=0; battlePresenter.EndTurn(); return; }
            Icon(Symbol.Arrow,1234,626,19,Ink);
            string note=Time.unscaledTime<feedbackUntil?feedback:"";
            if(focus!=null)
            {
                var sim=Forecast(b,owner,focus,out int recipient);
                note=focus.Name+"   "+Outcome(b,sim,focus,owner,recipient);
                if(sim!=null) note=Changes(b,sim,owner,recipient);
                if(invalid) note="目标无效，松开取消";
                else if(chosen!=null && Battle.Support(chosen) && !dragging) note+="    拖向队员";
            }
            if(note!="" && (chosen!=null || Time.unscaledTime<feedbackUntil))
            {
                Box(310,354,747,43,Alpha(Night,.80f));
                Text(318,358,note,16,White,731,35,true);
            }
            Rect lifted=default;
            bool first=false;
            for(int k=0;k<2;k++)
            {
                var cards=b.Team[k].Hand;
                for(int j=0;j<cards.Count;j++)
                {
                    var r=HandRect(k,j,cards.Count);
                    if(cards[j]==focus) { lifted=Raised(r); first=j==0; }
                    else PaintCard(b,r,k,cards[j],false,j==0);
                }
            }
            if(focus!=null && lifted.width>0) PaintCard(b,lifted,owner,focus,true,first);
        }

        static readonly Color PaperGold=Hex("#F5E8D2"),
            RedPrint=Hex("#C85A4D"),Carbon=Hex("#14171B");

        static void Badge(float x,float y,Color fill,Symbol symbol)
        {
            Box(x-9,y-9,18,18,fill);
            Icon(symbol,x-7,y-7,14,White);
        }

        void CostTab(float x,float y,float w,int cost,Color tint)
        {
            float radius=w/2,cy=y+w*1.08f;
            Box(x,y,w,cy-y,tint);
            Disc(x+radius,cy,radius,tint);
            Disc(x+radius,cy,radius*.63f,White);
            Disc(x+radius,cy,radius*.44f,tint);
            Disc(x+radius,cy,radius*.23f,White);
            Text(x,y,cost.ToString(),(int)(w*.77f),White,w,w,true);
        }

        static void Disc(float x,float y,float radius,Color tint)
        {
            for(int i=-(int)radius;i<radius;i++)
            {
                float dx=Mathf.Sqrt(Mathf.Max(0,radius*radius-(i+.5f)*(i+.5f)));
                Box(x-dx,y+i,2*dx,1.1f,tint);
            }
        }

        static void CardBlock(Rect rect,Color fill,float radius,float border=0)
        {
            GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,fill,border,radius);
        }

        void PaintCard(Battle b,Rect r,int owner,Card card,bool focus,bool first)
        {
            var sim=Forecast(b,owner,card,out int target);
            var paper=owner==0?Hex("#E6E7E4"):PaperGold;
            var ink=owner==0?RedPrint:Hex("#986823");
            float x=r.x,y=r.y,w=r.width,h=r.height;
            bool compact=w<108;
            var old=GUI.matrix;
            if(!focus) GUIUtility.RotateAroundPivot(Angle(r),r.center);
            CardBlock(new Rect(x+2,y+4,w,h),Alpha(Color.black,.43f),8);
            CardBlock(r,paper,8);
            float split=y+h*.68f;
            int tile=card.Code%6;
            float art=split-y-(compact?47:31);
            var individual=this.art.Override<Texture2D>("card.code."+card.Code);
            if(individual!=null) GUI.DrawTexture(new Rect(x,split-art,w,art),individual,ScaleMode.ScaleAndCrop);
            else if(card.Code<12)
                Photo(illustrations[owner],new Rect(x,split-art,w,art),
                    tile%3/3f+.006f,tile/3*.5f+.01f,.321f,.48f);

            float badge=compact?17:24;
            CostTab(x+7,y,badge,card.Cost,ink);
            if(first) Portrait(owner,new Rect(r.xMax-25,y+2,22,22));
            bool secondLine=compact;
            
            Text(secondLine?x:x+27,secondLine?y+25:y+2,card.Name,
                compact?13:focus?20:15,Carbon,secondLine?w:w-29-(first?23:0),secondLine?22:27,true);
            CardBlock(new Rect(x,split,w,r.yMax-split),Carbon,7);
            Box(x,split,w,9,Carbon);
            Symbol glyph=Battle.Attack(card)?Symbol.Blade:card.Code==9?Symbol.Heal:
                Battle.Support(card)?Symbol.Shield:Symbol.Core;
            Box(x+w*.12f,split,w*.76f,1,Alpha(White,.65f));
            bool modded=Modules(card)!="";
            float center=r.center.x-(modded?11:0);
            Badge(center,split,ink,glyph);
            if(modded) Badge(center+22,split,ink,Symbol.Module);
            string result=Outcome(b,sim,card,owner,target);
            if(result.Length>(compact?6:focus?13:10))
                result=result.Replace(" 修复","\n修复").Replace(" · 伤害","\n伤害").Replace(" 伤害","\n伤害")
                    .Replace("剑 ","剑\n").Replace("每生成3剑多1剑","每生成3剑\n多1剑");
            Text(x+4,split+9,result,compact?11:focus?16:13,sim==null?Rose:White,w-8,focus?40:31,true);
            string mods=Modules(card);
            if(mods=="" && sim!=null && card.Code!=5 && card.Code!=10) mods=$"{sim.Front.Heat-b.Team[owner].Heat:+0;-0;0}°C";
            if(compact && mods.Length>6 && card.ModSources.Count>1) mods="MOD ×"+card.ModSources.Count;
            Text(x,r.yMax-(focus?31:21),mods,focus?14:compact?10:12,Accent(owner),w,focus?28:20,true);
            if(sim==null && !focus) CardBlock(new Rect(x,y,w,split-y),Alpha(Night,.18f),7);
            CardBlock(r,focus?White:Alpha(Carbon,.48f),8,focus?2:1);
            GUI.matrix=old;
        }
    }
}
