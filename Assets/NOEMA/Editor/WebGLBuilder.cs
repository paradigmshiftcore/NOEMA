using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NOEMA.Editor
{
    public static class WebGLBuilder
    {
        /// <summary>从现有 Bootstrap 场景导出网页测试版，不修改正式平台设置。</summary>
        [MenuItem("Tools/NOEMA/Export WebGL Test")]
        public static void Build()
        {
            const string scene="Assets/NOEMA/Scenes/Bootstrap.unity";
            if(!File.Exists(scene)) throw new FileNotFoundException(scene);
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))
                throw new InvalidOperationException("Install Unity WebGL Build Support.");
            var compression=PlayerSettings.WebGL.compressionFormat;
            try
            {
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes=new[]{scene}, locationPathName="Builds/WebGL",
                    target=BuildTarget.WebGL, options=BuildOptions.None
                });
                if(report.summary.result!=BuildResult.Succeeded)
                    throw new InvalidOperationException("WebGL build: "+report.summary.result);
                Debug.Log("[NOEMA] WebGL export succeeded: Builds/WebGL/index.html");
            }
            finally { PlayerSettings.WebGL.compressionFormat=compression; }
        }
    }
}
