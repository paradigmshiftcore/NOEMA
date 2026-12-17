namespace NOEMA.Combat
{
    // Detached proposals only; economy and access policy must authorize commit.
    internal static class ProceduralGrowth
    {
        internal static ProceduralModInstance Upgrade(ProceduralModInstance source,int data,out int cost)
        {
            cost=0;
            if(ProceduralModValidator.Validate(source)!="" || source.level>=10)return null;
            int price=ProceduralModRules.UpgradeCost(source.level);
            if(data<price)return null;
            var next=source.Copy();next.level++;
            ProceduralModValidator.Price(next);
            if(ProceduralModValidator.Validate(next)!="")return null;
            cost=price;return next;
        }
        internal static ProceduralModInstance Mature(ProceduralModInstance source,int amount)
        {
            if(ProceduralModValidator.Validate(source)!="" || amount<=0 || amount>100-source.maturity)return null;
            var next=source.Copy();next.maturity+=amount;return next;
        }
        internal static ProceduralModInstance UnlockBudget(ProceduralModInstance source,int amount)
        {
            if(ProceduralModValidator.Validate(source)!="" || amount<=0 || amount>ProceduralModRules.FinalBudget(source.rarity)-source.budget)return null;
            var next=source.Copy();next.budget+=amount;return next;
        }
    }
}
