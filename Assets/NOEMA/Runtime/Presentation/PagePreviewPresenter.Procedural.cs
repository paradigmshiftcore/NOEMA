using System.Linq;
using NOEMA.Combat;
using NOEMA.Dive;
using UnityEngine;
using UnityEngine.UIElements;
namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        string proceduralDetailId;
        int proceduralDetailOwner;
        static readonly string[] RarityColors={"#B5BDC8","#65D58B","#559DFF","#B180FF","#FF9D36","#FF526D"};
        static string ProceduralSummary(ProceduralModInstance m)
        {
            return ProceduralModRules.Name(m.rarity)+" · "+m.familyId+" · Lv."+m.level+"\n"+
                ProceduralAbilityCatalog.Find(m.coreId).Label+" · "+m.gb+" GB / "+m.watts+" W\n"+
                string.Join(" / ",m.affixes.Select(a=>ProceduralAbilityCatalog.Find(a.abilityId).Label+" T"+a.tier+" "+a.value));
        }
        static void StyleProcedural(VisualElement element,ProceduralModInstance m)
        {
            if(ColorUtility.TryParseHtmlString(RarityColors[(int)m.rarity],out var color))
            {
                element.style.borderTopColor=color;element.style.borderTopWidth=2;
                element.style.borderRightColor=color;element.style.borderRightWidth=2;
                element.style.borderBottomColor=color;element.style.borderBottomWidth=2;
            }
            int family=System.Array.IndexOf(ProtocolFamilies.Ids,m.familyId);
            if(family>=0)element.AddToClassList("family-"+family);
            element.style.whiteSpace=WhiteSpace.Normal;
        }
        ProceduralModInstance SelectedProcedural()
        {
            var expedition=session.ActiveExpedition??session.SavedExpedition;
            if(expedition==null || proceduralDetailId==null || proceduralDetailOwner<0 || proceduralDetailOwner>=expedition.Builds.Length)return null;
            return expedition.ProceduralInventory(proceduralDetailOwner).inventory.FirstOrDefault(m=>m.id==proceduralDetailId);
        }
        void BindProceduralDetail(VisualElement content,ProceduralModInstance item)
        {
            var panel=new VisualElement();panel.AddToClassList("panel");StyleProcedural(panel,item);content.Add(panel);
            panel.Add(new Label(ProceduralSummary(item)));
            panel.Add(new Label("所属 AI："+item.ownerId+" · 成熟度 "+item.maturity+"% · 预算 "+item.budget));
            panel.Add(new Label("实例："+item.id));
            foreach(var page in new[]{"Enhancement","Evolution","Recompilation","Salvage"})
            {var target=page;Add(content,ModOperationName(target),()=>{if(!router.Busy)router.Open(target);});}
        }
        void BindProceduralArchive(VisualElement parent,Expedition expedition)
        {
            var section=new VisualElement();section.AddToClassList("panel");parent.Add(section);
            section.Add(new Label("随机 MOD 档案"));
            int owner=0;string family="全部";int rarity=-1;
            var filters=new VisualElement();filters.AddToClassList("nav");section.Add(filters);
            var list=new VisualElement();list.AddToClassList("tiles");section.Add(list);
            var detail=new Label();detail.style.whiteSpace=WhiteSpace.Normal;section.Add(detail);
            void Refresh()
            {
                list.Clear();detail.text="选择实例查看详情";
                var state=expedition.ProceduralInventory(owner);
                var build=expedition.Builds[owner];
                list.Add(new Label(build.AiId+" · "+(build.Storage+state.inventory.Sum(m=>m.gb))+"/"+build.Capacity+" GB"));
                foreach(var m in state.inventory.Where(m=>(family=="全部" || m.familyId==family)&&(rarity<0 || (int)m.rarity==rarity)).OrderByDescending(m=>m.rarity).ThenByDescending(m=>m.level))
                {
                    var item=m;
                    var b=new Button(()=>{if(router.Busy)return;proceduralDetailId=item.id;proceduralDetailOwner=owner;router.Open("MODDetail");}){text=ProceduralSummary(item)};
                    b.AddToClassList("tile");StyleProcedural(b,item);list.Add(b);
                }
            }
            for(int i=0;i<expedition.Builds.Length;i++){int n=i;Add(filters,expedition.Builds[i].AiId,()=>{owner=n;Refresh();});}
            var families=new System.Collections.Generic.List<string>{"全部"};families.AddRange(ProtocolFamilies.Ids);
            var f=new DropdownField("家族",families,0);f.RegisterValueChangedCallback(e=>{family=e.newValue;Refresh();});filters.Add(f);
            var rarities=new System.Collections.Generic.List<string>{"全部"};
            for(int i=0;i<6;i++)rarities.Add(ProceduralModRules.Name((ModRarity)i));
            var r=new DropdownField("稀有度",rarities,0);r.RegisterValueChangedCallback(e=>{rarity=rarities.IndexOf(e.newValue)-1;Refresh();});filters.Add(r);
            Refresh();
        }
    }
}
