using System;
using System.Collections.Generic;
using NOEMA.Combat;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    public sealed class BattleSandbox : EditorWindow
    {
        int seed=1, enemyHp=5000, enemyAttack=50;
        CardLibraryAsset library;
        FrameDeckAsset first, second;
        TriggerModAsset triggerMod;
        int modOwner;
        string definitionKey="", error="";
        Battle battle;
        Vector2 scroll;
        int nextId=10000;
        [MenuItem("Tools/NOEMA/Battle Sandbox")]
        static void Open()=>GetWindow<BattleSandbox>("Battle Sandbox");

        void OnGUI()
        {
            seed=EditorGUILayout.IntField("随机种子",seed);
            enemyHp=EditorGUILayout.IntField("敌方完整度",enemyHp);
            enemyAttack=EditorGUILayout.IntField("敌方攻击",enemyAttack);
            library=(CardLibraryAsset)EditorGUILayout.ObjectField("测试卡牌库",library,typeof(CardLibraryAsset),false);
            first=(FrameDeckAsset)EditorGUILayout.ObjectField("机体一牌组",first,typeof(FrameDeckAsset),false);
            second=(FrameDeckAsset)EditorGUILayout.ObjectField("机体二牌组",second,typeof(FrameDeckAsset),false);
            definitionKey=EditorGUILayout.TextField("测试卡牌定义键",definitionKey);
            if(GUILayout.Button("重置测试战斗"))
                Run(()=>{
                    Loadout[] builds=null;
                    if(first!=null || second!=null)
                    {
                        builds=new[]{first!=null?first.CreateLoadout(0):new Loadout(0,new List<Chip>()),
                            second!=null?second.CreateLoadout(1):new Loadout(1,new List<Chip>())};
                    }
                    battle=new Battle(unchecked((uint)seed),Math.Max(1,enemyHp),Math.Max(0,enemyAttack),0,1000,1000,new HashSet<Mod>(),builds:builds);
                    nextId=10000;
                });
            if(battle==null) { ShowError(); return; }
            EditorGUILayout.LabelField("回合 / 电量 / 敌方",battle.Turn+" / "+battle.Energy+" / "+battle.Enemy);
            for(int i=0;i<battle.Team.Length;i++)
            {
                var p=battle.Team[i];
                EditorGUILayout.LabelField("机体 "+i+(i==battle.Active?"（前排）":""),$"HP {p.Hp}  Heat {p.Heat}  Resource {p.Resource}  Shield {p.Shield}");
            }
            using(new EditorGUI.DisabledScope(battle.Over))
            {
                if(GUILayout.Button("切换")) Run(()=>Check(battle.Swap()));
                if(GUILayout.Button("结束回合")) Run(()=>Check(battle.End()));
                if(library!=null && GUILayout.Button("加入测试卡牌到前排手牌"))
                    Run(()=>battle.Front.Hand.Add(library.BuildCatalog().Create(definitionKey,nextId++)));
                foreach(var card in battle.Front.Hand.ToArray())
                {
                    using(new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField(card.Name+" / "+card.Cost+" Wh / "+card.Heat+"°C");
                        if(Battle.Support(card))
                        {
                            for(int i=0;i<battle.Team.Length;i++)
                            {
                                int target=i;
                                if(GUILayout.Button("目标 "+i)) Run(()=>Check(battle.Play(card.Id,target)));
                            }
                        }
                        else if(GUILayout.Button("出牌")) Run(()=>Check(battle.Play(card.Id)));
                    }
                }
            }
            triggerMod=(TriggerModAsset)EditorGUILayout.ObjectField("测试触发MOD",triggerMod,typeof(TriggerModAsset),false);
            modOwner=EditorGUILayout.IntPopup("搭载机体",modOwner,new[]{"机体一","机体二"},new[]{0,1});
            using(new EditorGUI.DisabledScope(triggerMod==null || battle.Over))
            {
                if(GUILayout.Button("注册测试MOD"))
                    Run(()=>Check(battle.RegisterReaction(triggerMod.Compile(modOwner,nextId++))));
                if(GUILayout.Button("注销测试MOD"))
                    Run(()=>Check(battle.RemoveReaction(modOwner,triggerMod.key)));
            }
            ShowError();
            EditorGUILayout.LabelField("事件追踪",EditorStyles.boldLabel);
            scroll=EditorGUILayout.BeginScrollView(scroll);
            foreach(var e in battle.Trace)
                EditorGUILayout.LabelField($"{e.Id} P:{e.Parent} C:{e.Cause} D:{e.Depth} {e.Kind} S:{e.Source} T:{e.Target} Wh:{e.Energy} HP:{e.EnemyHp}");
            EditorGUILayout.EndScrollView();
        }
        void ShowError(){if(error!="") EditorGUILayout.HelpBox(error,MessageType.Warning);}
        static void Check(bool ok){if(!ok)throw new InvalidOperationException("指令被战斗规则拒绝");}
        void Run(Action action){try{action();error="";}catch(Exception ex){error=ex.Message;}}
    }
}
