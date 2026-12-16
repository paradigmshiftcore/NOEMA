using System;

namespace NOEMA.Combat
{
    internal enum NativeTarget { Self, Ally, Enemy }
    internal static class NativeSkillTargets
    {
        internal static NativeTarget For(int code)
        {
            switch(code)
            {
                case 1: case 7: case 11: case 12: case 13: case 15: case 16: case 17: case 18: case 20: return NativeTarget.Enemy;
                case 3: case 6: case 9: return NativeTarget.Ally;
                case 0: case 2: case 4: case 5: case 8: case 10: case 14: case 19: case 21: return NativeTarget.Self;
                default: throw new ArgumentOutOfRangeException(nameof(code));
            }
        }
    }
}
