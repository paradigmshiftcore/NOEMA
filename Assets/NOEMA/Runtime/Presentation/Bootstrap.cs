using UnityEngine;
using NOEMA.Core;

namespace NOEMA.Presentation
{
    /// <summary>深潜原型和随机验证入口。</summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        [Header("随机序列测试")]
        [SerializeField, Min(0), Tooltip("初始种子，无单位，默认 42，范围 0 至 2147483647")]
        int seed = 42;
        IRandomSource stream;
        int current, page;
        /// <summary>最近一次生成的八个数字。</summary>
        public string Sample { get; private set; }

        [SerializeField, Tooltip("勾选后仅运行 G0 随机测试，默认关闭")] bool diagnostics;
        [SerializeField, Tooltip("启用独立页面预览；尚未迁移正式游戏逻辑")] bool previewPageScenes;
        PageSceneRouter router;
        bool previewActive;
        DivePanel panel;
        void Awake()
        {
            ResetStream(seed);
            if (!diagnostics) panel = new DivePanel((uint)seed);
        }

        void Start()
        {
            if(diagnostics || !previewPageScenes) return;
            router=gameObject.AddComponent<PageSceneRouter>();
            var presenter=new PagePreviewPresenter(panel,router,()=>{ if(router.Close()) previewActive=false; });
            router.PageLoaded+=layout=>{ presenter.Bind(layout); previewActive=true; };
            router.Open("Home");
        }

        void ResetStream(int value)
        {
            current = value;
            page = 0;
            stream = new SeedStream((uint)value);
            DrawBatch();
        }

        void DrawBatch()
        {
            var values = new string[8];
            for (int i = 0; i < values.Length; i++) values[i] = stream.Next(100).ToString("D2");
            Sample = string.Join("   ", values);
            page++;
            Debug.Log($"[NOEMA/G0] seed={current} batch={page} {Sample}", this);
        }

        void OnDestroy()=>panel?.ReleaseStage();

        void OnGUI()
        {
            if(previewActive) return;
            if (panel != null) { panel.Draw(); return; }
            float scale = Mathf.Min(Screen.width / 800f, Screen.height / 420f);
            var old = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width/2f, Screen.height/2f, 0), Quaternion.identity, Vector3.one * scale);
            var label = new GUIStyle(GUI.skin.label) {fontSize = 18};
            label.normal.textColor = new Color(.34f,.88f,.83f);
            GUI.Label(new Rect(-320,-142,640,36), "NOEMA     /     G0      •      SYSTEM ONLINE", label);
            GUI.Label(new Rect(-320,-88,640,36), $"SEED   {current}                       BATCH   {page:D3}", label);
            label.fontSize = 38;
            label.normal.textColor = Color.white;
            GUI.Label(new Rect(-320,-40,680,70), Sample, label);
            var button = new GUIStyle(GUI.skin.button) {fontSize = 18};
            if (GUI.Button(new Rect(-320,70,200,52),"Replay seed",button)) ResetStream(current);
            if (GUI.Button(new Rect(-100,70,200,52),"Next batch",button)) DrawBatch();
            if (GUI.Button(new Rect(120,70,200,52),"Next seed",button)) ResetStream(current == int.MaxValue ? 0 : current+1);
            GUI.matrix = old;
        }
    }
}
