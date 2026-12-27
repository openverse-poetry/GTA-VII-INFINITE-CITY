#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace InfiniteCity.EditorTools
{
    /// <summary>Reproducible Windows x64 player build entry point for Unity batch mode.</summary>
    public static class WindowsBuild
    {
        private const string OutputPath="Build/Windows/GTA_VII.exe";
        private const string PrototypeScene="Assets/Scenes/InfiniteCityPrototype.unity";

        public static void Build()
        {
            if(!System.IO.File.Exists(PrototypeScene))
                throw new System.IO.FileNotFoundException("Generate the prototype scene from GTA VII > Build Playable City Prototype first.",PrototypeScene);
            var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToList();
            if(!scenes.Contains(PrototypeScene)) scenes.Insert(0,PrototypeScene);
            var options=new BuildPlayerOptions {
                scenes=scenes.ToArray(),
                locationPathName=OutputPath,
                target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.None
            };
            BuildReport report=BuildPipeline.BuildPlayer(options);
            if(report.summary.result!=BuildResult.Succeeded)
                throw new System.Exception("Windows player build failed: "+report.summary.result+" ("+report.summary.totalErrors+" errors).");
            Debug.Log("GTA VII Windows player built: "+OutputPath+" | "+report.summary.totalSize+" bytes");
        }
    }
}
#endif
