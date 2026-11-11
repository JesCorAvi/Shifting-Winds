using UnityEngine;
using UnityEngine.EventSystems;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Controlador de cámara 2D estilo gestión y supervivencia.
/// Proporciona movimiento por arrastre (panning), zoom con rueda del ratón,
/// clamping dinámico según el aspecto de pantalla y autolimitación del zoom
/// para nunca revelar áreas fuera del SpriteRenderer de fondo.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Referencia del Mundo")]
    [Tooltip("SpriteRenderer que define los límites totales del escenario/refugio.")]
    public SpriteRenderer backgroundRenderer;

    [Header("Configuración de Zoom")]
    [Tooltip("Tamaño ortográfico mínimo (zoom más cercano / máximo acercamiento).")]
    public float minZoom = 2f;

    [Tooltip("Tamaño ortográfico máximo deseado (zoom más lejano). Se auto-restringe si excede el tamaño del fondo.")]
    public float maxZoom = 10f;

    [Tooltip("Sensibilidad o incremento de zoom por cada paso de la rueda del ratón.")]
    public float zoomSpeed = 1f;

    [Tooltip("Velocidad de suavizado del zoom (Lerp). Un valor más alto hace la transición más rápida.")]
    public float zoomSmoothSpeed = 10f;

    [Header("Transición de Vista Exterior (Elevación de Cámara)")]
    [Tooltip("Umbral de zoom ortográfico a partir del cual se inicia la transición al modo exterior cerrado.")]
    public float exteriorZoomThreshold = 5.4f;

    [Tooltip("Factor de transición normalizado (0 = interior jugable con salas, 1 = exterior cerrado con cubierta ovalada).")]
    [Range(0f, 1f)]
    public float exteriorTransition = 0f;

    [Tooltip("Desplazamiento vertical hacia arriba (+Y) de la cámara al elevarse. Hace que la nave descienda suavemente en el encuadre sin alejarla.")]
    public float cameraElevationYOffset = 2.0f;

    [Tooltip("SpriteRenderer opcional de la nave interior en corte.")]
    public SpriteRenderer interiorShipRenderer;

    [Tooltip("SpriteRenderer opcional del casco exterior cerrado en perspectiva.")]
    public SpriteRenderer exteriorHullRenderer;

    [Tooltip("SpriteRenderer opcional de los mástiles y soportes en perspectiva.")]
    public SpriteRenderer exteriorMastsRenderer;

    public System.Action<float> OnExteriorTransition;

    [Header("Opciones de Control")]
    [Tooltip("Si está activo, previene el arrastre de la cámara si el cursor está sobre la interfaz de usuario (UI). Solo se aplica cuando se arrastra con el botón izquierdo.")]
    public bool ignoreUI = true;

    [Tooltip("Botón de ratón para arrastrar la cámara: 0 = izquierdo, 1 = derecho, 2 = central. El izquierdo se reserva para interactuar con la UI del juego.")]
    [Range(0, 2)]
    public int panButton = 1;

    // Referencias internas y estado
    private Camera cam;
    private float targetZoom;
    private Vector3 dragOriginWorld;
    private bool isDragging;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        // Aseguramos que la cámara esté configurada en proyección ortográfica para 2D
        if (!cam.orthographic)
        {
            Debug.LogWarning("[CameraController] La cámara no estaba en modo Orthographic. Cambiada automáticamente a Orthographic.");
            cam.orthographic = true;
        }
    }

    private void Start()
    {
        if (backgroundRenderer == null)
        {
            Debug.LogWarning("[CameraController] No se ha asignado 'Background Renderer' en el Inspector. Asigna el SpriteRenderer del fondo para activar los límites.");
            return;
        }

        // Inicializamos el zoom dentro del rango válido permitido
        float effectiveMax = GetMaxAllowedZoom();
        float effectiveMin = Mathf.Min(minZoom, effectiveMax);
        targetZoom = Mathf.Clamp(cam.orthographicSize, effectiveMin, effectiveMax);
        cam.orthographicSize = targetZoom;

        // Ajustamos la posición inicial al centro/límites válidos
        ClampPosition();
    }

    private void LateUpdate()
    {
        if (backgroundRenderer == null) return;

        // 1. Procesar zoom con la rueda del ratón
        HandleZoom();

        // 2. Procesar movimiento por arrastre (drag/pan)
        HandlePanning();

        // 3. Restringir la posición dentro de los bordes del fondo
        ClampPosition();

        // 4. Si seguimos arrastrando tras el clamp, reanclamos el origen del cursor
        // para evitar acumulación de desfases ("efecto pegajoso" en los bordes)
        if (isDragging)
        {
            dragOriginWorld = GetMouseWorldPosition();
        }

        // 5. Actualizar la transición exterior por umbral de zoom
        UpdateExteriorTransition();
    }

    /// <summary>
    /// Calcula el progreso de transición suave entre vista interior y vista exterior
    /// al alcanzar el zoom máximo (alejamiento extremo) y cross-fadea los renderers asignados.
    /// </summary>
    private void UpdateExteriorTransition()
    {
        float effectiveMax = GetMaxAllowedZoom();
        float threshold = Mathf.Min(exteriorZoomThreshold, effectiveMax - 0.2f);
        
        float rawT = Mathf.InverseLerp(threshold, effectiveMax, cam.orthographicSize);
        // Suavizado cúbico
        exteriorTransition = rawT * rawT * (3f - 2f * rawT);

        if (interiorShipRenderer != null)
        {
            Color c = interiorShipRenderer.color;
            c.a = 1f - exteriorTransition;
            interiorShipRenderer.color = c;
        }

        if (exteriorHullRenderer != null)
        {
            Color c = exteriorHullRenderer.color;
            c.a = exteriorTransition;
            exteriorHullRenderer.color = c;
        }

        if (exteriorMastsRenderer != null)
        {
            Color c = exteriorMastsRenderer.color;
            c.a = exteriorTransition;
            exteriorMastsRenderer.color = c;
        }

        OnExteriorTransition?.Invoke(exteriorTransition);
    }

    /// <summary>
    /// Gestiona el zoom de la cámara modificando orthographicSize con suavizado fluido.
    /// </summary>
    private void HandleZoom()
    {
        float scroll = GetScrollInput();
        float effectiveMax = GetMaxAllowedZoom();
        float effectiveMin = Mathf.Min(minZoom, effectiveMax);

        // Si hay movimiento en la rueda del ratón:
        // scroll > 0: rueda adelante -> acercar (disminuye orthographicSize)
        // scroll < 0: rueda atrás -> alejar (aumenta orthographicSize)
        if (Mathf.Abs(scroll) > 0.001f)
        {
            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, effectiveMin, effectiveMax);
        }

        // Suavizado mediante Lerp
        if (zoomSmoothSpeed > 0f)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothSpeed);
        }
        else
        {
            cam.orthographicSize = targetZoom;
        }

        // Clamping estricto en cada fotograma para que un cambio brusco de aspect ratio o Lerp no sobrepase los límites
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, effectiveMin, effectiveMax);
    }

    /// <summary>
    /// Desplaza la cámara en los ejes X e Y calculando el desfase exacto en coordenadas de mundo.
    /// Esto garantiza que el sprite de fondo se mantenga fijado al cursor sin patinar.
    /// </summary>
    private void HandlePanning()
    {
        // Al pulsar el botón de arrastre configurado
        if (WasPanButtonPressedThisFrame())
        {
            // El botón izquierdo respeta la UI; los botones derecho/central pueden arrastrar sobre ella.
            if (ignoreUI && panButton == 0 && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            dragOriginWorld = GetMouseWorldPosition();
            isDragging = true;
        }
        // Mientras se mantenga pulsado y se arrastre
        else if (IsPanButtonPressed() && isDragging)
        {
            Vector3 currentMouseWorld = GetMouseWorldPosition();
            Vector3 difference = dragOriginWorld - currentMouseWorld;

            // Desplazamiento directo de la cámara
            transform.position += difference;
        }
        // Al soltar el botón
        else if (isDragging && !IsPanButtonPressed())
        {
            isDragging = false;
        }
    }

    /// <summary>
    /// Restringe la posición de la cámara (Mathf.Clamp) para que el viewport jamás
    /// muestre espacio vacío fuera del SpriteRenderer de fondo.
    /// </summary>
    private void ClampPosition()
    {
        if (backgroundRenderer == null) return;

        Bounds bounds = backgroundRenderer.bounds;

        // Semidimensiones visibles de la cámara en unidades de mundo
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        // Rango permitido para el centro de la cámara
        float minX = bounds.min.x + camHalfWidth;
        float maxX = bounds.max.x - camHalfWidth;
        float minY = bounds.min.y + camHalfHeight;
        float maxY = bounds.max.y - camHalfHeight;

        Vector3 pos = transform.position;

        // Elevación vertical de la cámara para la vista exterior elevada (hace descender la nave en el encuadre)
        float elevationOffset = exteriorTransition * cameraElevationYOffset;

        // Si la cámara ocupa el ancho/alto completo o superior, centramos en dicho eje
        pos.x = (minX >= maxX) ? bounds.center.x : Mathf.Clamp(pos.x, minX, maxX);
        pos.y = (minY >= maxY) ? bounds.center.y : Mathf.Clamp(pos.y, minY, maxY);
        pos.y += elevationOffset;

        // Conservamos la coordenada Z original de la cámara (habitualmente -10 en 2D)
        transform.position = pos;
    }

    /// <summary>
    /// Calcula el zoom máximo absoluto permitido según las dimensiones del fondo y la relación de aspecto actual.
    /// Evita que el viewport de la cámara sobrepase el ancho o alto del sprite de fondo.
    /// </summary>
    public float GetMaxAllowedZoom()
    {
        if (backgroundRenderer == null) return maxZoom;

        Bounds bounds = backgroundRenderer.bounds;

        // Límite vertical: el alto del frustum (2 * orthographicSize) no debe exceder el alto del sprite
        float maxByHeight = bounds.size.y / 2f;

        // Límite horizontal: el ancho del frustum (2 * orthographicSize * aspect) no debe exceder el ancho del sprite
        float maxByWidth = bounds.size.x / (2f * cam.aspect);

        // El límite físico es el menor de los dos
        float physicalMax = Mathf.Min(maxByHeight, maxByWidth);

        if (physicalMax <= 0.01f) return maxZoom;

        // Retorna el mínimo entre el límite configurado por el usuario y el límite físico del mapa
        return Mathf.Min(maxZoom, physicalMax);
    }

    /// <summary>
    /// Obtiene la posición del cursor del ratón en coordenadas del mundo sobre el plano Z = 0.
    /// </summary>
    private Vector3 GetMouseWorldPosition()
    {
        Vector2 mouseScreen = GetMouseScreenPosition();

        // En cámaras ortográficas, la coordenada Z enviada a ScreenToWorldPoint representa la distancia
        // desde la cámara al plano deseado. Para el plano Z = 0 con cámara en Z = -10, la distancia es 10.
        Vector3 screenPoint = new Vector3(mouseScreen.x, mouseScreen.y, -cam.transform.position.z);
        Vector3 worldPoint = cam.ScreenToWorldPoint(screenPoint);
        worldPoint.z = 0f;
        return worldPoint;
    }

    #region Input Helpers (Compatibilidad automática con Nuevo Input System y Legacy Input Manager)

    private Vector2 GetMouseScreenPosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.mousePosition;
#else
        return Vector2.zero;
#endif
    }

    private bool WasPanButtonPressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        switch (panButton)
        {
            case 0: return Mouse.current.leftButton.wasPressedThisFrame;
            case 1: return Mouse.current.rightButton.wasPressedThisFrame;
            case 2: return Mouse.current.middleButton.wasPressedThisFrame;
            default: return false;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetMouseButtonDown(Mathf.Clamp(panButton, 0, 2));
#else
        return false;
#endif
    }

    private bool IsPanButtonPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        switch (panButton)
        {
            case 0: return Mouse.current.leftButton.isPressed;
            case 1: return Mouse.current.rightButton.isPressed;
            case 2: return Mouse.current.middleButton.isPressed;
            default: return false;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetMouseButton(Mathf.Clamp(panButton, 0, 2));
#else
        return false;
#endif
    }

    private float GetScrollInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return 0f;
        float scroll = Mouse.current.scroll.ReadValue().y;
        return Mathf.Abs(scroll) > 0.01f ? Mathf.Sign(scroll) : 0f;
#elif ENABLE_LEGACY_INPUT_MANAGER
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        return Mathf.Abs(scroll) > 0.001f ? Mathf.Sign(scroll) : 0f;
#else
        return 0f;
#endif
    }

    #endregion

#if UNITY_EDITOR
    /// <summary>
    /// Dibuja Gizmos en la vista de escena para visualizar los límites del fondo (verde)
    /// y el área de movimiento permitido del centro de la cámara (amarillo).
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (backgroundRenderer == null) return;

        // 1. Límites del fondo (verde)
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(backgroundRenderer.bounds.center, backgroundRenderer.bounds.size);

        // 2. Límites del centro de la cámara (amarillo)
        Camera c = cam != null ? cam : GetComponent<Camera>();
        if (c != null && c.orthographic)
        {
            Bounds b = backgroundRenderer.bounds;
            float halfH = c.orthographicSize;
            float halfW = halfH * c.aspect;

            float minX = b.min.x + halfW;
            float maxX = b.max.x - halfW;
            float minY = b.min.y + halfH;
            float maxY = b.max.y - halfH;

            if (maxX >= minX && maxY >= minY)
            {
                Vector3 center = new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, 0f);
                Vector3 size = new Vector3(maxX - minX, maxY - minY, 0.1f);
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(center, size);
            }
        }
    }
#endif
}
