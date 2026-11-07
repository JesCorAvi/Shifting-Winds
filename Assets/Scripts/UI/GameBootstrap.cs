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

        [Header("Referencias de escena (opcionales; se autodetectan)")]
        public CameraController cameraController;
        public SpriteRenderer shipHullRenderer;
        public SpriteRenderer skyRenderer;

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

            if (shipHullRenderer == null)
            {
                GameObject ship = GameObject.Find("FlyingShip");
                if (ship != null)
                    shipHullRenderer = ship.GetComponent<SpriteRenderer>();
            }

            if (skyRenderer == null)
            {
                GameObject sky = GameObject.Find("SkyBackground");
                if (sky != null)
                    skyRenderer = sky.GetComponent<SpriteRenderer>();
            }

            if (cameraController != null && cameraController.backgroundRenderer == null && skyRenderer != null)
                cameraController.backgroundRenderer = skyRenderer;
        }

        private void ApplyArt()
        {
            if (database.shipHullSprite != null && shipHullRenderer != null)
                shipHullRenderer.sprite = database.shipHullSprite;

            if (database.skySprite != null && skyRenderer != null)
                skyRenderer.sprite = database.skySprite;
        }

        private void ConfigureCamera()
        {
            if (cameraController == null)
                return;

            cameraController.panButton = 1;
            cameraController.minZoom = 3.5f;
            cameraController.maxZoom = 6.5f;

            Camera camera = cameraController.GetComponent<Camera>();
            if (camera != null)
            {
                camera.orthographic = true;
                camera.orthographicSize = 6f;
            }

            cameraController.transform.position = new Vector3(0f, 0f, -10f);
        }

        private void HideWorldRendering()
        {
            if (shipHullRenderer != null)
                shipHullRenderer.enabled = false;

            if (skyRenderer != null)
                skyRenderer.enabled = false;

            if (cameraController != null)
                cameraController.enabled = false;
        }
    }
}
