using NOEMA.Combat;
using UnityEngine.UIElements;

namespace NOEMA.Presentation
{
    internal sealed partial class PagePreviewPresenter
    {
        void BindBattle(VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","返回现有战斗",legacy);
            var active=session.ActiveExpedition;
            if(active?.Fight==null || session.GameplayPage!="Battle") return;
            var battle=active.Fight;
            var allies=root.Q<VisualElement>("allies");
            var enemies=root.Q<VisualElement>("enemies");
            var hand=root.Q<VisualElement>("hand");
            var end=root.Q<Button>("end-turn");
            if(allies==null || enemies==null || hand==null || end==null) return;
            Card selected=null;
            int selectedOwner=-1;
            void Execute(string command)
            {
                if(router.Busy || session.ActiveExpedition?.Fight!=battle) return;
                if(!session.ExecutePageCommand("Battle",command))
                { SetLabel(root,content,"combat-log","操作不可用"); return; }
                selected=null;
                if(session.GameplayPage!="Battle") OpenGameplayPreview();
                else Refresh();
            }
            void Target(int target)
            {
                if(selected!=null && battle.Accepts(selected,target,selectedOwner))
                    Execute("cast/"+selectedOwner+"/"+selected.Id+"/"+target);
            }
            void Refresh()
            {
                SetLabel(root,content,"turn","回合 "+battle.Turn);
                SetLabel(root,content,"energy","共享电量 "+battle.Energy+" Wh");
                SetLabel(root,content,"heat","各AI温度独立");
                SetLabel(root,content,"combat-log",battle.Log);
                SetLabel(root,content,"relay-status",string.IsNullOrEmpty(battle.RelaySummary)?"待触发接力：无":"待触发接力："+battle.RelaySummary);
                SetLabel(root,content,"selection-status",selected==null?"选择卡牌，再选择目标":InstructionCardView.DisplayName(selected)+" · 请选择目标");
                allies.Clear(); enemies.Clear(); hand.Clear();
                for(int i=0;i<battle.Team.Length;i++)
                {
                    int index=i; var p=battle.Team[i];
                    var button=new Button(()=>{if(selected!=null) Target(index); })
                    {text=p.Frame.Id+(index==battle.Active?" · 敌方攻击目标":"")+"\n完整度 "+p.Hp+"/"+p.MaxHp+"\n护盾 "+p.Shield+" · "+p.Heat+" °C\n"+(p.Rei?"飞剑 ":"冲击 ")+p.Resource+"/"+p.ResourceMax};
                    button.AddToClassList("combat-unit");
                    button.SetEnabled(selected!=null?battle.Accepts(selected,index,selectedOwner):p.Hp>0);
                    allies.Add(button);
                }
                var enemy=new Button(()=>Target(Battle.EnemyTarget)){text=active.EnemyName+"\n完整度 "+battle.Enemy+"/"+battle.MaxHp+"\n攻击意图 "+battle.Intent};
                enemy.AddToClassList("combat-unit");
                enemy.SetEnabled(selected!=null && battle.Accepts(selected,Battle.EnemyTarget,selectedOwner));
                enemies.Add(enemy);
                for(int owner=0;owner<battle.Team.Length;owner++)
                {
                    int cardOwner=owner;
                    var group=new VisualElement();group.AddToClassList("hand");group.style.flexDirection=FlexDirection.Column;group.style.flexShrink=0;
                    group.Add(new Label(battle.Team[owner].Frame.Id));
                    group.Add(new Label("常驻程序："+battle.Team[owner].Programs.Summary));
                    group.Add(new Label("持续程序："+battle.Team[owner].Timed.Summary));
                    group.Add(new Label("护盾响应："+battle.Team[owner].ShieldEvents.Kind));
                    if(battle.Team[owner].PermanentRecursion)group.Add(new Label("常驻递归 · 已安装"));
                    var cards=new VisualElement();cards.style.flexDirection=FlexDirection.Row;cards.style.flexWrap=Wrap.Wrap;group.Add(cards);
                    hand.Add(group);
                    foreach(var card in battle.Team[owner].Hand)
                    {
                    var item=card; var blocked=battle.Block(item,cardOwner);
                    var button=new Button(()=>{selected=selected==item?null:item;selectedOwner=cardOwner;Refresh();})
                    ;
                    button.Add(InstructionCardView.Create(item,battle.Team[cardOwner].Frame.Id,true));
                    if(blocked!="")button.Add(new Label(blocked){pickingMode=PickingMode.Ignore});
                    button.AddToClassList("hand-card");
                    button.EnableInClassList("selected",selected==item);
                    button.style.flexBasis=160;button.style.flexGrow=1;button.style.minWidth=140;button.style.maxWidth=260;
                    button.SetEnabled(blocked==""); cards.Add(button);
                    }
                }
                SetLabel(root,content,"pile-status","所有AI手牌同时可用 · 共享电量");
                end.SetEnabled(!battle.Over);
            }
            end.clicked+=()=>Execute("end");
            Wire(root,content,"cancel-card","取消选牌",()=>{selected=null;Refresh();});
            Refresh();
        }
        void BindReport(VisualElement root,VisualElement content)
        {
            Wire(root,content,"legacy-action","查看原版结算",legacy);
            var active=session.ActiveExpedition;
            if(active==null || session.GameplayPage!="Report") return;
            SetLabel(root,content,"report-summary","深潜结束 · "+(active.Returned?"已回归":active.Hp[0]+active.Hp[1]==0?"全队停机":"已结算"));
            var stats=root.Q<VisualElement>("statistics") ?? content;
            foreach(var value in new[]{"深度 "+active.Depth,"最深 "+active.BestDepth,"胜场 "+active.Wins,"战斗回合 "+active.Turns})
                stats.Add(new Label(value));
        }
    }
}
