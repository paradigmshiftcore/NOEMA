using UnityEngine;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        bool insideHome;
        UiLayoutProfile Layout=>art.Override<UiLayoutProfile>("ui.layout");
        Rect PauseRect=>Layout!=null?Layout.pauseButton:new Rect(8,8,56,56);
        readonly ArtProvider art=new ArtProvider(Resources.Load<ArtLibrary>("ArtLibrary"));
        Texture2D Art(string key,string path)=>art.Get<Texture2D>(key,"Library/"+path);
        Texture2D seated=>art.Character("REI-07")?.home ?? Art("home.rei","Home/Characters/Rei");
        Texture2D blossom=>Art("home.foreground","Home/Foreground/Blossom");
        Texture2D arena=>Art("battle.arena","Battle/Background/Arena");
        Texture2D observer=>Art("battle.enemies","Battle/Enemies/Forms");
        Texture2D[] actors=>new[]{Art("battle.rei","Battle/Characters/Rei"),Art("battle.aegis","Battle/Characters/Aegis")};
        Texture2D[] illustrations=>new[]{Art("card.rei.default","Cards/Rei/Native"),Art("card.aegis.default","Cards/Aegis/Native")};

        static void Layer(Texture2D image,float x,float y,float w,float h)
        {
            if(image!=null) GUI.DrawTexture(new Rect(x,y,w,h),image,ScaleMode.ScaleToFit);
        }

        bool Link(float x,float y,float width,string title,int size=18)
        {
            var r=new Rect(x,y,width,46);
            if(Hover(r)) Box(x,y,width,46,Alpha(White,.12f));
            Text(x,y,title,size,Hover(r)?Gold:White,width,46,true);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        bool ActionKey(float x,float y,float width,string title)
        {
            var r=new Rect(x,y,width,58);
            Box(x,y,width,58,Hover(r)?Gold:White);
            Box(x,y,6,58,Hex("#BA3947"));
            Text(x,y,title,23,Ink,width,58,true);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        void Enter(int tab) { insideHome=true; homePage=tab; }

        static readonly Color Vermilion=Hex("#DD4939"),Chalk=Hex("#F3F2EF");
        bool Tile(int row,Symbol glyph,string label)
        {
            var rect=Layout!=null?Layout.homeMenu:new Rect(1000,174,220,55);
            rect.y+=row*(Layout!=null?Layout.menuStep:65);
            float y=rect.y;
            if(Hover(rect)) Box(rect.x,rect.y,rect.width,rect.height,Carbon);
            var tint=Hover(rect)?Chalk:Carbon;
            Icon(glyph,rect.x+15,y+15,25,tint);
            Text(rect.x+65,y+8,label,21,tint);
            Icon(Symbol.Arrow,rect.xMax-38,y+20,15,tint);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }

        void Landing()
        {
            Box(0,0,1280,720,Chalk);
            Box(36,93,924,556,Vermilion);
            Box(59,115,6,49,Chalk);
            Text(82,117,"FRAME    /    07",17,Chalk);
            Text(50,183,"REI",148,Chalk,403,180);
            Text(65,364,"白 夜",42,Chalk,300,66);
            Text(68,433,"斩切型  /  递归剑阵",17,Chalk);
            for(int i=0;i<3;i++) Box(69+i*12,567,6,42,Chalk);
            Icon(Symbol.Blade,120,569,38,Chalk);
            var portrait=Layout!=null?Layout.homePortrait:new Rect(285,10,692,786);
            Layer(seated,portrait.x,portrait.y+2*Mathf.Sin(Time.unscaledTime*1.5f),portrait.width,portrait.height);
            Box(0,649,1280,71,Chalk);
            Text(40,22,"N O E M A",29,Carbon,300,50);
            if(Tile(0,Symbol.Shield,"机  体")) Enter(2);
            if(Tile(1,Symbol.Core,"意  识")) Enter(1);
            if(Tile(2,Symbol.Flask,"研  究")) Enter(4);
            if(Tile(3,Symbol.Cards,"档  案")) Enter(3);
            if(Tile(4,Symbol.Module,"道  具")) Enter(5);
            Box(1000,574,220,75,Hover(new Rect(1000,574,220,75))?Vermilion:Carbon);
            Text(1024,591,"进入深潜",25,Chalk,150,40);
            Icon(Symbol.Arrow,1166,599,25,Chalk);
            if(GUI.Button(new Rect(1000,574,220,75),GUIContent.none,GUIStyle.none)) Enter(0);
            if(Utility(989,Symbol.Info,"说明")) help=true;
            if(Utility(1076,Symbol.Gear,"设置")) settings=true;
            if(Utility(1163,Symbol.Power,"退出")) ConfirmAction("退出游戏","已保存的深潜进度不会丢失。","退出",QuitGame);
            Text(38,664,notice!=""?notice:"REI-07    /    白夜",16,Carbon);
        }

        bool Utility(float x,Symbol symbol,string caption)
        {
            var r=new Rect(x,23,84,42);
            Color tint=Hover(r)?Vermilion:Carbon;
            Icon(symbol,x+6,34,20,tint);
            Text(x+32,26,caption,15,tint);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        bool paused;
        float cameraPosition,cameraSpeed;
        void PauseMenu()
        {
            Box(0,0,1280,720,Alpha(Night,.8f));
            Text(440,127,"暂 停",29,White,400,54,true);
            if(ActionKey(509,217,262,"继续战斗") ||
               Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
            { paused=false; return; }
            if(Link(509,292,262,"玩法说明")) { paused=false; help=true; }
            if(Link(509,354,262,"设置")) { paused=false; settings=true; }
            if(Link(509,416,262,"查看牌堆")) { paused=false; pileOwner=CurrentBattle.Active; }
            if(Link(509,478,262,practice!=null?"返回构筑":"保存并返回"))
            {
                paused=false;
                if(practice!=null) practice=null;
                else { Save(); game=null; insideHome=false; }
            }
        }

        ShoulderStage stage;
        internal void ReleaseStage()
        {
            stage?.Dispose();
            stage=null;
            if(shade!=null) Object.Destroy(shade);
        }

        void Battlefield(Battle b)
        {
            if(Event.current.type!=EventType.Repaint) return;
            if(!paused)
                cameraPosition=Mathf.SmoothDamp(cameraPosition,b.Active,ref cameraSpeed,.22f,5,Time.unscaledDeltaTime);
            if(stage==null)
            {
                var profiles=new[]{art.Character(b.Team[0].Frame.Id),art.Character(b.Team[1].Frame.Id)};
                var images=actors;
                for(int i=0;i<images.Length;i++) if(profiles[i]!=null && profiles[i].battle!=null) images[i]=profiles[i].battle;
                var scene=art.Override<BackgroundArtProfile>("background.battle");
                stage=new ShoulderStage(scene!=null && scene.background!=null?scene.background:arena,scene!=null && scene.enemyAtlas!=null?scene.enemyAtlas:observer,images,scene!=null && scene.foreground!=null?scene.foreground:blossom,profiles,scene);
            }
            int kind=practice!=null || game.At(Kind.Boss)?2:game.At(Kind.Risk)?1:0;
            var frame=stage.Render(b,kind,cameraPosition,paused,castUntil,hitUntil);
            GUI.DrawTexture(new Rect(0,0,1280,720),frame,ScaleMode.StretchToFill,false);
            GUI.DrawTexture(new Rect(0,0,1280,720),Shade);
        }
    }
}
