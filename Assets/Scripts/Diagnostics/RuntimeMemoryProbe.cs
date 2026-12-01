using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Profiling;
using System.Runtime.InteropServices;
using System.Text;

namespace ShiftingWinds
{
    /// <summary>
    /// Sonda de diagnóstico para WebGL. Solo se activa si la URL contiene "memlog=1".
    /// Registra periódicamente el estado del heap, la cantidad de elementos de UI,
    /// texturas y clips de audio cargados, para localizar fugas de memoria durante
    /// una partida larga. En un build normal (sin el parámetro) no hace nada.
    /// </summary>
    public class RuntimeMemoryProbe : MonoBehaviour
    {
        private const float IntervalSeconds = 10f;
        private const string ActivationToken = "memlog=1";

        private float timer;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern int ShiftingWinds_GetWasmHeapMB();
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            string url = Application.absoluteURL ?? string.Empty;
            if (!url.Contains(ActivationToken))
                return;

            GameObject go = new GameObject("RuntimeMemoryProbe");
            DontDestroyOnLoad(go);
            go.AddComponent<RuntimeMemoryProbe>();
            Debug.Log("[MEM] build=" + Application.buildGUID +
                      " version=" + Application.version +
                      " screen=" + Screen.width + "x" + Screen.height +
                      " interval=" + IntervalSeconds + "s");
        }

        private void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer < IntervalSeconds)
                return;

            timer = 0f;
            LogSnapshot();
        }

        private void LogSnapshot()
        {
            long allocMb = Profiler.GetTotalAllocatedMemoryLong() / 1048576;
            long reservedMb = Profiler.GetTotalReservedMemoryLong() / 1048576;
            long monoMb = Profiler.GetMonoUsedSizeLong() / 1048576;
            long monoHeapMb = Profiler.GetMonoHeapSizeLong() / 1048576;
            long gcMb = System.GC.GetTotalMemory(false) / 1048576;
            int wasmHeapMb = -1;
#if UNITY_WEBGL && !UNITY_EDITOR
            wasmHeapMb = ShiftingWinds_GetWasmHeapMB();
#endif

            int uiCount = 0;
            GameUIController ui = Object.FindFirstObjectByType<GameUIController>();
            if (ui != null)
            {
                UIDocument doc = ui.document;
                if (doc != null)
                {
                    VisualElement root = doc.rootVisualElement;
                    if (root != null)
                        uiCount = CountElements(root);
                }
            }

            int texCount = 0;
            long texBytes = 0;
            foreach (Texture2D tex in Resources.FindObjectsOfTypeAll<Texture2D>())
            {
                if (tex == null)
                    continue;
                texCount++;
                texBytes += Profiler.GetRuntimeMemorySizeLong(tex);
            }

            int clipCount = 0;
            int clipTotal = 0;
            long clipBytes = 0;
            long clipPcmBytes = 0;
            string topClip = "none";
            long topClipPcmBytes = 0;
            foreach (AudioClip clip in Resources.FindObjectsOfTypeAll<AudioClip>())
            {
                if (clip == null)
                    continue;

                clipTotal++;
                if (clip.loadState != AudioDataLoadState.Loaded)
                    continue;

                clipCount++;
                clipBytes += Profiler.GetRuntimeMemorySizeLong(clip);

                // WebGL ignora sample rate/forceToMono del importer y decodifica el OGG
                // nativo a float32. Esta estimación (muestras * canales * 4) refleja el
                // coste real aunque GetRuntimeMemorySizeLong devuelva 0 en WebGL.
                long pcmBytes = 0;
                try
                {
                    pcmBytes = (long)clip.samples * Mathf.Max(1, clip.channels) * 4L;
                }
                catch (System.Exception)
                {
                    pcmBytes = 0;
                }
                clipPcmBytes += pcmBytes;
                if (pcmBytes > topClipPcmBytes)
                {
                    topClipPcmBytes = pcmBytes;
                    topClip = clip.name;
                }
            }

            int rtCount = 0;
            long rtBytes = 0;
            foreach (RenderTexture rt in Resources.FindObjectsOfTypeAll<RenderTexture>())
            {
                if (rt == null)
                    continue;
                rtCount++;
                rtBytes += (long)rt.width * rt.height * 4;
            }

            StringBuilder sb = new StringBuilder(256);
            sb.Append("[MEM] alloc=").Append(allocMb).Append("MB")
              .Append(" reserved=").Append(reservedMb).Append("MB")
              .Append(" mono=").Append(monoMb).Append("MB")
              .Append(" monoHeap=").Append(monoHeapMb).Append("MB")
              .Append(" wasm=").Append(wasmHeapMb).Append("MB")
              .Append(" gc=").Append(gcMb).Append("MB")
              .Append(" screen=").Append(Screen.width).Append('x').Append(Screen.height)
              .Append(" ui=").Append(uiCount)
              .Append(" tex=").Append(texCount).Append('/').Append(texBytes / 1048576).Append("MB")
              .Append(" clips=").Append(clipCount).Append('/').Append(clipTotal)
              .Append(" clipMem=").Append(clipBytes / 1048576).Append("MB")
              .Append(" pcm=").Append(clipPcmBytes / 1048576).Append("MB")
              .Append(" topAudio=").Append(topClip).Append('/').Append(topClipPcmBytes / 1048576).Append("MB")
              .Append(" rts=").Append(rtCount).Append('/').Append(rtBytes / 1048576).Append("MB")
              .Append(" music=").Append(AudioManager.Instance != null ? AudioManager.Instance.DebugMusicInfo : "none");

            GameController controller = GameController.Instance;
            GameState state = controller != null ? controller.State : null;
            if (state != null)
            {
                sb.Append(" turn=").Append(state.Turn)
                  .Append(" time=").Append(state.FormattedTime)
                  .Append(" crew=").Append(state.Crew != null ? state.Crew.Count : 0)
                  .Append(" food=").Append(state.Food)
                  .Append(" mat=").Append(state.Materials)
                  .Append(" hull=").Append(Mathf.RoundToInt(state.Integrity))
                  .Append(" travel=").Append(state.Map != null && state.Map.Travel != null)
                  .Append(" exp=").Append(state.Map != null && state.Map.IsExpeditionActive)
                  .Append(" fights=").Append(state.ActiveFights != null ? state.ActiveFights.Count : 0)
                  .Append(" logs=").Append(controller.LogLines != null ? controller.LogLines.Count : 0);
            }

            Debug.Log(sb.ToString());
        }

        private static int CountElements(VisualElement element)
        {
            int count = 1;
            foreach (VisualElement child in element.Children())
                count += CountElements(child);
            return count;
        }
    }
}
