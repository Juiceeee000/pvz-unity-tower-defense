using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

/// <summary>
/// 命令行打包入口：
/// Unity.exe -batchmode -quit -projectPath "D:\Unityy\pvz" \
///   -executeMethod BuildScript.Build -logFile "D:\PVZ_Build\build.log"
/// 输出目录：D:\PVZ_Build\PVZ.exe
/// </summary>
public static class BuildScript
{
    public static void Build()
    {
        string outputDir = @"D:\PVZ_Build";
        string exePath = Path.Combine(outputDir, "PVZ.exe");

        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        string[] scenes = { "Assets/Scenes/SampleScene.unity" };

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
            Debug.Log("[BuildScript] 打包成功：" + exePath + " 大小：" + summary.totalSize + " 字节");
        else
            Debug.LogError("[BuildScript] 打包失败：" + summary.result + "，错误数：" + summary.totalErrors);
    }
}
