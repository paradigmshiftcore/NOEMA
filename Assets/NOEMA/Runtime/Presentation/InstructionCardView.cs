using NOEMA.Combat;
using UnityEngine;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal static class InstructionCardView
    {
        static readonly string[] English={"BLADE GENERATION","BLADE CONVERGENCE","RECURSIVE BLADE","BLADE AEGIS","INFINITE FIELD","RECOVERY PROTOCOL","DEFENSE PROTOCOL","COUNTER EXECUTION","IMPACT ANALYSIS","ARMOR RECONSTRUCTION","EMERGENCY COOLING","HEAVY STRIKE","INSTANT SNIPE","FUTURE COORDINATE","MEMORY READ","MIRROR EXECUTION","PROGRAM INJECTION","SELF REPLICATION","LOGIC BLOCK","REACTOR START","THERMAL STRIKE","EMERGENCY VENT","ETERNAL BLADE FIELD"};
        static readonly string[] FieldNames={"永恒剑域","递归剑域","超频剑域","守护剑域","节能剑域","时序剑域","异常剑域","共鸣剑域","创生剑域"};
        internal static string DisplayName(Card c)=>c.Code==22?FieldNames[(int)c.ProgramMode]:c.BladeShield?"剑盾归一":c.DelayBlades?"未来归一":c.RetainBlades?"循环归一":c.Name;
        internal static VisualElement Create(Card c,string owner,bool compact,int? slots=null)
        {
            var root=new VisualElement();
            root.style.backgroundColor=new Color32(25,39,53,255);
            root.style.marginTop=6;root.style.marginBottom=6;root.style.marginLeft=6;root.style.marginRight=6;
            root.style.paddingTop=12;root.style.paddingBottom=12;root.style.paddingLeft=12;root.style.paddingRight=12;
            root.style.borderTopWidth=1;root.style.borderBottomWidth=1;root.style.borderLeftWidth=1;root.style.borderRightWidth=1;
            var border=new Color32(129,149,168,255);
            root.style.borderTopColor=border;root.style.borderBottomColor=border;root.style.borderLeftColor=border;root.style.borderRightColor=border;
            root.style.borderTopLeftRadius=12;root.style.borderTopRightRadius=12;root.style.borderBottomLeftRadius=12;root.style.borderBottomRightRadius=12;
            void Line(string value,int size,bool center=false)
            {
                var label=new Label(value);label.style.fontSize=size;label.style.color=Color.white;label.style.whiteSpace=WhiteSpace.Normal;
                if(center)label.style.unityTextAlign=TextAnchor.MiddleCenter;
                root.Add(label);
            }
            Line(c.Cost+" Wh     "+(c.Heat>0?"+":"")+c.Heat+"°C",compact?16:22);
            if(!compact)Line(owner,16);
            Line(DisplayName(c),compact?20:28,true);
            if(!compact && c.Code>=0 && c.Code<English.Length)Line(English[c.Code],14,true);
            Line(c.Properties.Summary()+(c.Temporary?" · 临时":""),14,true);
            Line(c.Description,compact?15:19,true);
            if(slots.HasValue && !c.Temporary)Line("MOD 插槽 "+slots.Value+" / 2",14,true);
            root.pickingMode=PickingMode.Ignore;
            foreach(var child in root.Children())child.pickingMode=PickingMode.Ignore;
            return root;
        }
    }
}
