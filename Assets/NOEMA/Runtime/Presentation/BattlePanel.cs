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
                    shade.SetPixel(0,i,Alpha(Night,Mathf.Max(.86f*(1-Mathf.Clamp01(y/99)),Mathf.SmoothStep(0,1,(y-251)/210))));
                }
                shade.Apply();
                return shade;
            }
        }
        Texture2D aegisFace=>art.Get<Texture2D>("portrait.aegis","Combat/Aegis");
        static readonly Color Ice=Hex("#A8DCFF"), Rose=Hex("#FFB5AA"), Night=Hex("#10162B"), Sky=Hex("#CCD9FB");
        static readonly Rect[] Targets={new Rect(18,485,267,68),new Rect(18,559,267,68),new Rect(776,8,488,379)};
        static readonly string[] Calls={"白夜","艾吉斯","敌方"};
        Card chosen;
        bool dragging,pressed;
        float pressedAt;
        Card detailCard;
        int detailOwner;
        const float HoldSeconds=.55f;
        
        static bool SelfOnly(Card c)=>c!=null && !Battle.Attack(c) && !Battle.Support(c);
        static bool OpenField(Vector2 pos)=>pos.y>=65 && pos.y<417 && pos.x>=0 && pos.x<1280;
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
        static Color Accent(int i)=>i==0?Rose:Gold;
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
            var profile=art.Character(owner==0?"REI-07":"AEGIS-01");
            if(profile!=null && profile.portrait!=null) GUI.DrawTexture(r,profile.portrait,ScaleMode.ScaleAndCrop);
            else if(owner==0) Photo(seated,r,.445f,.053f,.265f,.177f);
            else Photo(aegisFace,r,.396f,.421f,.093f,.14f);
        }

        // A shared fan for both pilots. Hit-test in the unrotated local card space.
        internal Rect HandRect(int owner,int index,int count)
        {
            int first=CurrentBattle.Team[0].Hand.Count;
            int total=first+CurrentBattle.Team[1].Hand.Count;
            float step=Mathf.Min(137,744f/Mathf.Max(1,total));
            float dx=((owner==0?index:first+index)-(total-1)*.5f)*step;
            float width=Mathf.Min(141,step+4);
            return new Rect(714+dx-width/2,482+dx*dx*.00029f,width,190);
        }

        static float Angle(Rect r)=>(r.center.x-714)*.029f;
        internal static bool InCard(Rect r,Vector2 pos)
        {
            Vector2 delta=pos-r.center;
            float angle=-Angle(r)*Mathf.Deg2Rad;
            float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
            return r.Contains(r.center+new Vector2(delta.x*c-delta.y*s,delta.x*s+delta.y*c));
        }

        Card CardAt(Battle b,Vector2 pos,out int owner)
        {
            owner=b.Active;
            if(chosen!=null && !dragging)
            {
                int i=b.Front.Hand.IndexOf(chosen);
                if(i>=0 && Raised(HandRect(owner,i,b.Front.Hand.Count)).Contains(pos)) return chosen;
            }
            for(int k=1;k>=0;k--)
            {
                var hand=b.Team[k].Hand;
                for(int j=hand.Count-1;j>=0;j--)
                    if(InCard(HandRect(k,j,hand.Count),pos)) { owner=k; return hand[j]; }
            }
            return null;
        }

        static Rect Raised(Rect r)=>new Rect(r.center.x-83,410,166,232);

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
            if(b.Team[owner].Hp<=0) return;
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
                if(chosen==null && type==EventType.KeyDown) paused=true;
                ClearChoice();
                e.Use();
                return;
            }
            if(e.button!=0) return;
            if(type==EventType.MouseDown)
            {
                var hit=CardAt(b,pos,out int owner);
                if(hit!=null)
                {
                    Pick(b,owner,hit,pos);
                    e.Use();
                    return;
                }
                if(target>=0 && target<2 && pos.x>254 && pos.y>=Targets[target].y+36) { ClearChoice(); return; }
                if(target>=0)
                {
                    if(chosen!=null) Drop(b,target);
                    else if(target!=b.Active && target<2 && b.Team[target].Hp>0) battlePresenter.Swap();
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
                hitClip=art.Get<AudioClip>("audio.hit","Combat/Audio/Hit");
                shieldClip=art.Get<AudioClip>("audio.shield","Combat/Audio/Shield");
                castClip=art.Get<AudioClip>("audio.cast","Combat/Audio/Cast");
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
            if(shown!=b) { cameraPosition=b.Active; cameraSpeed=0; paused=false; detailCard=null; pileOwner=-1; shown=b; ClearChoice(); feedbackUntil=0; floating.Clear(); System.Array.Clear(hitUntil,0,3); System.Array.Clear(castUntil,0,2); System.Array.Clear(shieldUntil,0,2); lastVisualEvent=0; foreach(var entry in b.Trace) lastVisualEvent=System.Math.Max(lastVisualEvent,entry.Id); }
            int control=GUIUtility.GetControlID(FocusType.Passive);
            if(detailCard!=null) { DrawCardDetail(b); return; }
            if(pileOwner>=0) { ShowPiles(b); return; }
            if(paused) { Battlefield(b); PauseMenu(); return; }
            bool captured=pressed;
            if(!b.Over) HandleBattle(Event.current,Event.current.type);
            if(pressed) GUIUtility.hotControl=control;
            else if(captured) GUIUtility.hotControl=0;
            if(CurrentBattle==null) return;
            if(detailCard!=null) { DrawCardDetail(b); return; }
            CaptureFeedback(b);
            var view=battlePresenter.Read(b);
            Battlefield(b);
            Icon(Symbol.Pause,PauseRect.x+18,PauseRect.y+17,23,White);
            Box(65,18,1,36,Alpha(White,.5f));
            Text(86,17,"N O E M A",22,White);
            if(GUI.Button(PauseRect,GUIContent.none,GUIStyle.none))
            { ClearChoice(); paused=true; return; }
            if(practice!=null && view.Over)
            {
                if(Button(1043,304,205,"返回构筑")) { practice=null; return; }
                Box(244,366,788,89,Night);
                Text(265,390,(view.EnemyHp==0?"试战胜利":"试战失败")+$"    /    {view.Turn} 回合    ·    已造成 {view.EnemyMax-view.EnemyHp} 伤害    ·    不影响正式进度",19,Mint);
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
            DrawHud(b);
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
            Text(70,315,$"当前温度 {b.Team[detailOwner].Heat} °C",24,Gold);
            Text(70,365,Battle.Attack(c)?"目标：敌方":Battle.Support(c)?"目标：自身或队友":"目标：自身",19,Soft);
            Text(70,425,"实例编号  "+c.Id,18,Soft);
            Box(420,110,816,500,Panel);
            Text(448,135,"指令说明",25,Mint);
            var sim=Forecast(b,detailOwner,c,out int target);
            Text(448,190,Outcome(b,sim,c,detailOwner,target),22,White,760,60);
            if(sim!=null) Text(448,260,Changes(b,sim,detailOwner,target),18,Sky,760,64);
            Text(448,340,"MOD 效果",24,Mint);
            Text(448,390,string.IsNullOrEmpty(c.Effects)?Modules(c):c.Effects,19,White,760,95);
            string reason=b.Block(c,detailOwner);
            Text(448,525,string.IsNullOrEmpty(reason)?"当前资源满足执行条件；仍需选择合法目标。":"无法执行："+reason,18,string.IsNullOrEmpty(reason)?Mint:Rose,760,52);
        }

    }
}
