using System.Collections.Generic;
namespace NOEMA.Combat
{
    internal sealed class MechanismTriggerLedger
    {
        readonly HashSet<string> fired=new HashSet<string>();
        int turn=-1;
        internal bool TryFire(int currentTurn,int owner,string operation)
        {
            if(currentTurn<turn || string.IsNullOrEmpty(operation))return false;
            if(currentTurn!=turn){fired.Clear();turn=currentTurn;}
            return fired.Add(owner+":"+operation);
        }
    }
}
