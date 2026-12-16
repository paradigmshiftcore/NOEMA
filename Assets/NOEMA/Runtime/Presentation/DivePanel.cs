using System;
using System.IO;
using UnityEngine;
using NOEMA.Dive;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        static readonly string[] Names={"普通冲突","高危冲突","意识事件","修复","重构","深层核心"};
        static readonly string[] Frames={"白夜    REI-07","艾吉斯    AEGIS-01"};
        static readonly Color Mint=Hex("#69F0D1"), Ink=Hex("#071620"), Panel=Hex("#132635"),
            Soft=Hex("#A3BAC8"), White=Hex("#F3F7FA"), Red=Hex("#FF807D"), Gold=Hex("#F8C77B"),
            Edge=Hex("#284355"), Dim=Hex("#0E1F2D");
        readonly Font font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},24);
        readonly SaveSlot slot;
        GUIStyle style;
        Expedition game,saved;
        uint seed;
        int lead, homePage, homeFrame;
        bool branches,confirm,help;
        string notice="",warning="";
        RunState Run=>game.Run;
        internal DivePanel(uint initial,SaveSlot testSlot=null)
        {
            slot=testSlot??new SaveSlot(Path.Combine(Application.persistentDataPath,"noema-demo-v1.save"));
            seed=initial;
            saved=slot.Load(out notice);
            if(saved!=null) seed=saved.Record.seed;
        }
        static Color Hex(string s) { ColorUtility.TryParseHtmlString(s,out var c); return c; }

        static void Box(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        void Text(float x,float y,string value,int size,Color color,float width=0,float height=36,bool center=false)
        {
            style.fontSize=size;
            style.normal.textColor=color;
            style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,width==0?1280-x:width,height),value,style);
        }

        static bool Hover(Rect r)=>r.Contains(Event.current.mousePosition);
        bool Button(float x,float y,float w,string title,bool primary=false,bool enabled=true,float h=48)
        {
            var r=new Rect(x,y,w,h);
            var fill=primary?Mint:Edge;
            Box(x,y,w,h,!enabled?Dim:Hover(r)?Color.Lerp(fill,White,.18f):fill);
            Text(x,y,title,18,enabled?(primary?Ink:White):Soft,w,h,true);
            return enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        static void Bar(float x,float y,float w,int value,int max,Color color)
        {
            Box(x,y,w,6,Edge);
            Box(x,y,w*Mathf.Clamp01((float)value/max),6,color);
        }

        void Save()
        {
            saved=game;
            try { slot.Write(game); notice=""; }
            catch(Exception e) { notice="保存失败，请检查磁盘权限"; Debug.LogWarning(e.Message); }
        }

        void Do(string cmd)
        {
            if(practice!=null) { practice.Execute(cmd); return; }
            if(game.Act(cmd)) { receipt=""; warning=""; Save(); }
            else warning="操作无效，请检查资源和当前节点。";
        }

        internal void Draw()
        {
            if(style==null) style=new GUIStyle(GUI.skin.label){font=font,clipping=TextClipping.Clip,padding=new RectOffset()};
            var old=GUI.matrix;
            var safe=Screen.safeArea;
            float s=Mathf.Min(safe.width/1280f,safe.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x+(safe.width-1280*s)/2,Screen.height-safe.yMax+(safe.height-720*s)/2,0),Quaternion.identity,Vector3.one*s);
            Box(0,0,1280,720,Ink);
            if((practice!=null || game?.Fight!=null) && !help)
            {
                CombatView();
                GUI.matrix=old;
                return;
            }
            for(int i=0;i<32;i++) Box(i*40,84,1,580,Dim);
            for(int i=0;i<15;i++) Box(0,84+i*40,1280,1,Dim);
            Box(44,30,6,29,Mint);
            Text(66,25,"N O E M A",24,White);
            if(!help && game!=null && game.Modern && (game.Preparing || inspecting || game.At(Kind.Rebuild))) WorkshopTabs();
            else Text(246,26,game==null?"深潜协议    /    DEMO  06":$"深渊    /    已通过 {game.Depth} 层      ·      最深 {game.BestDepth} 层      ·      种子 {game.Record.seed}",17,Soft);
            if(Button(947,22,125,help?"返回":"玩法说明",false,true,42)) help=!help;
            if(Button(1084,22,152,game==null?"退出游戏":"保存并返回",false,true,42))
            {
                if(game==null)
                {
                    #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying=false;
                    #else
                    Application.Quit();
                    #endif
                }
                else { Save(); game=null; practice=null; workPage=0; training=confirm=help=inspecting=false; warning=""; }
            }
            Box(44,83,1192,1,Edge);
            if(help) Guide();
            else if(game==null) Home();
            else if(game.Modern && (game.Preparing || inspecting || game.At(Kind.Rebuild))) Workshop();
            else if(game.BossChoice) BossGate();
            else if(game.Finished) Report();
            else if(Run.Status==Phase.Map) Map();
            
            else if(game.Offers.Count>0) Rewards();
            else if(game.At(Kind.Event)) Encounter();
            else Rest();
            Text(44,672,notice!=""?notice:warning!=""?warning:receipt!="" && game!=null?receipt:game==null?"NOEMA    /    双 AI 档案    ·    每次行动自动保存":"已自动保存    /    退出后可继续本次深潜",15,notice!=""||warning!=""?Gold:Soft);
            GUI.matrix=old;
        }

        void Home()
        {
            string[] tabs={"深潜","AI 档案","Frame 图鉴"};
            for(int i=0;i<tabs.Length;i++)
                if(Button(46+i*174,94,164,tabs[i],homePage==i,true,36)) homePage=i;
            if(homePage==0)
            {
                Setup();
                return;
            }
            if(homePage==1)
            {
                Text(46,145,"AI 档案",32,White);
                var rows=HomeRoster.Read(saved);
                if(rows.Length==0)
                {
                    Text(46,210,"尚无个人档案。首次深潜配置后建立档案。",20,Soft);
                    return;
                }
                for(int i=0;i<rows.Length;i++)
                {
                    var row=rows[i];
                    int x=46+i*600;
                    Box(x,205,570,350,Panel);
                    Text(x+24,225,row.AiId,30,Mint);
                    Text(x+24,280,"绑定机体  "+row.FrameId,22,White);
                    Text(x+24,330,$"归档模块  {row.ArchivedCount}",20,Soft);
                    Text(x+24,375,$"存储  {row.Storage} / {row.Capacity} GB",20,Soft);
                    Text(x+24,420,$"攻击加成  {row.AttackBonus}%",20,Soft);
                }
                return;
            }
            var frames=FrameCatalog.All();
            for(int i=0;i<frames.Length;i++)
            {
                var frame=frames[i];
                if(Button(46,150+i*76,330,frame.Name+"  /  "+frame.Id,homeFrame==i,true,62)) homeFrame=i;
            }
            var chosen=frames[homeFrame];
            Box(402,150,834,442,Panel);
            Text(434,180,chosen.Name+"  /  "+chosen.Id,34,White);
            Text(434,250,"专属机制  "+chosen.Mechanism,23,Mint);
            Text(434,310,chosen.DemoPlayable?"当前深潜可用":"仅独立战斗测试，尚未开放深潜",20,Gold);
            Text(434,370,"图鉴只读；不会改变 AI 绑定或当前存档。",18,Soft);
        }

        void Setup()
        {
            Text(46,123,"深潜准备",38,White,600,60);
            Text(46,192,"选择首发机体。两人共同出战，战斗中可随时切换。",19,Soft);
            for(int i=0;i<2;i++)
            {
                int x=46+i*353;
                Box(x,260,334,196,Panel);
                Box(x,260,334,4,lead==i?Mint:Edge);
                Text(x+20,281,Frames[i],23,White);
                Text(x+20,329,i==0?"生成飞剑，集中释放":"护盾吸收，积累冲击后反击",17,Soft);
                if(Button(x+20,388,294,lead==i?"首发机体":"设为首发",lead==i)) lead=i;
            }
            Text(46,488,"航线选择",18,Mint);
            if(Button(46,538,196,"固定路线",!branches)) branches=false;
            if(Button(254,538,196,"种子分支",branches)) branches=true;
            if(Button(462,538,271,$"更换种子   /   {seed}")) seed++;
            Text(46,606,branches?"每次分叉只能选一条路线。":"推荐初次体验，依次经过事件、修复、重构和首领。",16,Soft);
            Box(780,124,456,520,Dim);
            Text(812,153,"01   /   回声深井",26,Mint);
            Text(812,218,"无限深渊，每 7 层迎战一次首领。\n\n机体损伤会带入下一场战斗。\n在修复站恢复，在重构站搭载强化。",18,White,400,154);
            if(saved!=null && saved.Modern)
                for(int i=0;i<2;i++)
                {
                    var ai=saved.Builds[i];
                    Text(812+i*195,366,Calls[i]+" · "+ai.AiId+"   "+ai.Storage+" GB",15,Accent(i));
                }
            bool resume=saved!=null && (!saved.Finished || saved.BossChoice);
            Text(812,405,confirm?"重开保留 AI 档案，替换本局进度。":resume?$"上次进度    {saved.Depth} 层    ·    最深 {saved.BestDepth} 层":saved!=null?"上次深潜已结算":"准备就绪",17,Gold);
            if(Button(812,467,392,confirm?"取消":resume?"继续深潜":"查看上次报告",resume && !confirm,saved!=null))
            {
                if(confirm) confirm=false; else { game=saved; if(game.Modern) SelectPilot(game.Lead); }
            }
            if(Button(812,535,392,confirm?"确认覆盖并出发":"新深潜   /   配置机体",!resume||confirm))
            {
                if(resume && !confirm) confirm=true;
                else { receipt=""; game=Expedition.Begin(seed,branches,lead,saved); SelectPilot(lead); confirm=false; Save(); }
            }
        }

        void Guide()
        {
            Text(46,119,"操作指南",32,White,800,55);
            string[] lines={
                "路线    /    点击青色节点前进。每 7 层击破首领后可继续深入或回归，全队停机则失败。",
                "出牌    /    选牌切换前排。自身和单敌攻击牌可上拖至战场，支援牌拖到头像。每回合共享 4 Wh。",
                "白夜    /    先打两张剑影生成，再用万象归一。飞剑初始上限 12，跨回合保留。",
                "艾吉斯    /    用防御协议给自己或队友加盾。艾吉斯自身挡伤会积累冲击，可用于反击。",
                "敌方    /    结束回合时攻击前排，先扣护盾。护盾随后清空。未使用的卡进入弃牌堆。",
                "温度    /    达到机体耐热上限立即锁定，再冷却两个完整回合。可切换另一台机体继续行动。",
                "整备    /    修复只能使用一次。选择 MOD 后点击角色，自动归档至绑定 AI。重构时可搭载。",
                "存档    /    自动保存每步操作。新深潜保留各 AI 的归档奖励与培养，试用模块和机体改造重置。"};
            for(int i=0;i<lines.Length;i++) Text(46,198+i*54,lines[i],19,i%2==0?Mint:White);
        }
    }
}









