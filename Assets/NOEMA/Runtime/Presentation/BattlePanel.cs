using UnityEngine;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        Texture2D shade;
        Texture2D Shade
        {
            get
            {
                if(shade!=null) return shade;
                shade=new Texture2D(1,128,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
                for(int i=0;i<128;i++)
                {
                    float y=(127-i)*455f/127f;
                    shade.SetPixel(0,i,Alpha(Night,Mathf.Max(.86f*(1-Mathf.Clamp01(y/99)),Mathf.SmoothStep(0,1,(y-304)/151))));
                }
                shade.Apply();
                return shade;
            }
        }
        readonly Texture2D field=Resources.Load<Texture2D>("Combat/Field");
        readonly Texture2D[] faces={Resources.Load<Texture2D>("Combat/Rei"),Resources.Load<Texture2D>("Combat/Aegis")};
        static readonly Color Ice=Hex("#A8DCFF"), Rose=Hex("#FFB5AA"), Night=Hex("#10162B"), Sky=Hex("#CCD9FB");
        static readonly Rect[] Targets={new Rect(26,107,290,100),new Rect(26,218,290,100),new Rect(813,18,435,335)};
        static readonly string[] Calls={"白夜","艾吉斯","敌方"};
        Card chosen;
        bool dragging,pressed;
        float pressedAt;
        Card detailCard;
        int detailOwner;
        const float HoldSeconds=.55f;
        
        static bool SelfOnly(Card c)=>c!=null && !Battle.Attack(c) && !Battle.Support(c);
        static bool OpenField(Vector2 pos)=>pos.y>=65 && pos.y<363 && pos.x>=0 && pos.x<1280;
        Vector2 origin;
        Battle shown;
        internal void AttachTestRun(NOEMA.Dive.Expedition session) => game=session;
        float feedbackUntil;
        string feedback;

        static string ResourceLabel(Battle b,int owner)
        {
            var p=b.Team[owner];
            switch(p.Frame.Mechanism)
            {
                case NativeMechanism.Swords: return $"飞剑 {p.Resource}/{p.ResourceMax}";
                case NativeMechanism.Impact: return $"冲击 {p.Resource}/{p.ResourceMax}";
                case NativeMechanism.Prediction: return $"预测 {b.PendingPredictions.Length}";
                case NativeMechanism.Memory: return $"记忆 {b.Memories.Length}/4";
                case NativeMechanism.Infection: return $"感染 {b.Erosion}/{b.Replication}/{b.Obstruction}";
                case NativeMechanism.Thermal: return "热能反应堆";
                default: return "";
            }
        }

        static Color Alpha(Color c,float a) { c.a=a; return c; }
        static Color Accent(int i)=>i==0?Ice:Rose;
        static void Frame(Rect r,Color tint,float w=2)
        {
            Box(r.x,r.y,r.width,w,tint);
            Box(r.x,r.yMax-w,r.width,w,tint);
            Box(r.x,r.y,w,r.height,tint);
            Box(r.xMax-w,r.y,w,r.height,tint);
        }

        static void Photo(Texture2D tex,Rect dst,float x,float top,float w,float h)
        {
            if(tex!=null) GUI.DrawTextureWithTexCoords(dst,tex,new Rect(x,1-top-h,w,h));
        }

        void Portrait(int owner,Rect r,bool wide=false)
        {
            if(owner==0) Photo(faces[0],r,.309f,wide?.07f:.023f,.398f,wide?.131f:.265f);
            else Photo(faces[1],r,.396f,wide?.445f:.421f,.093f,wide?.071f:.14f);
        }

        static Rect HandRect(int owner,int index,int count)
        {
            return new Rect(26+owner*626+(5-count)*60+index*120,526,113,171);
        }

        void ClearChoice()
        {
            chosen=null;
            dragging=false;
            pressed=false;
        }

        void Hint(string msg)
        {
            feedback=msg;
            feedbackUntil=Time.unscaledTime+2.5f;
        }

        void Pick(Battle b,int owner,Card card,Vector2 mouse)
        {
            if(b.Active!=owner) Do("swap");
            chosen=card;
            origin=mouse;
            dragging=false;
            feedbackUntil=0;
            pressed=true;
            pressedAt=Time.unscaledTime;
        }

        void Drop(Battle b,int target)
        {
            string reason=b.Block(chosen);
            if(reason!="") Hint(reason+"，没有消耗卡牌");
            else if(!b.Accepts(chosen,target)) Hint("未命中可用目标，已取消");
            else Do($"cast/{chosen.Id}/{target}");
            ClearChoice();
        }

        internal void HandleBattle(Event e,EventType type)
        {
            var b=CurrentBattle;
            Vector2 pos=e.mousePosition;
            int target=System.Array.FindIndex(Targets,r=>r.Contains(pos));
            if(type==EventType.KeyDown && e.keyCode==KeyCode.Escape || type==EventType.MouseDown && e.button==1)
            {
                ClearChoice();
                e.Use();
                return;
            }
            if(e.button!=0) return;
            if(type==EventType.MouseDown)
            {
                for(int owner=0;owner<2;owner++)
                {
                    var hand=b.Team[owner].Hand;
                    for(int i=0;i<hand.Count;i++)
                    {
                        Rect rect=HandRect(owner,i,hand.Count);
                        if(chosen==hand[i]) { rect.yMin-=13; }
                        if(!rect.Contains(pos)) continue;
                        Pick(b,owner,hand[i],pos);
                        e.Use();
                        return;
                    }
                }
                if(target>=0)
                {
                    if(chosen!=null) Drop(b,target);
                    else if(target!=b.Active && target<2 && b.Team[target].Hp>0) Do("swap");
                    e.Use();
                }
                else if(chosen!=null) ClearChoice();
            }
            else if(chosen!=null && pressed)
            {
                if(type==EventType.MouseDrag)
                {
                    if((pos-origin).sqrMagnitude>25) dragging=true;
                    e.Use();
                }
                else if(type==EventType.MouseUp)
                {
                    pressed=false;
                    if(!dragging && (pos-origin).sqrMagnitude<=25 && Time.unscaledTime-pressedAt>=HoldSeconds)
                    {
                        detailCard=chosen; detailOwner=b.Active; ClearChoice(); e.Use(); return;
                    }
                    if(dragging && target<0 && OpenField(pos) && pos.y<origin.y)
                    {
                        if(SelfOnly(chosen)) target=b.Active;
                        else if(Battle.Attack(chosen) && b.EnemyCount==1) target=Battle.EnemyTarget;
                    }
                    if(dragging || target>=0) Drop(b,target);
                    e.Use();
                }
            }
        }

        // Presentation-only feedback. Never consumes RNG or modifies battle state.
        sealed class FloatingFeedback
        {
            internal int Target;
            internal string Text;
            internal Color Tint;
            internal float Started;
        }
        readonly System.Collections.Generic.List<FloatingFeedback> floating=new System.Collections.Generic.List<FloatingFeedback>();
        long lastVisualEvent;
        readonly float[] hitUntil=new float[3];
        readonly float[] castUntil=new float[2];
        readonly float[] shieldUntil=new float[2];
        AudioSource combatAudio;
        AudioClip hitClip, shieldClip, castClip;
        bool audioLoaded;
        void PlayCue(string cue)
        {
            if(!audioLoaded)
            {
                audioLoaded=true;
                hitClip=Resources.Load<AudioClip>("Combat/Audio/Hit");
                shieldClip=Resources.Load<AudioClip>("Combat/Audio/Shield");
                castClip=Resources.Load<AudioClip>("Combat/Audio/Cast");
                var listener=Object.FindFirstObjectByType<AudioListener>();
                if(listener!=null) { combatAudio=listener.GetComponent<AudioSource>(); if(combatAudio==null) combatAudio=listener.gameObject.AddComponent<AudioSource>(); }
            }
            var clip=cue=="hit"?hitClip:cue=="shield"?shieldClip:castClip;
            if(combatAudio!=null && clip!=null) combatAudio.PlayOneShot(clip,.6f);
        }
        void CaptureFeedback(Battle b)
        {
            foreach(var entry in b.Trace)
            {
                if(entry.Id<=lastVisualEvent) continue;
                lastVisualEvent=entry.Id;
                if(entry.Kind=="cast" && entry.Actor>=0 && entry.Actor<2)
                { castUntil[entry.Actor]=Time.unscaledTime+.22f; PlayCue("cast"); }
                if(entry.Amount==0 || entry.Target<0 || entry.Target>2) continue;
                string label=null;
                Color tint=White;
                switch(entry.Kind)
                {
                    case "damage":
                    case "prediction-damage":
                    case "infection-tick":
                        label="-"+System.Math.Abs((long)entry.Amount); tint=Red;
                        hitUntil[entry.Target]=Time.unscaledTime+.25f; PlayCue("hit"); break;
                    case "repair":
                    case "post-battle-repair":
                        label="+"+entry.Amount+" INT"; tint=Mint; break;
                    case "shield":
                        label="盾 "+entry.Amount; tint=Ice;
                        if(entry.Target<2 && entry.Amount>0) { shieldUntil[entry.Target]=Time.unscaledTime+.35f; PlayCue("shield"); } break;
                    case "heat":
                        label=entry.Amount.ToString("+0;-0")+"°C"; tint=Gold; break;
                }
                if(label==null) continue;
                if(floating.Count>=12) floating.RemoveAt(0);
                floating.Add(new FloatingFeedback{Target=entry.Target,Text=label,Tint=tint,Started=Time.unscaledTime});
            }
        }
        void DrawFeedback()
        {
            float now=Time.unscaledTime;
            for(int i=0;i<3;i++)
            {
                var rect=Targets[i];
                if(hitUntil[i]>now) Frame(rect,Alpha(Red,Mathf.Clamp01((hitUntil[i]-now)/.25f)),5);
                if(i<2 && castUntil[i]>now) Frame(rect,Alpha(Mint,Mathf.Clamp01((castUntil[i]-now)/.22f)),3);
                if(i<2 && shieldUntil[i]>now) Frame(rect,Alpha(Ice,Mathf.Clamp01((shieldUntil[i]-now)/.35f)),6);
            }
            floating.RemoveAll(f=>now-f.Started>=1.2f);
            int[] offsets=new int[3];
            foreach(var f in floating)
            {
                float age=Mathf.Clamp01((now-f.Started)/1.2f);
                var r=Targets[f.Target];
                float x=f.Target==2?r.center.x-85:r.xMax+12;
                float y=(f.Target==2?180:r.y+18)-age*30+offsets[f.Target]++*24;
                Text(x,y,f.Text,21,Alpha(f.Tint,1-age),170,28,true);
            }
        }

        void CombatView()
        {
            var b=CurrentBattle;
            if(shown!=b) { detailCard=null; pileOwner=-1; shown=b; ClearChoice(); feedbackUntil=0; floating.Clear(); System.Array.Clear(hitUntil,0,3); System.Array.Clear(castUntil,0,2); System.Array.Clear(shieldUntil,0,2); lastVisualEvent=0; foreach(var entry in b.Trace) lastVisualEvent=System.Math.Max(lastVisualEvent,entry.Id); }
            int control=GUIUtility.GetControlID(FocusType.Passive);
            if(detailCard!=null) { DrawCardDetail(b); return; }
            if(pileOwner>=0) { ShowPiles(b); return; }
            bool captured=pressed;
            if(!b.Over) HandleBattle(Event.current,Event.current.type);
            if(pressed) GUIUtility.hotControl=control;
            else if(captured) GUIUtility.hotControl=0;
            if(CurrentBattle==null) return;
            if(detailCard!=null) { DrawCardDetail(b); return; }
            CaptureFeedback(b);
            Photo(field,new Rect(0,0,1280,535),0,0,1,.627f);
            Box(0,0,1280,535,Alpha(Night,.13f));
            GUI.DrawTexture(new Rect(0,0,1280,455),Shade);
            Box(0,455,1280,265,Night);
            Text(28,15,"N O E M A",25,White);
            Text(218,16,practice!=null?$"试战    /    第 {b.Turn} 回合":$"第 {b.Turn:D2} 回合    /    深度 {game.Depth+1:D2}",18,Sky);
            if(Button(471,14,110,"玩法说明",false,true,38)) { ClearChoice(); help=true; }
            if(Button(591,14,134,practice!=null?"返回构筑":"保存并返回",false,true,38))
            {
                ClearChoice();
                if(practice!=null) practice=null;
                else { Save(); game=null; }
                return;
            }

            if(Button(735,14,68,"设置",false,true,38)) { ClearChoice(); settings=true; return; }
            Box(813,18,435,96,Alpha(Night,.9f));
            Text(834,20,practice!=null?"训练目标":game.EnemyName,21,White);
            Text(1070,20,$"{b.Enemy} / {b.MaxHp}",18,White);
            Bar(834,59,390,b.Enemy,b.MaxHp,Red);
            Text(834,71,$"即将攻击 {b.Team[b.Active].Frame.Name}   {b.Intent}   ·   预计损伤 {Mathf.Max(0,b.Intent-b.Front.Shield)}",17,Rose);
            for(int i=0;i<2;i++)
            {
                var p=b.Team[i];
                Rect r=Targets[i];
                Box(r.x,r.y,r.width,r.height,Alpha(Night,.93f));
                if(p.Frame.DemoPlayable) Portrait(i,new Rect(r.x+6,r.y+6,88,88));
                else Text(r.x+6,r.y+6,p.Frame.Id,14,Accent(i),88,88,true);
                Frame(r,i==b.Active?Accent(i):Edge,i==b.Active?3:1);
                Text(132,r.y+3,p.Frame.Name,20,White);
                Text(225,r.y+3,p.Hp==0?"停机":b.Active==i?"前排":"后备",15,Accent(i));
                Text(132,r.y+33,$"{p.Hp} / {p.MaxHp}    盾 {p.Shield}",15,White);
                Bar(132,r.y+65,163,p.Hp,p.MaxHp,Mint);
                Text(132,r.y+69,p.LockedUntil>=b.Turn?$"冷却至第 {p.LockedUntil} 回合末":$"{p.Heat}/{p.Limit}°   "+ResourceLabel(b,i),15,p.Heat>=p.Limit-25?Red:Gold,175,29);
            }

            Card preview=chosen;
            int owner=b.Active;
            for(int k=0;k<2;k++)
            {
                var hand=b.Team[k].Hand;
                for(int i=0;i<hand.Count;i++)
                    if(chosen==null && Hover(HandRect(k,i,hand.Count))) { preview=hand[i]; owner=k; }
            }
            if(chosen!=null && b.Block(chosen)=="")
            {
                if(SelfOnly(chosen) || Battle.Attack(chosen) && b.EnemyCount==1)
                {
                    Vector2 cursor=Event.current.mousePosition;
                    bool ready=dragging && OpenField(cursor) && !System.Array.Exists(Targets,r=>r.Contains(cursor));
                    Box(390,295,328,47,ready?Mint:Night);
                    Text(390,295,ready?(Battle.Attack(chosen)?"松手攻击唯一敌人":"松手对"+Calls[b.Active]+"使用"):"向上拖至战场空白处",18,ready?Night:Mint,328,47,true);
                }
                for(int i=0;i<3;i++) if(b.Accepts(chosen,i))
                {
                    var r=Targets[i];
                    bool hot=Hover(r);
                    Color tint=i==2?Red:Mint;
                    Frame(r,tint,hot?5:3);
                    if(hot) Box(r.x,r.y,r.width,r.height,Alpha(tint,.16f));
                    Box(r.xMax-103,r.yMax-32,103,32,tint);
                    Text(r.xMax-103,r.yMax-32,hot?"释放":"可选目标",16,Ink,103,32,true);
                }
            }
            Box(26,366,209,89,Alpha(Night,.94f));
            Text(43,374,"共享电量",16,Sky);
            Text(137,373,$"{b.Energy} Wh",21,Mint);
            for(int i=0;i<4;i++) Box(44+45*i,420,39,12,i<b.Energy?Mint:Edge);
            Box(244,366,788,89,Alpha(Night,.94f));
            string info=Time.unscaledTime<feedbackUntil?feedback:b.Log;
            string hint="拖动出牌    ·    长按查看详情    ·    右键取消";
            if(preview!=null)
            {
                info=b.Team[owner].Frame.Name+"    /    "+preview.Name+"    ·    "+preview.Description.Replace("\n","，");
                var why=b.Block(preview,owner);
                hint=why!=""?"无法执行    /    "+why:Battle.Attack(preview)?"攻击   →   单个敌人时向上拖至战场即可":Battle.Support(preview)?"支援   →   拖至自身或队友头像":"自身   →   上拖到战场空白处，或拖至"+Calls[owner]+"头像";
            }
            Text(265,374,info,18,White,752);
            Text(265,411,notice!=""?notice:hint,16,Gold,600);
            if(preview!=null && !pressed && !dragging && Button(875,407,142,"卡牌详情",false,true,40))
            { detailCard=preview; detailOwner=owner; ClearChoice(); return; }
            if(practice!=null && b.Over)
            {
                Box(244,366,788,89,Night);
                Text(265,390,(b.Enemy==0?"试战胜利":"试战失败")+$"    /    {b.Turn} 回合    ·    已造成 {b.MaxHp-b.Enemy} 伤害    ·    不影响正式进度",19,Mint);
                for(int actor=0;actor<2;actor++)
                {
                    var stats=b.Team[actor];
                    int left=26+actor*626;
                    Box(left,491,596,172,Panel);
                    Text(left+20,514,stats.Frame.Name+" / "+stats.Frame.Id,22,Accent(actor));
                    Text(left+20,575,$"出牌   {stats.CardsPlayed}      有效伤害   {stats.DamageDealt}      抵挡伤害   {stats.Blocked}",19,White);
                }
                if(Button(1043,366,205,"重新试战",true,true,89)) StartPractice();
                return;
            }
            if(Button(1043,366,205,practice==null?"结束回合   ›":"试战 · 结束回合",true,true,89))
            {
                ClearChoice(); feedbackUntil=0; Do("end"); return;
            }
            for(int k=0;k<2;k++)
            {
                int x=26+k*626;
                var p=b.Team[k];
                Text(x,467,p.Frame.Name+" / "+p.Frame.Id+(k==b.Active?"    /    前排":""),17,Accent(k));
                if(Button(x+228,464,365,$"查看牌堆    抽 {p.Draw.Count}   弃 {p.Discard.Count}   消耗 {p.Exhaust.Count}",false,true,37))
                { ClearChoice(); pileOwner=k; return; }
                if(p.Hand.Count==0) Text(x,569,p.Hp==0?"机体停机":"本回合手牌已用完",18,Soft,590,60,true);
                for(int i=0;i<p.Hand.Count;i++)
                {
                    var c=p.Hand[i];
                    var rect=HandRect(k,i,p.Hand.Count);
                    bool focus=c==preview;
                    if(focus) rect.y-=13;
                    DrawCard(rect,k,c,focus,b.Block(c,k));
                }
            }
            DrawFeedback();
            if(dragging && chosen!=null)
            {
                var pos=Event.current.mousePosition;
                var ghost=new Rect(Mathf.Clamp(pos.x+17,0,1140),Mathf.Clamp(pos.y-29,0,660),137,56);
                Box(ghost.x,ghost.y,137,56,Night);
                Frame(ghost,Accent(b.Active));
                Text(ghost.x,ghost.y,chosen.Name,18,White,137,56,true);
            }
        }

        void DrawCardDetail(Battle b)
        {
            var c=detailCard;
            if(c==null || !b.Team[detailOwner].Hand.Contains(c)) { detailCard=null; return; }
            Box(0,0,1280,720,Ink);
            Text(46,30,"战斗 / 卡牌详情",28,White);
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
            { detailCard=null; Event.current.Use(); return; }
            if(Button(1084,22,152,"返回",true,true,42)) { detailCard=null; return; }
            Box(46,110,350,500,Panel);
            Text(70,138,c.Name,32,Mint,302,54);
            Text(70,205,b.Team[detailOwner].Frame.Name,20,White,302);
            Text(70,265,$"电量 {c.Cost} Wh",24,White);
            Text(70,315,$"温度 {c.Heat:+0;-0;0} °C",24,Gold);
            Text(70,365,Battle.Attack(c)?"目标：敌方":Battle.Support(c)?"目标：自身或队友":"目标：自身",19,Soft);
            Text(70,425,"实例编号  "+c.Id,18,Soft);
            Box(420,110,816,500,Panel);
            Text(448,135,"指令说明",25,Mint);
            Text(448,190,c.Description,20,White,760,135);
            Text(448,340,"MOD 效果",24,Mint);
            Text(448,390,string.IsNullOrEmpty(c.Effects)?"无附加效果":c.Effects,19,White,760,95);
            string reason=b.Block(c,detailOwner);
            Text(448,525,string.IsNullOrEmpty(reason)?"当前资源满足执行条件；仍需选择合法目标。":"无法执行："+reason,18,string.IsNullOrEmpty(reason)?Mint:Rose,760,52);
        }

        void DrawCard(Rect r,int owner,Card c,bool focus,string reason)
        {
            var tint=Accent(owner);
            float x=r.x,y=r.y;
            Box(x,y,r.width,r.height,Panel);
            var frame=CurrentBattle.Team[owner].Frame;
            if(frame.DemoPlayable) Portrait(owner,new Rect(x+2,y+2,109,54),true);
            else Text(x+31,y+2,frame.Id,13,tint,80,54,true);
            Box(x+2,y+2,29,31,tint);
            Text(x+2,y+2,c.Cost.ToString(),19,Night,29,31,true);
            Text(x,y+59,c.Name+(c.Effects!=""?"+":c.Id>=100?"·副":""),17,White,113,32,true);
            Text(x,y+91,Battle.Attack(c)?"攻击":Battle.Support(c)?"支援":"自身",15,tint,113,27,true);
            Text(x,y+115,$"{c.Heat:+0;-0;0}°C",14,Sky,113,24,true);
            Box(x+2,y+140,109,29,reason==""?tint:Night);
            Text(x,y+140,reason==""?"拖动出牌":reason,reason.Length>6?12:14,reason==""?Night:Rose,113,29,true);
            if(reason!="" && !focus) Box(x,y,113,139,Alpha(Night,.34f));
            Frame(r,focus?White:reason==""?tint:Edge,focus?3:1);
        }
    }
}











