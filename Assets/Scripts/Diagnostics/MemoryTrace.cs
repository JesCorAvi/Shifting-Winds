using UnityEngine;
using UnityEngine.Profiling;

namespace ShiftingWinds
{
    /// <summary>
    /// Trazas puntuales de memoria para el diagnóstico WebGL. Solo emiten cuando la URL
    /// contiene "memlog=1", así que no afectan a una partida normal.
    /// </summary>
    public static class MemoryTrace
    {
        private static bool? enabled;

        public static bool Enabled
        {
            get
            {
                if (!enabled.HasValue)
                    enabled = (Application.absoluteURL ?? string.Empty).Contains("memlog=1");
                return enabled.Value;
            }
        }

        public static void Mark(string label)
        {
            if (!Enabled)
                return;

            long allocMb = Profiler.GetTotalAllocatedMemoryLong() / 1048576;
            long reservedMb = Profiler.GetTotalReservedMemoryLong() / 1048576;
            long monoMb = Profiler.GetMonoUsedSizeLong() / 1048576;
            Debug.Log($"[TRACE] {label} alloc={allocMb}MB reserved={reservedMb}MB mono={monoMb}MB");
        }
    }
}
