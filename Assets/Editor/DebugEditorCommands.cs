using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Comandos exclusivos del Editor de Unity para depuración rápida en Play Mode.
    /// No se incluyen en las builds finales del juego.
    /// </summary>
    public static class DebugEditorCommands
    {
        [MenuItem("Shifting Winds/Debug/Forzar Derrota (Play Mode)", false, 200)]
        public static void ForceDefeatInPlayMode()
        {
            if (!Application.isPlaying)
                return;

            GameController controller = Object.FindFirstObjectByType<GameController>();
            if (controller == null)
            {
                Debug.LogWarning("[DebugEditorCommands] No se encontró GameController en la escena activa.");
                return;
            }

            controller.ForceDefeatDebug();
        }

        [MenuItem("Shifting Winds/Debug/Forzar Derrota (Play Mode)", true)]
        public static bool ValidateForceDefeatInPlayMode()
        {
            return Application.isPlaying;
        }
    }
}
