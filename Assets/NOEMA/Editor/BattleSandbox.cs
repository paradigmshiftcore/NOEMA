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
            definitionKey=EditorGUILayout.TextField("测试卡牌定义键",definitionKey);
            if(GUILayout.Button("重置测试战斗"))
                Run(()=>{battle=new Battle(unchecked((uint)seed),Math.Max(1,enemyHp),Math.Max(0,enemyAttack),0,1000,1000,new HashSet<Mod>());nextId=10000;});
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
