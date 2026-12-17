using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

namespace NOEMA.Editor
{
    /// <summary>生成 Windows 演示版本。</summary>
    public static class DemoBuilder
    {
        /// <summary>从启动场景打包，保留编辑器中的显示设置。</summary>
        [MenuItem("Tools/NOEMA/构建 Windows Demo")]
        public static void Build()=>BuildTo("Builds/Windows");

        [MenuItem("Tools/NOEMA/构建 Windows UI 预览")]
        public static void BuildUI()=>BuildTo("Builds/StageQA");

        static void BuildTo(string directory)
        {
            Foundation.Validate();
            var mode=PlayerSettings.fullScreenMode;
            var w=PlayerSettings.defaultScreenWidth;
            var h=PlayerSettings.defaultScreenHeight;
            bool resize=PlayerSettings.resizableWindow;
            try
            {
                PlayerSettings.fullScreenMode=UnityEngine.FullScreenMode.Windowed;
                PlayerSettings.defaultScreenWidth=1280;
                PlayerSettings.defaultScreenHeight=720;
                PlayerSettings.resizableWindow=true;
                Directory.CreateDirectory(directory);
                var report=BuildPipeline.BuildPlayer(new[]{"Assets/NOEMA/Scenes/Bootstrap.unity"},
                    Path.Combine(directory,"NOEMA.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
                if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Windows build failed");
            }
            finally
            {
                PlayerSettings.fullScreenMode=mode;
                PlayerSettings.defaultScreenWidth=w;
                PlayerSettings.defaultScreenHeight=h;
                PlayerSettings.resizableWindow=resize;
            }
        }
    }
}
