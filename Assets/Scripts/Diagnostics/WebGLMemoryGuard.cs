#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Profiling;

namespace ShiftingWinds
{
    /// <summary>
    /// Red de seguridad para WebGL: si el heap reservado se acerca al límite del
    /// navegador, guarda la partida y recarga la página antes de que Emscripten
    /// termine en un abort("OOM").
    /// </summary>
    public class WebGLMemoryGuard : MonoBehaviour
    {
        private const long ThresholdBytes = 3500L * 1024L * 1024L;
        private const float CheckIntervalSeconds = 1f;

        private float timer;
        private bool reloadTriggered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Application.platform != RuntimePlatform.WebGLPlayer)
                return;

            GameObject go = new GameObject("WebGLMemoryGuard");
            DontDestroyOnLoad(go);
            go.AddComponent<WebGLMemoryGuard>();
        }

        private void Update()
        {
            if (reloadTriggered)
                return;

            timer += Time.unscaledDeltaTime;
            if (timer < CheckIntervalSeconds)
                return;

            timer = 0f;
            long reserved = Profiler.GetTotalReservedMemoryLong();
            if (reserved < ThresholdBytes)
                return;

            TriggerMemoryReload(reserved);
        }

        private void TriggerMemoryReload(long reservedBytes)
        {
            reloadTriggered = true;
            enabled = false;

            Debug.LogWarning("[WebGLMemoryGuard] Memoria alta (" +
                             (reservedBytes / 1048576) + " MB). Guardando y recargando.");

            GameController controller = GameController.Instance;
            if (controller != null && controller.State != null)
                SaveSystem.Save(controller.State, SaveSystem.ActiveSlotIndex);

            PlayerPrefs.SetInt("ShiftingWinds.MemoryReloaded", 1);
            PlayerPrefs.Save();

#if UNITY_WEBGL && !UNITY_EDITOR
            ShiftingWinds_ShowMemoryReload();
#endif
        }

        [DllImport("__Internal")]
        private static extern void ShiftingWinds_ShowMemoryReload();
    }
}
#endif
