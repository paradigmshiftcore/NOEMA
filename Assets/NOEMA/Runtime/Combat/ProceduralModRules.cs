using System;
namespace NOEMA.Combat
{
    internal enum ModRarity { Standard, Optimized, Advanced, Experimental, Prototype, Singularity }
    // V0.18 candidate policy. Not connected to legacy Chip, rewards or combat.
    internal static class ProceduralModRules
    {
        static readonly string[] Names={"标准级","优化级","先进级","实验级","原型级","奇点级"};
        static readonly string[] Colors={"#B5BDC8","#65D58B","#559DFF","#B180FF","#FF9D36","#FF526D"};
        static readonly int[] Weights={4500,3000,1500,700,270,30};
        static readonly int[] Initial={40,55,70,85,100,115};
        static readonly int[] Final={80,90,100,110,120,130};
        static readonly int[] Native={1,2,2,3,3,4};
        static readonly int[] Extra={3,2,2,1,1,0};
        static readonly int[] Extension={0,0,1,1,2,2};
        static readonly int[] Multipliers={100,120,150,200,300,500};
        static readonly int[] Costs={40,60,90,130,180,250,340,450,600,800};
        static readonly int[] Growth={0,6,12,18,23,28,33,37,41,45,48};
        static int Index(ModRarity rarity)
        {
            int i=(int)rarity;
            if(i<0 || i>=Names.Length) throw new ArgumentOutOfRangeException(nameof(rarity));
            return i;
        }
        internal static string Name(ModRarity rarity)=>Names[Index(rarity)];
        internal static string Color(ModRarity rarity)=>Colors[Index(rarity)];
        internal static int InitialBudget(ModRarity rarity)=>Initial[Index(rarity)];
        internal static int FinalBudget(ModRarity rarity)=>Final[Index(rarity)];
        internal static int NativeSlots(ModRarity rarity)=>Native[Index(rarity)];
        internal static int ExtraSlots(ModRarity rarity)=>Extra[Index(rarity)];
        internal static int ExtensionSlots(ModRarity rarity)=>Extension[Index(rarity)];
        internal static ModRarity RollRarity(int roll)
        {
            if(roll<0 || roll>=10000) throw new ArgumentOutOfRangeException(nameof(roll));
            for(int i=0;i<Weights.Length;i++) { if(roll<Weights[i]) return (ModRarity)i; roll-=Weights[i]; }
            throw new InvalidOperationException();
        }
        internal static int[] QualityWeights(int maturity)
        {
            if(maturity<0 || maturity>100) throw new ArgumentOutOfRangeException(nameof(maturity));
            int[] low={6000,2800,1000,190,10}, high={2000,2500,3000,2000,500};
            var result=new int[5]; int sum=0;
            for(int i=1;i<5;i++){result[i]=(low[i]*(100-maturity)+high[i]*maturity)/100;sum+=result[i];}
            result[0]=10000-sum; return result;
        }
        internal static int RewriteCost(ModRarity rarity,int attempts)
        {
            if(attempts<0) throw new ArgumentOutOfRangeException(nameof(attempts));
            long cost=(long)Multipliers[Index(rarity)]*(100L+15L*attempts);
            return (int)Math.Min(int.MaxValue,(cost+99)/100);
        }
        internal static int UpgradeCost(int level)
        {
            if(level<0 || level>=Costs.Length) throw new ArgumentOutOfRangeException(nameof(level));
            return Costs[level];
        }
        internal static int GrowthPercent(int level)
        {
            if(level<0 || level>=Growth.Length) throw new ArgumentOutOfRangeException(nameof(level));
            return Growth[level];
        }
        internal static bool Fits(ModRarity rarity,int unlockedBudget,int core,int affix,int synergy,int native,int extra,int extension)
        {
            return unlockedBudget>=InitialBudget(rarity) && unlockedBudget<=FinalBudget(rarity)
                && core>0 && affix>=0 && synergy>=0 && (long)core+affix+synergy<=unlockedBudget
                && native>=0 && native<=NativeSlots(rarity) && extra>=0 && extra<=ExtraSlots(rarity)
                && extension>=0 && extension<=ExtensionSlots(rarity);
        }
    }
}
