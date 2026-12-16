using System;
using System.Collections.Generic;
using System.Linq;

namespace NOEMA.Combat
{
    internal enum InstructionStage { Trigger, Condition, Execute, Feedback }

    internal sealed class InstructionStep
    {
        internal readonly InstructionStage Stage;
        internal readonly string Source, Operation;
        internal InstructionStep(InstructionStage stage,string source,string operation)
        { Stage=stage; Source=source; Operation=operation; }
    }

    // Describes the existing supported effects without introducing new combat rules.
    internal static class InstructionCompiler
    {
        internal static InstructionStep[] Describe(Card card)
        {
            var steps=new List<InstructionStep>{
                new InstructionStep(InstructionStage.Trigger,"native","manual-play"),
                new InstructionStep(InstructionStage.Condition,"native","validate-target-energy-heat-resource"),
                new InstructionStep(InstructionStage.Execute,"native","native-"+card.Code)
            };
            foreach(var mod in card.ModSources.OrderBy(p=>p.Key))
            {
                switch(mod.Key)
                {
                    case Mod.Boost:
                        steps.Add(new InstructionStep(InstructionStage.Execute,mod.Value,"extra-output")); break;
                    case Mod.Echo:
                        steps.Add(new InstructionStep(InstructionStage.Execute,mod.Value,"bounded-repeat")); break;
                    case Mod.Cool:
                        steps.Add(new InstructionStep(InstructionStage.Execute,mod.Value,"heat-adjustment")); break;
                    case Mod.Power:
                        steps.Add(new InstructionStep(InstructionStage.Execute,mod.Value,"heat-adjustment"));
                        steps.Add(new InstructionStep(InstructionStage.Feedback,mod.Value,"energy-refund")); break;
                }
            }
            return steps.OrderBy(s=>s.Stage).ToArray();
        }
    }
}
