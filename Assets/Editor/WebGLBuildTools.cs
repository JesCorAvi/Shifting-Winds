using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Exportación WebGL de release. Usa el perfil de build activo (Shifting Winds - WebGL - Release)
    /// para respetar su configuración de memoria, excepciones y compresión de texturas.
    /// </summary>
    public static class WebGLBuildTools
    {
        public const string OutputFolder = "Builds/WebGL";
        private const string StatusFile = "Logs/WebGLBuildStatus.txt";

        [MenuItem("Shifting Winds/Build WebGL (Release)")]
        public static void ScheduleBuild()
        {
            Directory.CreateDirectory("Logs");
            WriteStatus("SCHEDULED " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            EditorApplication.delayCall += RunBuild;
        }

        [MenuItem("Shifting Winds/Build WebGL (Release)", true)]
        private static bool ValidateScheduleBuild()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        /// <summary>
        /// Punto de entrada programático para lanzar la compilación sin bloquear la llamada
        /// (el build se ejecuta en el siguiente ciclo del editor).
        /// </summary>
        public static void ScheduleBuildProgrammatic()
        {
            ScheduleBuild();
        }

        /// <summary>
        /// Compilación síncrona, útil para automatización.
        /// </summary>
        public static void BuildNow()
        {
            RunBuild();
        }

        private static void RunBuild()
        {
            try
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    WriteStatus("SKIPPED_PLAY_MODE");
                    return;
                }

                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                    EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

                string[] scenes = EditorBuildSettings.scenes
                    .Where(scene => scene.enabled)
                    .Select(scene => scene.path)
                    .ToArray();

                if (scenes.Length == 0)
                {
                    WriteStatus("FAILED_NO_SCENES");
                    return;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(OutputFolder) ?? "Builds");

                WriteStatus("BUILDING scenes=" + string.Join(",", scenes));

                BuildProfile profile = BuildProfile.GetActiveBuildProfile();
                BuildReport report;
                if (profile != null)
                {
                    var options = new BuildPlayerWithProfileOptions
                    {
                        buildProfile = profile,
                        locationPathName = OutputFolder,
                        options = BuildOptions.None
                    };
                    report = BuildPipeline.BuildPlayer(options);
                }
                else
                {
                    var options = new BuildPlayerOptions
                    {
                        scenes = scenes,
                        locationPathName = OutputFolder,
                        target = BuildTarget.WebGL,
                        options = BuildOptions.None,
                        subtarget = (int)WebGLTextureSubtarget.DXT
                    };
                    report = BuildPipeline.BuildPlayer(options);
                }

                BuildSummary summary = report.summary;
                WriteStatus(
                    "RESULT=" + summary.result +
                    " size=" + summary.totalSize +
                    " errors=" + summary.totalErrors +
                    " warnings=" + summary.totalWarnings +
                    " time=" + summary.totalTime);

                Debug.Log("[WebGLBuildTools] Exportación WebGL: " + summary.result +
                          " | " + (summary.totalSize / (1024f * 1024f)).ToString("F1") + " MB" +
                          " | " + summary.totalErrors + " errores");
            }
            catch (Exception ex)
            {
                WriteStatus("EXCEPTION " + ex);
                Debug.LogError("[WebGLBuildTools] Falló la exportación WebGL: " + ex);
            }
        }

        private static void WriteStatus(string text)
        {
            try
            {
                Directory.CreateDirectory("Logs");
                File.WriteAllText(StatusFile, text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[WebGLBuildTools] No se pudo escribir el estado del build: " + ex.Message);
            }
        }
    }
}
