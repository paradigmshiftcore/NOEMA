using System.Linq;
using UnityEngine;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    internal sealed partial class DivePanel
    {
        bool training;
        Battle practice;
        Battle CurrentBattle=>practice??game.Fight;

        void StartPractice()
        {
            practice=game.CreatePractice();
            ClearChoice();
        }

        void Training(Loadout build)
        {
            Text(316,195,Calls[pilot]+"    /    个人培养",19,Mint);
            string[] stats={$"归档容量    {build.Capacity} GB",$"基础功耗    {build.BasePower} W",$"攻击加成    +{build.AttackBonus}%"};
            string[] labels={"+8 GB    /    60 数据","降低 5 W    /    80 数据","+5% 攻击    /    80 数据"};
            for(int i=0;i<3;i++)
            {
                int y=244+i*122;
                Box(316,y,355,110,Panel);
                Text(331,y+7,stats[i],17,White);
                Text(581,y+7,$"{build.Rank(i)} / 3",16,Gold);
                if(Button(330,y+52,327,build.Rank(i)==3?"已满级":labels[i],true,build.Rank(i)<3 && game.Data>=(i==0?60:80),43))
                    Configure("train",i);
            }
            Text(696,145,"选择一枚已归档 MOD",18,Mint);
            var owned=ChipPage(build.Owned.ToList());
            if(!owned.Any(c=>c.Serial==chipIndex)) chipIndex=owned[0].Serial;
            for(int i=0;i<owned.Count;i++)
            {
                var item=owned[i];
                if(Button(696+i%2*276,187+i/2*45,268,$"#{item.Serial+1:D2}   {item.Name}   "+(item.Equipped?"使用中":"空闲"),item.Serial==chipIndex,true,40))
                { chipIndex=item.Serial; workshopHint=""; }
            }
            var chip=game.Chips[chipIndex];
            Box(696,379,544,268,Panel);
            Text(712,390,$"{chip.Name}    /    {chip.Watts} W    /    {chip.GB} GB",20,White);
            Text(712,435,$"优化累计节省 {chip.Optimized} W    ·    压缩累计节省 {chip.Compressed} GB",16,Soft);
            if(Button(712,489,244,chip.Watts==1?"功耗已最低":$"优化 −{Mathf.Min(3,chip.Watts-1)} W  /  50 数据",true,chip.Watts>1 && game.Data>=50))
                Configure("opt",chipIndex);
            if(Button(968,489,256,chip.Serial<8 && build.TrialExempt?"试用不占容量":chip.GB==1?"容量已最低":"压缩 −1 GB  /  40 数据",true,chip.GB>1 && game.Data>=40 && (!build.TrialExempt || chip.Serial>=8)))
                Configure("zip",chipIndex);
            Text(712,549,"试玩规则：必定成功，最低 1 W、1 GB。数据由两人共享。",16,Gold);
            Text(712,597,workshopHint!=""?workshopHint:"属性立即生效，试战不会消耗资源。",16,Mint,512);
        }
    }
}

