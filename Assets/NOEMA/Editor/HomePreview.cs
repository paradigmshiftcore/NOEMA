using System;
using NOEMA.Dive;
using NOEMA.Combat;
using UnityEditor;
using UnityEngine;

namespace NOEMA.Editor
{
    /// <summary>局外管理界面预览，不读取或覆盖正式存档。</summary>
    public sealed class HomePreview : EditorWindow
    {
        Expedition session;
        int tab, selected, selectedFrame;
        Vector2 scroll;
        readonly string[] tabs={"HOME","AI 档案","Frame","研究"};
        [MenuItem("Tools/NOEMA/Home Preview")]
        static void Open()=>GetWindow<HomePreview>("NOEMA HOME");

        void OnGUI()
        {
            if(session==null) session=Expedition.Begin(42,false,0,null);
            EditorGUILayout.Space(12);
            using(new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(16);
                using(new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField("NOEMA / HOME",EditorStyles.largeLabel);
                    EditorGUILayout.HelpBox("独立界面预览：固定双机体测试配置，不修改正式存档。",MessageType.Info);
                    tab=GUILayout.Toolbar(tab,tabs);
                    scroll=EditorGUILayout.BeginScrollView(scroll);
                    var rows=HomeRoster.Read(session);
                    if(tab==0)
                    {
                        EditorGUILayout.LabelField("中枢概览",EditorStyles.boldLabel);
                        EditorGUILayout.LabelField("AI 数量",rows.Length.ToString());
                        EditorGUILayout.LabelField("最高深度",session.BestDepth.ToString());
                        if(GUILayout.Button("管理 AI")) tab=1;
                        if(GUILayout.Button("管理 Frame")) tab=2;
                    }
                    else if(tab==2)
                    {
                        var frames=FrameCatalog.All();
                        foreach(var frame in frames)
                            if(GUILayout.Button(frame.Id+" / "+frame.Name)) selectedFrame=Array.IndexOf(frames,frame);
                        var chosen=frames[selectedFrame];
                        EditorGUILayout.LabelField(chosen.Name,EditorStyles.boldLabel);
                        EditorGUILayout.LabelField("专属机制",chosen.Mechanism.ToString());
                        EditorGUILayout.LabelField("状态",chosen.DemoPlayable?"已有战斗原型":"尚未开放出战");
                        var bound=Array.FindIndex(rows,row=>row.FrameId==chosen.Id);
                        if(bound>=0)
                        {
                            var b=session.Builds[bound];
                            EditorGUILayout.LabelField("绑定 AI",rows[bound].AiId);
                            EditorGUILayout.LabelField("供电",b.Power+" / "+b.Supply+" W");
                            EditorGUILayout.LabelField("最大完整度",b.MaxHp+" INT");
                            EditorGUILayout.LabelField("耐热",b.Limit+" °C");
                            EditorGUILayout.LabelField("散热",b.Cooling+" °C/回合");
                        }
                    }
                    else if(tab==1)
                    {
                        foreach(var row in rows)
                        {
                            int index=Array.IndexOf(rows,row);
                            if(GUILayout.Button(tab==1?row.AiId:row.FrameId)) selected=index;
                        }
                        if(rows.Length>0)
                        {
                            selected=Mathf.Clamp(selected,0,rows.Length-1);
                            var row=rows[selected];
                            EditorGUILayout.Space(12);
                            EditorGUILayout.LabelField(tab==1?row.AiId:row.FrameId,EditorStyles.boldLabel);
                            EditorGUILayout.LabelField("绑定 AI",row.AiId);
                            EditorGUILayout.LabelField("绑定 Frame",row.FrameId);
                            if(tab==1)
                            {
                                EditorGUILayout.LabelField("存储",row.Storage+" / "+row.Capacity+" GB");
                                EditorGUILayout.LabelField("永久 MOD",row.ArchivedCount.ToString());
                                EditorGUILayout.LabelField("攻击加成",row.AttackBonus.ToString());
                            }
                            else
                            {
                                var b=session.Builds[selected];
                                EditorGUILayout.LabelField("供电",b.Power+" / "+b.Supply+" W");
                                EditorGUILayout.LabelField("最大完整度",b.MaxHp+" INT");
                                EditorGUILayout.LabelField("耐热",b.Limit+" °C");
                                EditorGUILayout.LabelField("散热",b.Cooling+" °C/回合");
                            }
                            EditorGUILayout.HelpBox("自由换绑尚未开放。",MessageType.None);
                        }
                    }
                    else EditorGUILayout.HelpBox("研究入口预留：正式配方及解锁规则尚未确定。",MessageType.Info);
                    EditorGUILayout.EndScrollView();
                }
                GUILayout.Space(16);
            }
        }
    }
}
