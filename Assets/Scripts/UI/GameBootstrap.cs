using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Arranca el prototipo. La interfaz completa vive en UI Toolkit
    /// (UIDocument + UXML/USS); el mundo 3D/2D queda solo como referencia de
    /// arte y se oculta.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Datos")]
        public GameDatabase database;

        [Header("Referencias de escena (opcionales)")]
        public CameraController cameraController;

        [Header("UI Toolkit")]
        public Phase1UIController uiController;

        private GameController controller;

        private void Start()
        {
            Initialize();
        }

        public void Initialize()
        {
            if (database == null)
            {
                Debug.LogError("[ShiftingWinds] GameBootstrap sin GameDatabase. Ejecuta 'Shifting Winds/Setup del prototipo' o asigna el asset en el Inspector.");
                return;
            }

            if (database.config == null)
            {
                Debug.LogError("[ShiftingWinds] La GameDatabase no tiene config asignado.");
                return;
            }

            ResolveSceneReferences();
            ApplyArt();
            ConfigureCamera();
            HideWorldRendering();

            Localization.Initialize(database.localization);

            controller = GetComponent<GameController>();
            if (controller == null)
                controller = gameObject.AddComponent<GameController>();

            controller.Initialize(database);

            if (uiController == null)
                uiController = FindFirstObjectByType<Phase1UIController>();

            if (uiController == null)
            {
                Debug.LogError("[ShiftingWinds] No hay Phase1UIController en la escena. Ejecuta 'Shifting Winds/Setup del prototipo'.");
                return;
            }

            uiController.Initialize(controller, database, this);
        }

        public void RestartGame()
        {
            if (controller != null)
                controller.Restart();
        }

        private void ResolveSceneReferences()
        {
            if (cameraController == null)
                cameraController = FindFirstObjectByType<CameraController>();
        }

        private void ApplyArt()
        {
            // El arte completo (cielo, nubes, barco, salas) se renderiza en UI Toolkit
            // a través de Phase1UIController utilizando las texturas y datos de GameDatabase.
        }

        private void ConfigureCamera()
        {
            Camera camera = cameraController != null ? cameraController.GetComponent<Camera>() : null;
            if (camera == null)
                camera = Camera.main ?? FindFirstObjectByType<Camera>();

            if (camera != null)
            {
                camera.orthographic = true;
                camera.orthographicSize = 6f;
                camera.transform.position = new Vector3(0f, 0f, -10f);
            }

            if (cameraController != null)
            {
                cameraController.enabled = false;
            }
        }

        private void HideWorldRendering()
        {
            if (cameraController != null)
                cameraController.enabled = false;
        }
    }
}
