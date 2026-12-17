using System;
namespace NOEMA.Combat
{
    internal enum MechanismTrigger { NativeExecution, AfterConsumption, TurnDiscard, VoluntarySwap, AfterCast }
    internal enum MechanismOperation { RetainBlades, RetainImpact, FollowUp, ShieldImpact, BladeRefund, BladeShield, DiscardBlades, DelayBlades, HeatStrike, SwapGuard, SpawnBlade, RelayAttack, RelayCool, GenerationRepeat, GenerationThermal, GenerationGuard, GenerationEnergy, GenerationFuture, ReleaseThermal, ReleaseInverse, RecursiveGuard, RecursiveFuture, AegisRefund, AegisFuture, RecoveryRetain, RecoveryGuard, RecoveryEnergy, DefenseFuture, ImpactFuture, ImpactGuard, CounterGuard, CounterEnergy, RepairRetain, RepairGuard, RepairFuture, CoolingGuard, ShieldCounter, ShieldBreak, ShieldCarry, TimedRecursion, TimedDiscard, TimedRepair, TimedCooling, TimedImpact, InfiniteGuard, InfiniteFuture, InfiniteRepeat, InfiniteThermal, InfiniteEnergy, InfiniteDiscard, StrikeGuard, StrikeFuture, RecoveryThermal, PermanentRecursion }
    internal sealed class MechanismDefinition
    {
        internal readonly string Id;
        internal readonly int Code;
        internal readonly MechanismTrigger Trigger;
        internal readonly MechanismOperation Operation;
        internal MechanismDefinition(string id,int code,MechanismTrigger trigger,MechanismOperation operation)
        {Id=id;Code=code;Trigger=trigger;Operation=operation;}
    }
    internal static class ProceduralMechanisms
    {
        static readonly MechanismDefinition[] Definitions={
            new MechanismDefinition("aegis.spawn",3,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("recovery.spawn",5,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("strike.spawn",11,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("repair.spawn",9,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("defense.spawn",6,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("impact.spawn",8,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("strike.guard",11,MechanismTrigger.NativeExecution,MechanismOperation.StrikeGuard),
            new MechanismDefinition("strike.future",11,MechanismTrigger.NativeExecution,MechanismOperation.StrikeFuture),
            new MechanismDefinition("strike.relay",11,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("recovery.thermal",5,MechanismTrigger.NativeExecution,MechanismOperation.RecoveryThermal),
            new MechanismDefinition("recursive.permanent",2,MechanismTrigger.NativeExecution,MechanismOperation.PermanentRecursion),
            new MechanismDefinition("infinite.repeat",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteRepeat),
            new MechanismDefinition("infinite.thermal",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteThermal),
            new MechanismDefinition("infinite.energy",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteEnergy),
            new MechanismDefinition("infinite.discard",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteDiscard),
            new MechanismDefinition("infinite.guard",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteGuard),
            new MechanismDefinition("infinite.future",4,MechanismTrigger.NativeExecution,MechanismOperation.InfiniteFuture),
            new MechanismDefinition("infinite.relay",4,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("infinite.spawn",4,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("recursive.sustain",2,MechanismTrigger.NativeExecution,MechanismOperation.TimedRecursion),
            new MechanismDefinition("recursive.discard",2,MechanismTrigger.NativeExecution,MechanismOperation.TimedDiscard),
            new MechanismDefinition("repair.sustain",9,MechanismTrigger.NativeExecution,MechanismOperation.TimedRepair),
            new MechanismDefinition("cooling.sustain",10,MechanismTrigger.NativeExecution,MechanismOperation.TimedCooling),
            new MechanismDefinition("impact.sustain",8,MechanismTrigger.NativeExecution,MechanismOperation.TimedImpact),
            new MechanismDefinition("aegis.counter",3,MechanismTrigger.NativeExecution,MechanismOperation.ShieldCounter),
            new MechanismDefinition("aegis.break",3,MechanismTrigger.NativeExecution,MechanismOperation.ShieldBreak),
            new MechanismDefinition("defense.counter",6,MechanismTrigger.NativeExecution,MechanismOperation.ShieldCounter),
            new MechanismDefinition("defense.break",6,MechanismTrigger.NativeExecution,MechanismOperation.ShieldBreak),
            new MechanismDefinition("defense.carry",6,MechanismTrigger.NativeExecution,MechanismOperation.ShieldCarry),
            new MechanismDefinition("counter.guard",7,MechanismTrigger.NativeExecution,MechanismOperation.CounterGuard),
            new MechanismDefinition("counter.energy",7,MechanismTrigger.NativeExecution,MechanismOperation.CounterEnergy),
            new MechanismDefinition("counter.relay",7,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("repair.retain",9,MechanismTrigger.NativeExecution,MechanismOperation.RepairRetain),
            new MechanismDefinition("repair.guard",9,MechanismTrigger.NativeExecution,MechanismOperation.RepairGuard),
            new MechanismDefinition("repair.future",9,MechanismTrigger.NativeExecution,MechanismOperation.RepairFuture),
            new MechanismDefinition("cooling.guard",10,MechanismTrigger.NativeExecution,MechanismOperation.CoolingGuard),
            new MechanismDefinition("cooling.relay",10,MechanismTrigger.AfterCast,MechanismOperation.RelayCool),
            new MechanismDefinition("recovery.retain",5,MechanismTrigger.NativeExecution,MechanismOperation.RecoveryRetain),
            new MechanismDefinition("recovery.guard",5,MechanismTrigger.NativeExecution,MechanismOperation.RecoveryGuard),
            new MechanismDefinition("recovery.energy",5,MechanismTrigger.NativeExecution,MechanismOperation.RecoveryEnergy),
            new MechanismDefinition("recovery.relay",5,MechanismTrigger.AfterCast,MechanismOperation.RelayCool),
            new MechanismDefinition("defense.future",6,MechanismTrigger.NativeExecution,MechanismOperation.DefenseFuture),
            new MechanismDefinition("impact.future",8,MechanismTrigger.NativeExecution,MechanismOperation.ImpactFuture),
            new MechanismDefinition("impact.guard",8,MechanismTrigger.NativeExecution,MechanismOperation.ImpactGuard),
            new MechanismDefinition("release.spawn",1,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("recursive.guard",2,MechanismTrigger.NativeExecution,MechanismOperation.RecursiveGuard),
            new MechanismDefinition("recursive.future",2,MechanismTrigger.NativeExecution,MechanismOperation.RecursiveFuture),
            new MechanismDefinition("recursive.relay",2,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("aegis.refund",3,MechanismTrigger.AfterConsumption,MechanismOperation.AegisRefund),
            new MechanismDefinition("aegis.future",3,MechanismTrigger.NativeExecution,MechanismOperation.AegisFuture),
            new MechanismDefinition("generation.future",0,MechanismTrigger.NativeExecution,MechanismOperation.GenerationFuture),
            new MechanismDefinition("release.thermal",1,MechanismTrigger.NativeExecution,MechanismOperation.ReleaseThermal),
            new MechanismDefinition("release.inverse",1,MechanismTrigger.NativeExecution,MechanismOperation.ReleaseInverse),
            new MechanismDefinition("release.relay",1,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("generation.repeat",0,MechanismTrigger.NativeExecution,MechanismOperation.GenerationRepeat),
            new MechanismDefinition("generation.thermal",0,MechanismTrigger.NativeExecution,MechanismOperation.GenerationThermal),
            new MechanismDefinition("generation.guard",0,MechanismTrigger.NativeExecution,MechanismOperation.GenerationGuard),
            new MechanismDefinition("generation.energy",0,MechanismTrigger.NativeExecution,MechanismOperation.GenerationEnergy),
            new MechanismDefinition("relay.attack",6,MechanismTrigger.AfterCast,MechanismOperation.RelayAttack),
            new MechanismDefinition("relay.cool",0,MechanismTrigger.AfterCast,MechanismOperation.RelayCool),
            new MechanismDefinition("swap.guard",6,MechanismTrigger.AfterCast,MechanismOperation.SwapGuard),
            new MechanismDefinition("blade.spawn",0,MechanismTrigger.AfterCast,MechanismOperation.SpawnBlade),
            new MechanismDefinition("blade.delay",1,MechanismTrigger.NativeExecution,MechanismOperation.DelayBlades),
            new MechanismDefinition("heat.strike",11,MechanismTrigger.NativeExecution,MechanismOperation.HeatStrike),
            new MechanismDefinition("blade.discard",0,MechanismTrigger.TurnDiscard,MechanismOperation.DiscardBlades),
            new MechanismDefinition("blade.retain",1,MechanismTrigger.NativeExecution,MechanismOperation.RetainBlades),
            new MechanismDefinition("impact.retain",7,MechanismTrigger.NativeExecution,MechanismOperation.RetainImpact),
            new MechanismDefinition("repeat.partial",1,MechanismTrigger.NativeExecution,MechanismOperation.FollowUp),
            new MechanismDefinition("shield.impact",6,MechanismTrigger.NativeExecution,MechanismOperation.ShieldImpact),
            new MechanismDefinition("blade.recovery",1,MechanismTrigger.AfterConsumption,MechanismOperation.BladeRefund),
            new MechanismDefinition("blade.shield",1,MechanismTrigger.NativeExecution,MechanismOperation.BladeShield)
        };
        internal static MechanismDefinition Find(string id)=>Array.Find(Definitions,d=>d.Id==id);
        internal static bool Attach(Card c,string id,string source)
        {
            var d=Find(id);
            if(d==null || c.Code!=d.Code)return false;
            switch(d.Operation)
            {
                case MechanismOperation.StrikeGuard:
                case MechanismOperation.StrikeFuture:
                case MechanismOperation.RecoveryThermal:
                case MechanismOperation.PermanentRecursion:
                    if(c.AdvancedMode!=0 || c.UtilityMode!=0 || c.SupportMode!=0 || c.TimedMode!=TimedProgramKind.None || c.HeatStrike)return false;
                    c.AdvancedMode=d.Operation==MechanismOperation.StrikeGuard?1:d.Operation==MechanismOperation.StrikeFuture?2:d.Operation==MechanismOperation.RecoveryThermal?3:4;
                    c.AdvancedSource=source;break;
                case MechanismOperation.InfiniteRepeat:
                case MechanismOperation.InfiniteThermal:
                case MechanismOperation.InfiniteEnergy:
                case MechanismOperation.InfiniteDiscard:
                    if(c.FieldMode!=0)return false;
                    c.FieldMode=d.Operation==MechanismOperation.InfiniteRepeat?3:d.Operation==MechanismOperation.InfiniteThermal?4:d.Operation==MechanismOperation.InfiniteEnergy?5:6;
                    if(c.FieldMode==4)c.Heat+=12;
                    c.FieldSource=source;break;
                case MechanismOperation.InfiniteGuard:
                case MechanismOperation.InfiniteFuture:
                    if(c.FieldMode!=0)return false;
                    c.FieldMode=d.Operation==MechanismOperation.InfiniteGuard?1:2;c.FieldSource=source;break;
                case MechanismOperation.TimedRecursion:
                case MechanismOperation.TimedDiscard:
                case MechanismOperation.TimedRepair:
                case MechanismOperation.TimedCooling:
                case MechanismOperation.TimedImpact:
                    if(c.AdvancedMode!=0 || c.TimedMode!=TimedProgramKind.None || c.SupportMode!=0 || c.UtilityMode!=0)return false;
                    c.TimedMode=d.Operation==MechanismOperation.TimedRecursion?TimedProgramKind.Recursion:d.Operation==MechanismOperation.TimedDiscard?TimedProgramKind.DiscardBlades:d.Operation==MechanismOperation.TimedRepair?TimedProgramKind.Repair:d.Operation==MechanismOperation.TimedCooling?TimedProgramKind.Cooling:TimedProgramKind.Impact;
                    c.TimedSource=source;break;
                case MechanismOperation.ShieldCounter:
                case MechanismOperation.ShieldBreak:
                case MechanismOperation.ShieldCarry:
                    if(c.ShieldMode!=ShieldResponseKind.None || c.SupportMode!=0 || c.UtilityMode!=0)return false;
                    c.ShieldMode=d.Operation==MechanismOperation.ShieldCounter?ShieldResponseKind.Counter:d.Operation==MechanismOperation.ShieldBreak?ShieldResponseKind.BreakRefund:ShieldResponseKind.Carry;
                    c.ShieldSource=source;break;
                case MechanismOperation.CounterGuard:
                case MechanismOperation.CounterEnergy:
                case MechanismOperation.RepairRetain:
                case MechanismOperation.RepairGuard:
                case MechanismOperation.RepairFuture:
                case MechanismOperation.CoolingGuard:
                    if(c.AdvancedMode!=0 || c.UtilityMode!=0 || c.TimedMode!=TimedProgramKind.None || c.ShieldMode!=ShieldResponseKind.None)return false;
                    c.UtilityMode=d.Operation==MechanismOperation.CounterGuard?7:d.Operation==MechanismOperation.CounterEnergy?8:d.Operation==MechanismOperation.RepairRetain?9:d.Operation==MechanismOperation.RepairGuard?10:d.Operation==MechanismOperation.RepairFuture?11:12;
                    c.UtilitySource=source;break;
                case MechanismOperation.RecoveryRetain:
                case MechanismOperation.RecoveryGuard:
                case MechanismOperation.RecoveryEnergy:
                case MechanismOperation.DefenseFuture:
                case MechanismOperation.ImpactFuture:
                case MechanismOperation.ImpactGuard:
                    if(c.AdvancedMode!=0 || c.UtilityMode!=0 || c.TimedMode!=TimedProgramKind.None || c.ShieldMode!=ShieldResponseKind.None)return false;
                    c.UtilityMode=d.Operation==MechanismOperation.RecoveryRetain?1:d.Operation==MechanismOperation.RecoveryGuard?2:d.Operation==MechanismOperation.RecoveryEnergy?3:d.Operation==MechanismOperation.DefenseFuture?4:d.Operation==MechanismOperation.ImpactFuture?5:6;
                    c.UtilitySource=source;break;
                case MechanismOperation.RecursiveGuard:
                case MechanismOperation.RecursiveFuture:
                case MechanismOperation.AegisRefund:
                case MechanismOperation.AegisFuture:
                    if(c.AdvancedMode!=0 || c.SupportMode!=0 || c.TimedMode!=TimedProgramKind.None || c.ShieldMode!=ShieldResponseKind.None)return false;
                    c.SupportMode=d.Operation==MechanismOperation.RecursiveGuard?1:d.Operation==MechanismOperation.RecursiveFuture?2:d.Operation==MechanismOperation.AegisRefund?3:4;
                    c.SupportSource=source;break;
                case MechanismOperation.ReleaseThermal:
                case MechanismOperation.ReleaseInverse:
                    if(c.ReleaseMode!=0 || c.BladeShield || c.DelayBlades || c.RetainBlades || c.BladeRecovery || c.Repeat!=0)return false;
                    c.ReleaseMode=d.Operation==MechanismOperation.ReleaseThermal?1:2;c.ReleaseSource=source;break;
                case MechanismOperation.GenerationFuture:
                    if(c.GenerationMode!=0)return false;c.GenerationMode=5;c.GenerationSource=source;break;
                case MechanismOperation.GenerationRepeat:
                case MechanismOperation.GenerationThermal:
                case MechanismOperation.GenerationGuard:
                case MechanismOperation.GenerationEnergy:
                    if(c.GenerationMode!=0)return false;
                    c.GenerationMode=d.Operation==MechanismOperation.GenerationRepeat?1:d.Operation==MechanismOperation.GenerationThermal?2:d.Operation==MechanismOperation.GenerationGuard?3:4;
                    if(c.GenerationMode==2)c.Heat+=12;
                    c.GenerationSource=source;break;
                case MechanismOperation.RelayAttack:if(c.RelayAttackSource!=null)return false;c.RelayAttackSource=source;break;
                case MechanismOperation.RelayCool:if(c.RelayCoolSource!=null)return false;c.RelayCoolSource=source;break;
                case MechanismOperation.SwapGuard:if(c.SwapGuard)return false;c.SwapGuard=true;c.SwapSource=source;break;
                case MechanismOperation.SpawnBlade:if(c.SpawnBlade)return false;c.SpawnBlade=true;c.SpawnSource=source;c.SpawnCode=id=="aegis.spawn"?6:id=="recovery.spawn"?10:id=="strike.spawn"?11:id=="repair.spawn"?9:id=="defense.spawn"?6:id=="impact.spawn"?8:0;break;
                case MechanismOperation.DelayBlades:if(c.ReleaseMode!=0 || c.DelayBlades || c.BladeShield || c.RetainBlades || c.Repeat!=0 || c.BladeRecovery || c.ProceduralDamage>0)return false;c.DelayBlades=true;c.DelaySource=source;break;
                case MechanismOperation.HeatStrike:if(c.HeatStrike || c.AdvancedMode!=0)return false;c.HeatStrike=true;break;
                case MechanismOperation.DiscardBlades:if(c.DiscardBlades)return false;c.DiscardBlades=true;c.DiscardSource=source;break;
                case MechanismOperation.RetainBlades:if(c.ReleaseMode!=0 || c.RetainBlades || c.BladeShield || c.DelayBlades)return false;c.RetainBlades=true;break;
                case MechanismOperation.RetainImpact:if(c.RetainImpact)return false;c.RetainImpact=true;break;
                case MechanismOperation.FollowUp:if(c.ReleaseMode!=0 || c.Repeat!=0 || c.BladeShield || c.DelayBlades)return false;c.Repeat=50;c.ModSources[Mod.Echo]=source;break;
                case MechanismOperation.ShieldImpact:if(c.ShieldImpact)return false;c.ShieldImpact=true;break;
                case MechanismOperation.BladeRefund:if(c.ReleaseMode!=0 || c.BladeRecovery || c.BladeShield || c.DelayBlades)return false;c.BladeRecovery=true;c.ModSources[Mod.Power]=source;break;
                case MechanismOperation.BladeShield:if(c.ReleaseMode!=0 || c.BladeShield || c.DelayBlades || c.RetainBlades || c.Repeat!=0 || c.BladeRecovery || c.ProceduralDamage>0)return false;c.BladeShield=true;break;
                default:return false;
            }
            return true;
        }
    }
}
