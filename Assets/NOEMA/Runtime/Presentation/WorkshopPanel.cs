using System.Linq;
using UnityEngine;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        int pilot,cardIndex,chipIndex;
        bool inspecting;
        string workshopHint="";
        static readonly string[] Modes={"标准","供电 +16 W","耐热 +20°C","散热 +8°C"};
        void SelectPilot(int index)
        {
            pilot=index;
            cardIndex=0;
            chipIndex=pilot*4;
            workshopHint="";
        }

        void Configure(string action,int value)
        {
            if(game.Act($"build/{pilot}/{action}/{value}")) Save();
            workshopHint=game.Message;
        }

        void Workshop()
        {
            bool edit=!inspecting;
            var build=game.Builds[pilot];
            int count=build.Deck().Count;
            Text(40,94,inspecting?"机体档案    /    只读":game.Preparing?"出战准备    /    机体指令":"重构站    /    机体指令",23,White);
            if(game.Preparing && Button(310,94,140,"推荐搭载",false,true,40)) Configure("preset",1);
            Text(470,94,$"归档   {build.Storage} / {build.Capacity} GB      供电   {build.Power} / {build.Supply} W      数据   {game.Data}",17,Gold);
            if(edit && Button(909,94,120,"试战",false,true,40)) { StartPractice(); return; }
            if(Button(1040,94,200,inspecting?"返回地图":game.Preparing?"确认出战   →":"离开重构站",true,true,40))
            {
                workPage=0; training=false;
                if(!inspecting) Do(game.Preparing?"deploy":"leave");
                inspecting=false;
                return;
            }
            Box(40,150,256,497,Panel);
            for(int i=0;i<2;i++)
            {
                int y=164+i*78;
                if(Button(52,y,232,"             "+Calls[i]+(game.Lead==i?"  首发":"  后备"),i==pilot,true,68)) { SelectPilot(i); return; }
                Portrait(i,new Rect(56,y+4,60,60));
            }
            Text(56,321,$"完整度   {game.Hp[pilot]} / {build.MaxHp}",17,White);
            Bar(56,360,223,game.Hp[pilot],build.MaxHp,Mint);
            Text(56,373,$"耐热 {build.Limit}°C    散热 {build.Cooling}°C",16,Soft);
            if(Button(56,415,223,game.Lead==pilot?"当前首发":"设为首发",false,edit && game.Lead!=pilot && game.Hp[pilot]>0,36)) Do("lead");
            Text(56,461,build.AiId+"    /    机体改造",16,Gold);
            for(int t=0;t<4;t++)
                if(Button(56,503+t*33,223,Modes[t],t==build.Tuning,edit,29) && t!=build.Tuning) Configure("tune",t);

            if(workPage==1) { OpeningPage(build,edit); return; }
            if(workPage==2) { HardwarePage(build); return; }
            if(training) { Training(build); return; }
            Text(316,145,$"原生指令    /    生效 {count} 张",18,Mint);
            for(int id=0;id<8;id++)
            {
                Card item=build.Compile(id);
                int y=187+id*43;
                bool removed=build.Removed(id);
                bool copied=build.Live.Any(c=>c.Target==id && c.Type==Mod.Copy);
                string mark=removed?"剔除":copied?"× 2":item.Effects!=""?"强化":item.Cost+" Wh";
                if(Button(316,y,355,$"{id+1:D2}     {item.Name}      {mark}",id==cardIndex,true,38))
                { cardIndex=id; workshopHint=""; }
            }
            var card=build.Compile(cardIndex);
            Box(316,537,355,110,Panel);
            Text(330,542,$"{card.Name}    {card.Cost} Wh    {card.Heat:+0;-0;0}°C",17,White);
            Text(330,575,card.Info.Replace("\n","，"),15,Soft,336);
            Text(330,606,build.Removed(cardIndex)?"已从本局卡组移除":card.Effects==""?"无技能强化":card.Effects,14,Gold,330);

            Text(696,145,"AI 试用架构",16,Mint);
            for(int n=0;n<4;n++)
            {
                if(Button(819+n*106,148,99,Loadout.Profiles[n],build.Profile==n,game.Preparing || n==build.Profile,32) && n!=build.Profile)
                {
                    Configure("profile",n); chipIndex=pilot*4; return;
                }
            }
            var list=ChipPage(game.Chips.Where(c=>!c.Stored || c.Owner==pilot).ToList());
            if(!list.Any(c=>c.Serial==chipIndex)) chipIndex=list[0].Serial;
            for(int i=0;i<list.Count;i++)
            {
                var c=list[i];
                string tag=!c.Stored?"待归档":!c.Equipped?"空闲":c.Target<0?"全局":"指令 "+(c.Target+1);
                if(Button(696+i%2*276,187+i/2*45,268,c.Name+"   "+(c.Structural?"结构":"Lv."+c.Level)+"   "+tag,c.Serial==chipIndex,true,40))
                { chipIndex=c.Serial; workshopHint=""; }
            }
            var chip=game.Chips[chipIndex];
            Box(696,379,544,268,Panel);
            Text(712,387,$"{chip.Name}  #{chip.Serial+1:D2}    {(chip.Serial<8?"试用":chip.Stored?build.AiId:"待归档")}    {(chip.Serial<8 && build.TrialExempt?0:chip.GB)} GB   {chip.Watts} W",17,White);
            Text(712,425,Loadout.Effect(chip,pilot),17,Gold);
            string reason=build.Check(chip,cardIndex);
            string status=!build.Permitted(chip.Type)?"当前架构不兼容，请切换角色":!chip.Stored?"归档后保存在当前 AI 的个人档案中":chip.Equipped?
                chip.Target<0?"当前全局生效":"已搭载至 "+(chip.Target+1)+" · "+build.NativeCard(chip.Target).Name:
                reason!=""?reason:chip.Type==Mod.Regen?"搭载为全局效果":"将搭载到 "+(cardIndex+1)+" · "+card.Name;
            Text(712,463,status,16,Soft,512);
            if(edit)
            {
                if(Button(712,506,244,!chip.Stored?"归档给"+Calls[pilot]:chip.Equipped?"卸载":"搭载",true,!chip.Stored && build.Permitted(chip.Type) || chip.Equipped || reason=="",43))
                {
                    Configure(!chip.Stored?"archive":chip.Equipped?"off":cardIndex.ToString(),chip.Serial);
                    return;
                }
                bool upgrade=!game.Preparing && chip.Stored && !chip.Structural && chip.Level<10;
                if(Button(968,506,256,chip.Structural?"结构固定":game.Preparing?"重构站可强化":chip.Level==10?"已满级":$"强化   {chip.Cost} 数据",false,upgrade,43))
                    Configure("up",chip.Serial);
                Text(712,554,upgrade?$"成功率 {chip.Rate}%   ·   补偿 +{chip.Pity}%   ·   成功后功耗 +1 W":"选择角色、指令和 MOD，搭载后自动保存。",15,Sky);
            }
            Text(712,597,workshopHint!=""?workshopHint:inspecting?"重构站可调整搭载。":game.Preparing?"切换架构重置当前搭载，已归档奖励保留。":"复制不继承强化。结构槽每人 2 个。",16,Mint,512);
        }
    }
}





