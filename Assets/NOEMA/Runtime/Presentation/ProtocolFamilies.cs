using NOEMA.Combat;
namespace NOEMA.Presentation
{
    // Display taxonomy only; no changes to reward RNG or combat.
    internal static class ProtocolFamilies
    {
        internal static readonly string[] Ids={"RECURSION","OVERDRIVE","BASTION","ECO","CHRONOS","GLITCH","NEXUS","GENESIS"};
        internal static readonly string[] Names={"递归","超频","壁垒","循环","时序","异常","共鸣","原初"};
        internal static readonly string[] Descriptions={"重复与复制","输出与热量","护盾与反制","能源效率","预测与延迟","规则变异","双AI协作","稳定与通用"};
        internal static int Index(Mod type)
        {
            switch(type)
            {
                case Mod.Echo: case Mod.Copy: return 0;
                case Mod.Boost: return 7;
                case Mod.Trim: return 5;
                case Mod.Cool: case Mod.Power: case Mod.Regen: return 3;
                default: return 7;
            }
        }
        internal static string Name(Mod type)=>Names[Index(type)];
    }
}
