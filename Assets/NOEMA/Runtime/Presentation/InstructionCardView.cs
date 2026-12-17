using NOEMA.Combat;
using UnityEngine;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal static class InstructionCardView
    {
        static readonly string[] English={"BLADE GENERATION","BLADE CONVERGENCE","RECURSIVE BLADE","BLADE AEGIS","INFINITE FIELD","RECOVERY PROTOCOL","DEFENSE PROTOCOL","COUNTER EXECUTION","IMPACT ANALYSIS","ARMOR RECONSTRUCTION","EMERGENCY COOLING","HEAVY STRIKE","INSTANT SNIPE","FUTURE COORDINATE","MEMORY READ","MIRROR EXECUTION","PROGRAM INJECTION","SELF REPLICATION","LOGIC BLOCK","REACTOR START","THERMAL STRIKE","EMERGENCY VENT","ETERNAL BLADE FIELD"};
        static readonly string[] FieldNames={"永恒剑域","递归剑域","超频剑域","守护剑域","节能剑域","时序剑域","异常剑域","共鸣剑域","创生剑域"};
        internal static string DisplayName(Card c)=>c.SpawnBlade && c.Code>=3 && c.Code<=11 && c.Code!=4?"创生"+c.Name:c.AdvancedMode>0?new[]{"","盾击","时序重击","热能回收","常驻递归"}[c.AdvancedMode]:c.Code==11 && c.RelayAttackSource!=null?"共鸣重击":c.Code==4?(c.FieldMode>=3?new[]{"递归无限剑域","超频无限剑域","节能无限剑域","异常无限剑域"}[c.FieldMode-3]:c.FieldMode==1?"守护无限剑域":c.FieldMode==2?"时序无限剑域":c.SpawnBlade?"创生无限剑域":c.RelayAttackSource!=null?"共鸣无限剑域":c.Name):c.TimedMode!=TimedProgramKind.None?new[]{"","持续递归","异常递归","持续重构","持续散热","循环解析"}[(int)c.TimedMode]:c.ShieldMode!=ShieldResponseKind.None?(c.ShieldMode==ShieldResponseKind.Counter?"反击":c.ShieldMode==ShieldResponseKind.BreakRefund?"能源":"继承")+(c.Code==3?"护体":"防御"):c.UtilityMode>0?new[]{"","循环回收","护盾回收","能源回收","时序防御","时序冲击","守护解析","守护反制","能源反制","循环重构","溢出重构","时序重构","守护散热"}[c.UtilityMode]:c.SupportMode>0?new[]{"","守护递归","时序递归","循环护体","时序护体"}[c.SupportMode]:c.Code==1 && c.SpawnBlade?"创生归一":c.Code==0 && c.GenerationMode>0?new[]{"剑影生成","递归剑影","过载剑影","守护剑影","能源剑影","未来剑影"}[c.GenerationMode]:c.Code==22?FieldNames[(int)c.ProgramMode]:c.ReleaseMode==1?"超频归一":c.ReleaseMode==2?"逆向归一":c.BladeShield?"剑盾归一":c.DelayBlades?"未来归一":c.RetainBlades?"循环归一":c.Name;
        static readonly string[] FieldEnglish={"ETERNAL BLADE FIELD","RECURSIVE FIELD","THERMAL FIELD","GUARD FIELD","ENERGY FIELD","TEMPORAL FIELD","GLITCH FIELD","RESONANCE FIELD","GENESIS FIELD"};
        static string EnglishName(Card c)=>c.SpawnBlade && c.Code>=3 && c.Code<=11 && c.Code!=4?"GENESIS "+English[c.Code]:c.AdvancedMode>0?new[]{"","SHIELD STRIKE","TEMPORAL STRIKE","THERMAL RECOVERY","PERMANENT RECURSION"}[c.AdvancedMode]:c.Code==11 && c.RelayAttackSource!=null?"RESONANCE STRIKE":c.Code==4?(c.FieldMode>=3?new[]{"RECURSIVE INFINITE FIELD","THERMAL INFINITE FIELD","ENERGY INFINITE FIELD","GLITCH INFINITE FIELD"}[c.FieldMode-3]:c.FieldMode==1?"GUARD INFINITE FIELD":c.FieldMode==2?"TEMPORAL INFINITE FIELD":c.SpawnBlade?"GENESIS INFINITE FIELD":c.RelayAttackSource!=null?"RESONANCE INFINITE FIELD":English[4]):c.TimedMode!=TimedProgramKind.None?new[]{"","SUSTAINED RECURSION","GLITCH RECURSION","SUSTAINED REPAIR","SUSTAINED COOLING","RECURSIVE ANALYSIS"}[(int)c.TimedMode]:c.ShieldMode!=ShieldResponseKind.None?(c.ShieldMode==ShieldResponseKind.Counter?"COUNTER":c.ShieldMode==ShieldResponseKind.BreakRefund?"ENERGY":"INHERITED")+(c.Code==3?" AEGIS":" DEFENSE"):c.UtilityMode>0?new[]{"","RECURSIVE RECOVERY","GUARD RECOVERY","ENERGY RECOVERY","TEMPORAL DEFENSE","TEMPORAL IMPACT","GUARD ANALYSIS","GUARD COUNTER","ENERGY COUNTER","RECURSIVE REPAIR","OVERFLOW REPAIR","TEMPORAL REPAIR","GUARD COOLING"}[c.UtilityMode]:c.SupportMode>0?new[]{"","GUARD RECURSION","TEMPORAL RECURSION","RECYCLING AEGIS","TEMPORAL AEGIS"}[c.SupportMode]:c.Code==1 && c.SpawnBlade?"GENESIS CONVERGENCE":c.Code==0 && c.GenerationMode>0?new[]{"BLADE GENERATION","RECURSIVE BLADE","THERMAL BLADE","GUARD BLADE","ENERGY BLADE","FUTURE BLADE"}[c.GenerationMode]:c.Code==22?FieldEnglish[(int)c.ProgramMode]:c.ReleaseMode==1?"THERMAL CONVERGENCE":c.ReleaseMode==2?"INVERSE CONVERGENCE":c.BladeShield?"BLADE SHIELD":c.DelayBlades?"FUTURE CONVERGENCE":c.RetainBlades?"RECURSIVE CONVERGENCE":English[c.Code];
        static void IgnorePicking(VisualElement element)
        {
            element.pickingMode=PickingMode.Ignore;
            foreach(var child in element.Children())IgnorePicking(child);
        }
        static Label Small(string value)
        {
            var label=new Label(value);label.style.color=(Color)new Color32(169,184,197,255);label.style.fontSize=14;label.pickingMode=PickingMode.Ignore;return label;
        }
        internal static VisualElement Create(Card c,string owner,bool compact,int? slots=null)
        {
            var root=new VisualElement();
            root.style.backgroundColor=(Color)new Color32(25,39,53,255);
            root.style.marginTop=6;root.style.marginBottom=6;root.style.marginLeft=6;root.style.marginRight=6;
            root.style.paddingTop=compact?6:12;root.style.paddingBottom=compact?6:12;root.style.paddingLeft=compact?6:12;root.style.paddingRight=compact?6:12;
            root.style.borderTopWidth=1;root.style.borderBottomWidth=1;root.style.borderLeftWidth=1;root.style.borderRightWidth=1;
            var border=(Color)new Color32(129,149,168,255);
            root.style.borderTopColor=border;root.style.borderBottomColor=border;root.style.borderLeftColor=border;root.style.borderRightColor=border;
            root.style.borderTopLeftRadius=12;root.style.borderTopRightRadius=12;root.style.borderBottomLeftRadius=12;root.style.borderBottomRightRadius=12;
            void Line(string value,int size,bool center=false)
            {
                var label=new Label(value);label.style.fontSize=size;label.style.color=Color.white;label.style.whiteSpace=WhiteSpace.Normal;
                if(center)label.style.unityTextAlign=TextAnchor.MiddleCenter;
                root.Add(label);
            }
            var header=new VisualElement();header.style.flexDirection=FlexDirection.Row;header.style.justifyContent=Justify.SpaceBetween;
            header.Add(Small(c.Cost+" Wh"));header.Add(Small((c.Heat>0?"+":"")+c.Heat+"°C"));root.Add(header);
            if(!compact)root.Add(new InstructionGlyph(c.Code,c.Code==22?(int)c.ProgramMode:0));
            if(!compact)Line(owner,16);
            Line(DisplayName(c),compact?17:28,true);
            if(!compact && c.Code>=0 && c.Code<English.Length)Line(EnglishName(c),14,true);
            var tags=new VisualElement();tags.style.flexDirection=FlexDirection.Row;tags.style.flexWrap=Wrap.Wrap;tags.style.justifyContent=Justify.Center;
            foreach(var raw in (c.Properties.Summary()+(c.Temporary?" · 临时":"")).Split('·'))
            {
                if(string.IsNullOrWhiteSpace(raw))continue;
                var tag=Small(raw.Trim());tag.style.backgroundColor=(Color)new Color32(52,68,81,255);
                tag.style.paddingLeft=8;tag.style.paddingRight=8;tag.style.marginLeft=3;tag.style.marginRight=3;tag.style.marginBottom=4;
                tag.style.borderTopLeftRadius=8;tag.style.borderTopRightRadius=8;tag.style.borderBottomLeftRadius=8;tag.style.borderBottomRightRadius=8;tags.Add(tag);
            }
            root.Add(tags);
            Line(c.Description,compact?13:19,true);
            if(slots.HasValue && !c.Temporary)
            {
                Line("MOD 插槽 "+slots.Value+" / 2",14,true);
                var sockets=new VisualElement();sockets.style.flexDirection=FlexDirection.Row;sockets.style.justifyContent=Justify.Center;
                for(int i=0;i<2;i++)
                {
                    var socket=Small(i<slots.Value?"MOD":"+");socket.style.width=42;socket.style.height=36;socket.style.unityTextAlign=TextAnchor.MiddleCenter;
                    socket.style.marginLeft=4;socket.style.marginRight=4;
                    socket.style.borderTopWidth=1;socket.style.borderBottomWidth=1;socket.style.borderLeftWidth=1;socket.style.borderRightWidth=1;
                    socket.style.borderTopColor=border;socket.style.borderBottomColor=border;socket.style.borderLeftColor=border;socket.style.borderRightColor=border;sockets.Add(socket);
                }
                root.Add(sockets);
            }
            IgnorePicking(root);
            return root;
        }
    }
}
