using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Compilaciones de release usando los perfiles de build del proyecto.
    /// Las compilaciones se lanzan manualmente desde el menú.
    /// </summary>
    public static class BuildProfileBuildTools
    {
        private const string WebGLProfilePath = "Assets/Settings/Build Profiles/Shifting Winds - WebGL - Release.asset";
        private const string WindowsProfilePath = "Assets/Settings/Build Profiles/Shifting Winds - Windows.asset";
        private const string LinuxProfilePath = "Assets/Settings/Build Profiles/Shifting Winds - Linux - Release.asset";

        [MenuItem("Shifting Winds/Build Profiles/Build WebGL (Release)")]
        public static void ScheduleWebGL()
        {
            Schedule("webgl");
        }

        [MenuItem("Shifting Winds/Build Profiles/Build Windows (Release)")]
        public static void ScheduleWindows()
        {
            Schedule("windows");
        }

        [MenuItem("Shifting Winds/Build Profiles/Build Linux (Release)")]
        public static void ScheduleLinux()
        {
            Schedule("linux");
        }

        [MenuItem("Shifting Winds/Build Profiles/Build WebGL (Release)", true)]
        [MenuItem("Shifting Winds/Build Profiles/Build Windows (Release)", true)]
        [MenuItem("Shifting Winds/Build Profiles/Build Linux (Release)", true)]
        private static bool ValidateBuild()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        public static void BuildWebGLNow()
        {
            Run("webgl");
        }

        public static void BuildWindowsNow()
        {
            Run("windows");
        }

        public static void BuildLinuxNow()
        {
            Run("linux");
        }

        private static void Schedule(string platform)
        {
            Directory.CreateDirectory("Logs");
            WriteStatus(platform, "SCHEDULED " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            EditorApplication.delayCall += () => Run(platform);
        }

        private static void Run(string platform)
        {
            try
            {
                GetConfig(platform, out string profilePath, out string outputDirectory, out string outputPath);
                Directory.CreateDirectory("Logs");

                if (Directory.Exists(outputDirectory))
                    Directory.Delete(outputDirectory, true);
                Directory.CreateDirectory(outputDirectory);

                BuildProfile profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(profilePath);
                if (profile == null)
                {
                    WriteStatus(platform, "FAILED_PROFILE_NOT_FOUND " + profilePath);
                    return;
                }

                WriteStatus(platform, "BUILDING profile=" + profile.name +
                                       " activeTarget=" + EditorUserBuildSettings.activeBuildTarget +
                                       " output=" + outputPath);

                var options = new BuildPlayerWithProfileOptions
                {
                    buildProfile = profile,
                    locationPathName = outputPath,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;

                WriteStatus(platform,
                    "RESULT=" + summary.result +
                    " platform=" + summary.platform +
                    " size=" + summary.totalSize +
                    " errors=" + summary.totalErrors +
                    " warnings=" + summary.totalWarnings +
                    " time=" + summary.totalTime +
                    " output=" + outputPath);

                Debug.Log("[BuildProfileBuildTools] " + platform + ": " + summary.result +
                          " platform=" + summary.platform +
                          " | " + (summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB" +
                          " | " + summary.totalErrors + " errores");
            }
            catch (Exception ex)
            {
                WriteStatus(platform, "EXCEPTION " + ex);
                Debug.LogError("[BuildProfileBuildTools] Falló " + platform + ": " + ex);
            }
        }

        private static void GetConfig(string platform, out string profilePath, out string outputDirectory, out string outputPath)
        {
            switch (platform)
            {
                case "webgl":
                    profilePath = WebGLProfilePath;
                    outputDirectory = "Builds/WebGL";
                    outputPath = outputDirectory;
                    break;
                case "windows":
                    profilePath = WindowsProfilePath;
                    outputDirectory = "Builds/Windows";
                    outputPath = outputDirectory + "/Shifting Winds.exe";
                    break;
                case "linux":
                    profilePath = LinuxProfilePath;
                    outputDirectory = "Builds/Linux";
                    outputPath = outputDirectory + "/Shifting Winds.x86_64";
                    break;
                default:
                    throw new ArgumentException("Plataforma desconocida: " + platform);
            }
        }

        private static void WriteStatus(string platform, string text)
        {
            try
            {
                Directory.CreateDirectory("Logs");
                File.WriteAllText("Logs/Build-" + platform + ".txt", text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BuildProfileBuildTools] No se pudo escribir el estado: " + ex.Message);
            }
        }
    }
}
