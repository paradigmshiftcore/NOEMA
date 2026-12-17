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
        readonly GameSession session;
        readonly BattlePresenter battlePresenter;
        GUIStyle style;
        Expedition game { get=>session.Active; set=>session.Active=value; }
        Expedition saved=>session.Saved;
        uint seed { get=>session.Seed; set=>session.Seed=value; }
        int lead { get=>session.Lead; set=>session.Lead=value; }
        bool branches { get=>session.Branches; set=>session.Branches=value; }
        internal string GameplayPage=>session.PageId;
        internal Expedition ActiveExpedition=>session.Active;
        internal bool ExecutePageCommand(string expectedPage,string command)
        {
            if(game==null || practice!=null || session.PageId!=expectedPage) return false;
            if(!game.Act(command)) return false;
            receipt=""; warning=""; Save(); return true;
        }
        internal void LeavePageSession() { if(game!=null) Save(); game=null; practice=null; workPage=0; training=confirm=help=inspecting=false; warning=""; }
        readonly HomeNavigation homeNavigation=new HomeNavigation();
        int homePage { get=>homeNavigation.Page; set=>homeNavigation.Page=value; }
        int homeFrame { get=>homeNavigation.Frame; set=>homeNavigation.Frame=value; }
        int archiveOwner { get=>homeNavigation.Owner; set=>homeNavigation.Owner=value; }
        int archiveOffset { get=>homeNavigation.Offset; set=>homeNavigation.Offset=value; }
        bool settings;
        int researchTab, researchFrame;
        bool regionBrowser;
        int selectedRegion;
        static readonly string[] RegionIds={"NULL","ECHO","DISORDER","SUBCONSCIOUS","REFLECTION","BEYOND"};
        static readonly string[] RegionNames={"空白","残响","失序","潜识","镜相","彼端"};
        static readonly string[] RegionThemes={"结构","递归","规则重写","触发","镜像","因果"};
        string archiveSearch { get=>homeNavigation.Search; set=>homeNavigation.Search=value; }
        int archiveFilter { get=>homeNavigation.Filter; set=>homeNavigation.Filter=value; }
        Chip archiveDetail;
        float masterVolume;
        const string VolumeKey="NOEMA.Settings.MasterVolume";
        bool confirm,help;
        Action modalAction;
        string modalTitle,modalBody,modalConfirm;
        void ConfirmAction(string title,string body,string action,Action callback)
        { modalTitle=title; modalBody=body; modalConfirm=action; modalAction=callback; }
        void DrawModal()
        {
            Box(0,0,1280,720, new Color(0,0,0,.72f));
            Box(330,200,620,320,Panel);
            Box(330,200,620,4,Mint);
            Text(358,225,modalTitle,28,White,564,50);
            Text(358,290,modalBody,19,Soft,564,100);
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
            { modalAction=null; Event.current.Use(); return; }
            if(Button(358,440,260,"取消")) { modalAction=null; return; }
            if(Button(634,440,288,modalConfirm,true))
            { var action=modalAction; modalAction=null; action?.Invoke(); }
        }
        string notice="",warning="";
        RunState Run=>game.Run;
        internal Expedition SavedExpedition=>saved;
        internal uint SetupSeed=>seed;
        internal int SetupLead=>lead;
        internal bool SetupBranches=>branches;
        internal bool HasUnfinishedDive=>saved!=null && (!saved.Finished || saved.BossChoice);
        internal void ConfigureDive(int pilot,bool branch,uint newSeed)
        { if(game!=null) return; lead=Mathf.Clamp(pilot,0,1); branches=branch; seed=newSeed; }
        internal bool ResumeFromPage()
        { if(game!=null || saved==null) return false; game=saved; if(game.Modern) SelectPilot(game.Lead); return true; }
        internal bool StartFromPage(bool overwriteConfirmed)
        { if(game!=null || (HasUnfinishedDive && !overwriteConfirmed)) return false; StartNewDive(); return true; }
        internal bool StartFromPage(bool overwriteConfirmed,ProfileDeployment deployment)
        {
            if(game!=null || (HasUnfinishedDive && !overwriteConfirmed))return false;
            if(!session.Begin(deployment))return false;
            receipt="";SelectPilot(lead);confirm=false;return true;
        }
        internal float MasterVolume=>masterVolume;
        internal void ChangeMasterVolume(float value)=>SetVolume(value);
        internal void OpenLegacySetup() { if(game==null) { insideHome=true; homeNavigation.Navigate(0); } }
        internal DivePanel(uint initial,SaveSlot testSlot=null)
        {
            battlePresenter=new BattlePresenter(Do);
            session=new GameSession(initial,testSlot??new SaveSlot(Path.Combine(Application.persistentDataPath,"noema-demo-v1.save")),out notice);
            masterVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1f));
            AudioListener.volume=masterVolume;

        }
        static Color Hex(string s) { ColorUtility.TryParseHtmlString(s,out var c); return c; }

        static void Box(float x,float y,float w,float h,Color color)
        {
            var previous=GUI.color;
            try { GUI.color=color; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); }
            finally { GUI.color=previous; }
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
            return enabled && GUI.enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        static void Bar(float x,float y,float w,int value,int max,Color color)
        {
            Box(x,y,w,6,Edge);
            Box(x,y,w*(max>0?Mathf.Clamp01((float)value/max):0f),6,color);
        }

        void Save()
        {
            notice=session.Persist();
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
            try
            {
            var safe=Screen.safeArea;
            float s=Mathf.Min(safe.width/1280f,safe.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x+(safe.width-1280*s)/2,Screen.height-safe.yMax+(safe.height-720*s)/2,0),Quaternion.identity,Vector3.one*s);
            Box(0,0,1280,720,Ink);
            if(regionBrowser)
            {
                RegionView();
                GUI.matrix=old;
                return;
            }
            if(archiveDetail!=null)
            {
                DrawArchiveDetail();
                GUI.matrix=old;
                return;
            }
            if(modalAction!=null)
            {
                DrawModal();
                GUI.matrix=old;
                return;
            }
            if(settings)
            {
                SettingsView();
                GUI.matrix=old;
                return;
            }
            if((practice!=null || game?.Fight!=null) && !help)
            {
                CombatView();
                GUI.matrix=old;
                return;
            }
            if(game==null && !help && !insideHome)
            {
                Landing();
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
            if(Button(1084,22,152,game==null?"返回首页":"保存并返回",false,true,42))
            {
                if(game==null)
                {
                    insideHome=false;
                }
                else { Save(); insideHome=false; game=null; practice=null; workPage=0; training=confirm=help=inspecting=false; warning=""; }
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
            }
            finally { GUI.matrix=old; }
        }

        static void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
            #else
            Application.Quit();
            #endif
        }

        void Home()
        {
            DrawHomeTabs();
            switch(homePage)
            {
                case 1: DrawHomeAi(); break;
                case 2: DrawHomeFrames(); break;
                case 3: HomeArchive(); break;
                case 4: ResearchView(); break;
                case 5: ItemView(); break;
                default: Setup(); break;
            }
        }

        static readonly string[] HomeTabs={"深潜","AI 档案","Frame 图鉴","MOD 归档","研究","道具","设置"};
        void DrawHomeTabs()
        {
            for(int i=0;i<HomeTabs.Length;i++)
                if(Button(46+i*170,94,160,HomeTabs[i],homePage==i,true,36))
                { if(i==6) settings=true; else homeNavigation.Navigate(i); }
        }

        void OpenFrame(string id)
        {
            var frames=FrameCatalog.All();
            for(int i=0;i<frames.Length;i++)
                if(frames[i].Id==id) { homeFrame=i; homeNavigation.Navigate(2); return; }
        }

        void DrawHomeAi()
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
                    if(Button(x+24,477,250,"查看 MOD 归档")) { homeNavigation.OpenArchive(i); }
                    if(Button(x+286,477,250,"查看绑定机体")) { OpenFrame(row.FrameId); }
                }
        }

        void DrawHomeFrames()
        {
            var frames=FrameCatalog.All();
            for(int i=0;i<frames.Length;i++)
            {
                var frame=frames[i];
                if(Button(46,150+i*76,330,frame.Name+"  /  "+frame.Id,homeFrame==i,true,62)) homeFrame=i;
            }
            if(frames.Length==0) { Text(46,210,"暂无机体定义。",20,Soft); return; }
            homeFrame=Mathf.Clamp(homeFrame,0,frames.Length-1);
            var chosen=frames[homeFrame];
            Box(402,150,834,442,Panel);
            Text(434,180,chosen.Name+"  /  "+chosen.Id,34,White);
            Text(434,250,"专属机制  "+chosen.Mechanism,23,Mint);
            Text(434,310,chosen.DemoPlayable?"当前深潜可用":"仅独立战斗测试，尚未开放深潜",20,Gold);
            if(saved!=null && saved.Modern && chosen.DemoPlayable)
            {
                int owner=chosen.Id=="REI-07"?0:1;
                var build=saved.Builds[owner];
                Text(434,360,"绑定 AI  "+build.AiId,20,White);
                Text(434,402,$"完整度上限 {build.MaxHp} INT    供电 {build.Power}/{build.Supply} W",20,Soft);
                Text(434,444,$"耐热 {build.Limit} °C    散热 {build.Cooling} °C/回合",20,Soft);
                Text(434,486,$"存储容量 {build.Capacity} GB",20,Soft);
            }
            else Text(434,370,"尚无可读取的正式机体配置。",18,Soft);
            Text(434,548,"图鉴只读；不会改变 AI 绑定或当前存档。",16,Soft);
        }

        void RegionView()
        {
            Text(46,30,"深潜 / 区域图鉴",28,White);
            if(Button(1084,22,152,"返回",true,true,42)) { regionBrowser=false; return; }
            Box(44,83,1192,1,Edge);
            for(int i=0;i<RegionIds.Length;i++)
            {
                int y=120+i*78;
                if(Button(46,y,345,RegionNames[i]+" / "+RegionIds[i],selectedRegion==i,true,64)) selectedRegion=i;
            }
            Box(415,120,821,468,Panel);
            Text(445,145,RegionNames[selectedRegion]+" / "+RegionIds[selectedRegion],32,Mint);
            Text(445,210,"区域机制方向  "+RegionThemes[selectedRegion],22,White);
            Text(445,260,"候选区域 · 正式深潜入口尚未开放",19,Gold);
            Text(445,310,"AI 独立深度记录",22,White);
            if(saved!=null && saved.Modern)
                for(int i=0;i<2;i++)
                {
                    var ai=saved.Builds[i];
                    int depth=saved.RegionBestDepth(ai.AiId,RegionIds[selectedRegion]);
                    Text(445,350+i*44,ai.AiId+"    "+(depth>0?depth+" 层":"暂无记录"),20,Soft);
                }
            else Text(445,350,"尚无 AI 档案。",20,Soft);
            Text(445,465,"区域掉落与深度门槛待正式配置。",18,Soft);
            if(Button(445,520,320,"返回现有深潜路线",true)) regionBrowser=false;
        }

        void ResearchView()
        {
            Text(46,145,"研究",32,White);
            if(Button(46,205,260,"新 AI 开发",researchTab==0)) researchTab=0;
            if(Button(318,205,260,"Frame 蓝图与制造",researchTab==1)) researchTab=1;
            if(researchTab==0)
            {
                Box(46,275,1190,315,Panel);
                Text(76,300,"新 AI 开发",28,Mint);
                Text(76,360,"新开发的 AI 初始不持有 MOD。",20,White);
                Text(76,410,"开发成本、解锁条件与正式开发流程尚未接入。",18,Soft);
                Button(76,500,250,"开发尚未开放",false,false);
                return;
            }
            var frames=FrameCatalog.All();
            researchFrame=Mathf.Clamp(researchFrame,0,frames.Length-1);
            for(int i=0;i<frames.Length;i++)
                if(Button(46,270+i*55,330,frames[i].Name+" / "+frames[i].Id,researchFrame==i,true,48)) researchFrame=i;
            var frame=frames[researchFrame];
            Box(402,270,834,323,Panel);
            Text(430,294,frame.Name+" / "+frame.Id,28,Mint);
            Text(430,354,"原生机制  "+frame.Mechanism,20,White);
            Text(430,406,"蓝图获取、制造成本及解锁条件尚未接入。",18,Soft);
            Button(430,480,250,"制造尚未开放",false,false);
        }

        void ItemView()
        {
            Text(46,145,"道具库存",32,White);
            Box(46,205,1190,385,Panel);
            Text(76,230,"个人道具",26,Mint);
            Text(76,315,"当前版本尚未接入正式道具库存。",22,White);
            Text(76,370,"深层稀有道具将受区域及深度限制。",18,Soft);
            Text(76,420,"此页面不将本局数据、组件或 MOD 误列为局外道具。",18,Soft);
            if(Button(76,505,250,"查看 MOD 归档")) homeNavigation.Navigate(3);
        }

        void HomeArchive()
        {
            Text(46,145,"MOD 归档",32,White);
            if(saved==null || !saved.Modern)
            {
                Text(46,210,"尚无个人档案。",20,Soft);
                return;
            }
            for(int i=0;i<2;i++)
                if(Button(46+i*200,205,188,saved.Builds[i].AiId,archiveOwner==i))
                { archiveOwner=i; archiveOffset=0; }
            var build=saved.Builds[archiveOwner];
            string query=GUI.TextField(new Rect(46,254,300,32),archiveSearch);
            if(query!=archiveSearch) { archiveSearch=query; archiveOffset=0; }
            string[] filters={"全部","已搭载","未搭载"};
            for(int f=0;f<filters.Length;f++)
                if(Button(365+f*125,254,116,filters[f],archiveFilter==f,true,32)) { archiveFilter=f; archiveOffset=0; }
            var items=homeNavigation.FilterArchive(build.Owned);
            archiveOffset=HomeNavigation.ClampOffset(archiveOffset,items.Count);
            Text(460,210,$"匹配 {items.Count} 件 / 存储 {build.Storage}/{build.Capacity} GB",20,Soft);
            Text(66,290,"模块",18,Mint,360);
            Text(480,290,"等级",18,Mint,120);
            Text(650,290,"存储",18,Mint,120);
            Text(820,290,"功耗",18,Mint,120);
            Text(990,290,"状态",18,Mint,180);
            for(int i=0;i<5 && archiveOffset+i<items.Count;i++)
            {
                var chip=items[archiveOffset+i];
                int y=330+i*48;
                Box(46,y,1190,41,i%2==0?Panel:Dim);
                Text(66,y,chip.Name,19,White,390);
                Text(480,y,chip.Level.ToString(),18,Soft,120);
                Text(650,y,chip.GB+" GB",18,Soft,120);
                Text(820,y,chip.Watts+" W",18,Soft,120);
                Text(990,y,chip.Equipped?"已搭载":"已归档",18,Soft,180);
                if(GUI.Button(new Rect(46,y,1190,41),GUIContent.none,GUIStyle.none)) archiveDetail=chip;
            }
            if(items.Count==0) Text(66,325,"没有符合条件的归档模块。",20,Soft);
            if(Button(46,598,150,"上一页",false,archiveOffset>0)) archiveOffset=Mathf.Max(0,archiveOffset-5);
            if(Button(208,598,150,"下一页",false,archiveOffset+5<items.Count)) archiveOffset+=5;
            Text(390,598,$"第 {archiveOffset/5+1} / {Math.Max(1,(items.Count+4)/5)} 页    ·    只读归档",16,Soft);
        }

        void DrawArchiveDetail()
        {
            var chip=archiveDetail;
            Text(46,30,"MOD 归档 / 实例详情",28,White);
            if(Button(1084,22,152,"返回",true,true,42) || (Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)) { if(Event.current.type==EventType.KeyDown) Event.current.Use(); archiveDetail=null; return; }
            Box(46,120,1190,490,Panel);
            Text(76,150,chip.Name,34,Mint);
            Text(76,220,"实例编号  "+chip.Serial,20,White);
            Text(76,270,$"等级 {chip.Level}    存储 {chip.GB} GB    功耗 {chip.Watts} W",22,White);
            Text(76,320,"所属 AI  "+saved.Builds[archiveOwner].AiId,20,Soft);
            Text(76,370,chip.Equipped?"当前搭载":"未搭载",20,Soft);
            Text(76,440,"实例只读；强化、压缩、优化及搭载仍通过合法整备操作。",18,Gold);
        }

        void SettingsView()
        {
            Text(46,30,"N O E M A    /    设置",28,White);
            if(Button(1084,22,152,"返回",true,true,42)) { settings=false; return; }
            Box(44,83,1192,1,Edge);
            Box(46,120,1190,220,Panel);
            Text(70,142,"音频",28,Mint);
            Text(70,205,"主音量",22,White);
            float value=GUI.HorizontalSlider(new Rect(310,221,630,30),masterVolume,0f,1f);
            Text(980,205,Mathf.RoundToInt(masterVolume*100)+"%",22,White);
            if(!Mathf.Approximately(value,masterVolume)) SetVolume(value);
            if(Button(70,270,170,"静音",masterVolume==0)) SetVolume(0);
            if(Button(252,270,170,"恢复默认")) SetVolume(1);
            Box(46,360,1190,220,Panel);
            Text(70,382,"显示",28,Mint);
            Text(70,445,$"当前分辨率  {Screen.width} × {Screen.height}",20,White);
            Text(70,490,"安全区域适配已启用；界面按比例缩放。",18,Soft);
            Text(46,650,"设置独立于深潜存档，不改变战斗状态。",16,Soft);
        }

        void SetVolume(float value)
        {
            masterVolume=Mathf.Clamp01(value);
            AudioListener.volume=masterVolume;
            PlayerPrefs.SetFloat(VolumeKey,masterVolume);
            PlayerPrefs.Save();
        }

        void Setup()
        {
            Text(46,140,"深潜准备",34,White,600,48);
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
            if(Button(490,478,243,"区域图鉴",false,true,38)) regionBrowser=true;
            if(Button(46,538,196,"固定路线",!branches)) branches=false;
            if(Button(254,538,196,"种子分支",branches)) branches=true;
            if(Button(462,538,271,$"更换种子   /   {seed}")) seed++;
            Text(46,606,branches?"每次分叉只能选一条路线。":"推荐初次体验，依次经过事件、修复、重构和首领。",16,Soft);
            Box(780,145,456,499,Dim);
            Text(812,160,"01   /   回声深井",26,Mint);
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
                if(resume) ConfirmAction("开始新深潜","将替换当前深潜进度，保留已有 AI 档案。","确认新深潜",StartNewDive);
                else StartNewDive();
            }
        }

        void StartNewDive()
        {
            receipt=""; session.Begin(); SelectPilot(lead); confirm=false; Save();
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
    // View state and archive projection shared by future retained-mode HOME views.
    internal sealed class HomeNavigation
    {
        internal int Page, Frame, Owner, Offset, Filter;
        internal string Search="";
        internal void Navigate(int page) { if(page>=0 && page<=5) Page=page; }
        internal void OpenArchive(int owner) { Owner=owner; Offset=0; Navigate(3); }
        internal static int ClampOffset(int offset,int count)
        {
            int last=count<=0?0:((count-1)/5)*5;
            return Math.Max(0,Math.Min(offset,last));
        }
        internal System.Collections.Generic.List<Chip> FilterArchive(System.Collections.Generic.IEnumerable<Chip> owned)
        {
            var items=new System.Collections.Generic.List<Chip>();
            foreach(var chip in owned)
                if(chip.Serial>=8 && (Filter==0 || chip.Equipped==(Filter==1)) &&
                    (string.IsNullOrWhiteSpace(Search) || (chip.Name??string.Empty).IndexOf(Search,StringComparison.OrdinalIgnoreCase)>=0 || chip.Serial.ToString()==Search))
                    items.Add(chip);
            return items;
        }
    }

}
