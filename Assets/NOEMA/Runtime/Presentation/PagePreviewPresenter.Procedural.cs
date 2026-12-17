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
        void BindPermanentInventory(VisualElement parent)
        {
            var panel=new VisualElement();panel.AddToClassList("inventory-shell");parent.Add(panel);
            var profile=profileManager.Snapshot();
            if(profile==null){panel.Add(new Label(profileManager.Error));return;}
            string owner=profile.ais.FirstOrDefault()?.id;
            var selected=new System.Collections.Generic.HashSet<string>();
            var nav=new VisualElement();nav.AddToClassList("nav");panel.Add(nav);
            var columns=new VisualElement();columns.AddToClassList("inventory-columns");panel.Add(columns);
            var left=new VisualElement();left.AddToClassList("inventory-left");columns.Add(left);
            var right=new VisualElement();right.AddToClassList("inventory-right");columns.Add(right);
            var inventory=new ScrollView();inventory.AddToClassList("inventory-scroll");left.Add(inventory);
            var preview=new ScrollView();preview.AddToClassList("inventory-scroll");right.Add(preview);
            var footer=new VisualElement();footer.AddToClassList("inventory-footer");panel.Add(footer);
            var status=new Label();panel.Add(status);
            bool locked=session.ActiveExpedition!=null || session.HasUnfinishedDive;
            bool confirming=false;
            void Refresh()
            {
                inventory.Clear();preview.Clear();footer.Clear();
                var snapshot=profileManager.Snapshot();
                var ai=snapshot?.ais.Find(a=>a.id==owner);
                if(ai==null)return;
                inventory.Add(new Label("永久库存 · "+ai.Storage+"/"+ai.Capacity+" GB"));
                var tiles=new VisualElement();tiles.AddToClassList("tiles");inventory.Add(tiles);
                foreach(var m in ai.inventory)
                {
                    var id=m.id;
                    var tile=new Button(()=>{if(!selected.Add(id))selected.Remove(id);confirming=false;Refresh();}){text=ProceduralSummary(m)};
                    tile.AddToClassList("inventory-tile");StyleProcedural(tile,m);tile.EnableInClassList("selected",selected.Contains(id));tiles.Add(tile);
                }
                long freed=ai.inventory.Where(m=>selected.Contains(m.id)).Sum(m=>(long)m.gb);
                preview.Add(new Label("预计释放 "+freed+" GB · 删除后 "+(ai.Storage-freed)+"/"+ai.Capacity+" GB"));
                if(!profileManager.PreviewDiscard(owner,selected.ToArray(),out var impacts))
                {preview.Add(new Label(profileManager.Error));return;}
                preview.Add(new Label("受影响卡牌："+impacts.Count));
                foreach(var impact in impacts)
                {
                    preview.Add(new Label(impact.PresetName+" / "+impact.FrameId));
                    var row=new VisualElement();row.AddToClassList("inventory-compare");preview.Add(row);
                    foreach(bool after in new[]{false,true})
                    {
                        var side=new VisualElement();side.AddToClassList("inventory-compare-side");row.Add(side);
                        side.Add(new Label(after?"删除后":"删除前"));
                        side.Add(InstructionCardView.Create(after?impact.After:impact.Before,owner,false,after?impact.AfterSlots:impact.BeforeSlots));
                    }
                }
                var discard=new Button(()=>{
                    if(!confirming){confirming=true;Refresh();return;}
                    if(!profileManager.ExchangeInventory(owner,null,selected.ToArray(),locked)){status.text=profileManager.Error;return;}
                    selected.Clear();confirming=false;status.text="已永久抛弃";Refresh();
                }){text=confirming?"确认永久抛弃":"抛弃选中 MOD"};
                if(confirming){preview.Add(new Label("此操作不可恢复，将解除所有受影响构筑的搭载。"));Add(footer,"取消",()=>{confirming=false;Refresh();});}
                discard.SetEnabled(selected.Count>0 && !locked);footer.Add(discard);
                if(locked)preview.Add(new Label("当前深渊尚未结束，永久库存暂只读"));
            }
            foreach(var ai in profile.ais){var id=ai.id;Add(nav,ai.definitionId,()=>{owner=id;selected.Clear();confirming=false;Refresh();});}
            Refresh();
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
