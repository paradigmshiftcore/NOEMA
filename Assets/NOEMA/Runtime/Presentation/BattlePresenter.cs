using System;
using NOEMA.Combat;

namespace NOEMA.Presentation
{
    internal sealed class BattleViewModel
    {
        internal readonly int Turn, Energy, Active, EnemyHp, EnemyMax;
        internal readonly bool Over;
        internal BattleViewModel(Battle battle)
        {
            Turn=battle.Turn; Energy=battle.Energy; Active=battle.Active;
            EnemyHp=battle.Enemy; EnemyMax=battle.MaxHp; Over=battle.Over;
        }
    }
    internal sealed class BattlePresenter
    {
        readonly Action<string> dispatch;
        internal BattlePresenter(Action<string> dispatch) { this.dispatch=dispatch ?? throw new ArgumentNullException(nameof(dispatch)); }
        internal BattleViewModel Read(Battle battle)=>new BattleViewModel(battle);
        internal void EndTurn()=>dispatch("end");
        internal void Swap()=>dispatch("swap");
    }
}
