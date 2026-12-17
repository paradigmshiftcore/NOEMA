using System.Linq;
using NOEMA.Combat;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        int instructionOwner, instructionCard;
        void BindInstructions(VisualElement root,VisualElement content)
        {
            var active=session.ActiveExpedition;
            var expedition=active??session.SavedExpedition;
            var pilots=root.Q<VisualElement>("pilots");
            var cards=root.Q<VisualElement>("cards");
            var preview=root.Q<VisualElement>("card-preview");
            var mods=root.Q<VisualElement>("compatible-mods");
            if(expedition==null || !expedition.Modern || pilots==null || cards==null || preview==null || mods==null)
            { SetLabel(root,content,"command-status","暂无配置，请先进入出战整备"); return; }
            if(active!=null && active.Record.version==3)
            {
                BindPermanentDiveDeck(root,content,cards,pilots,preview,mods);
                return;
            }
            bool edit=active!=null && (session.GameplayPage=="Workshop" || session.GameplayPage=="Reconstruction");
            Chip selected=null;
            void Execute(string action,int value)
            {
                if(!edit || router.Busy || session.ActiveExpedition!=active)return;
                var phase=session.GameplayPage;
                if(phase!="Workshop" && phase!="Reconstruction")return;
                bool ok=session.ExecutePageCommand(phase,"build/"+instructionOwner+"/"+action+"/"+value);
                SetLabel(root,content,"command-status",ok?active.Message:active.Message==""?"操作不可用":active.Message);
                selected=null;Refresh();
            }
            void Refresh()
            {
                pilots.Clear();cards.Clear();preview.Clear();mods.Clear();
                for(int i=0;i<expedition.Builds.Length;i++)
                {
                    int index=i;
                    var b=new Button(()=>{instructionOwner=index;instructionCard=0;selected=null;Refresh();}){text=expedition.Builds[i].AiId};
                    b.EnableInClassList("selected",i==instructionOwner);pilots.Add(b);
                }
                var build=expedition.Builds[instructionOwner];
                var state=expedition.ProceduralInventory(instructionOwner);
                var deck=ProceduralLoadout.CompileDeck(build,state,out string reason);
                SetLabel(root,content,"budget",$"{build.Storage+state.inventory.Sum(m=>m.gb)}/{build.Capacity} GB · {build.Power+state.inventory.Where(m=>state.mounts.Any(x=>x.instanceId==m.id)).Sum(m=>m.watts)}/{build.Supply} W"+(edit?"":" · 只读档案"));
                for(int i=0;i<build.Native.Length;i++)
                {
                    int id=i;var card=deck?.Find(c=>c.Id==id)??build.Compile(id);
                    var b=new Button(()=>{instructionCard=id;selected=null;Refresh();}){text=InstructionCardView.DisplayName(card)+" · "+card.Cost+" Wh"+(build.Removed(id)?" · 已剔除":"")};
                    b.EnableInClassList("selected",id==instructionCard);cards.Add(b);
                }
                var current=deck?.Find(c=>c.Id==instructionCard)??build.Compile(instructionCard);
                preview.Add(InstructionCardView.Create(current,build.AiId,false,state.mounts.Count(x=>x.cardId==instructionCard)));
                if(edit)Add(preview,"设为起手优先",()=>Execute("first",instructionCard));
                foreach(var item in build.Owned.Where(c=>c.Type!=Mod.Regen && (c.Equipped?c.Target==instructionCard:build.Check(c,instructionCard)=="")))
                {
                    var chip=item;
                    var b=new Button(()=>{selected=chip;Refresh();}){text=ProtocolFamilies.Name(chip.Type)+" / "+chip.Name+" · "+chip.Watts+" W"+(chip.Equipped?" · 已搭载":"")};
                    b.AddToClassList("family-"+ProtocolFamilies.Index(chip.Type));b.EnableInClassList("selected",selected==chip);mods.Add(b);
                }
                if(selected!=null)
                {
                    var chip=selected;
                    preview.Add(new Label(Loadout.Effect(chip,instructionOwner)));
                    preview.Add(new Label("供电 "+build.Power+" → "+(build.Power+(chip.Equipped?-chip.Watts:chip.Watts))+" / "+build.Supply+" W"));
                    if(edit)Add(preview,chip.Equipped?"确认卸载":"确认搭载",()=>Execute(chip.Equipped?"off":instructionCard.ToString(),chip.Serial));
                    if(edit && session.GameplayPage=="Reconstruction")
                    {
                        if(!chip.Structural && chip.Level<10)Add(preview,"强化 · "+chip.Cost+" 数据 / "+chip.Rate+"%",()=>Execute("up",chip.Serial));
                        if(chip.GB>1 && !(chip.Serial<8 && build.TrialExempt))Add(preview,"压缩 · 40 数据",()=>Execute("zip",chip.Serial));
                        if(chip.Watts>1)Add(preview,"优化 · 50 数据",()=>Execute("opt",chip.Serial));
                    }
                }
                Add(preview,"打开单卡改造 / MOD 插槽",()=>{if(!router.Busy)router.Open("InstructionDetail");});
                mods.Add(new Label("随机 MOD 搭载请进入单卡改造页面"));
                if(!edit)preview.Add(new Label("出战整备或重构时可编辑"));
            }
            Refresh();
        }
        void BindPermanentDiveDeck(VisualElement root,VisualElement content,VisualElement cards,VisualElement pilots,VisualElement preview,VisualElement mods)
        {
            var active=session.ActiveExpedition;
            void Refresh()
            {
                cards.Clear();pilots.Clear();preview.Clear();mods.Clear();
                cards.AddToClassList("preset-card-grid");
                foreach(var slot in active.Record.deployment.slots)
                {
                    int target=slot.legacySlot;
                    Add(pilots,slot.aiId,()=>{instructionOwner=target;Refresh();});
                }
                var binding=active.Record.deployment.slots.First(s=>s.legacySlot==instructionOwner);
                var profile=profileManager.Snapshot();
                var preset=profile?.presets.Find(p=>p.id==binding.presetId);
                if(preset==null)return;
                var baseline=NOEMA.Dive.PresetCompiler.Baseline(profile,preset);
                var state=NOEMA.Dive.PresetCompiler.State(profile,preset,baseline);
                var deck=ProceduralLoadout.CompileDeck(baseline,state,out var reason,true);
                SetLabel(root,content,"budget",preset.name+" · 永久构筑");
                if(deck==null){preview.Add(new Label(reason));return;}
                foreach(var card in deck)
                {
                    int id=card.Id;
                    var b=new Button(()=>{instructionCard=id;router.Open("InstructionDetail");});
                    b.AddToClassList("deployment-deck-card");
                    b.Add(InstructionCardView.Create(card,binding.aiId,false,state.mounts.Count(m=>m.cardId==id)));cards.Add(b);
                }
                preview.Add(new Label("选择卡牌修改永久构筑"));
            }
            Refresh();
        }
        void BindProtocols(VisualElement rows)
        {
            for(int i=0;i<ProtocolFamilies.Ids.Length;i++)
            {
                var label=new Label(ProtocolFamilies.Names[i]+" / "+ProtocolFamilies.Ids[i]+"\n"+ProtocolFamilies.Descriptions[i]);
                label.AddToClassList("panel");label.AddToClassList("family-"+i);rows.Add(label);
            }
        }
    }
}
