using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Gestión de la fauna aérea ambiental en tiempo real mediante 100% UI Toolkit.
    /// Spawnea hormigas cortahojas gigantes aladas en el fondo con animación de aleteo
    /// en USS y sincronización cromática con el reloj circadiano.
    /// </summary>
    public partial class GameUIController
    {
        private const int AmbientAntPoolSize = 6;
        private const float BaseAntAspect = 2.083f; // 2083x1000 original
        // Tasa de spawn reducida un 75% (intervalos cuadruplicados de 8-20s a 32-80s)
        private const float MinFaunaSpawnInterval = 32f;
        private const float MaxFaunaSpawnInterval = 80f;

        private class AmbientAntItem
        {
            public VisualElement Container;
            public VisualElement BodyElement;
            public VisualElement WingBlurElement;
            public LeafcutterAntRigElement Rig;
            public IVisualElementScheduledItem ScheduledFlap;
            public bool IsActive;
            public bool FlapState;
            public float CurrentX;
            public float CurrentY;
            public float BaseY;
            public float TargetX;
            public float Speed;
            public float Depth;
            public bool FlyingRight;
            public float WaveAmplitude;
            public float WaveFrequency;
            public float WavePhase;
            public float ElapsedFlightTime;
            public int ColorVariationIndex;
            public bool IsTargetedByHunter;
        }

        private VisualElement ambientFaunaContainer;
        private readonly List<AmbientAntItem> ambientAntPool = new List<AmbientAntItem>();
        private readonly Sprite[] ambientAntSprites = new Sprite[4];

        private float faunaSpawnTimer = 0f;
        private float nextFaunaSpawnInterval = 25f;
        private float faunaPairDelayTimer = 0f;
        private bool pendingPairSpawn = false;

        private void InitializeAmbientFauna()
        {
            if (root == null)
                return;

            ambientFaunaContainer = root.Q<VisualElement>("ambient-fauna-container");
            if (ambientFaunaContainer == null && skyElement != null)
            {
                ambientFaunaContainer = new VisualElement();
                ambientFaunaContainer.name = "ambient-fauna-container";
                ambientFaunaContainer.AddToClassList("ambient-fauna-container");
                skyElement.Add(ambientFaunaContainer);
            }

            if (ambientFaunaContainer == null)
                return;

            ambientFaunaContainer.Clear();
            ambientAntPool.Clear();

            // Cargar los 4 sprites de hormiga cortahojas. Si falta alguna variante
            // (el arte actual solo incluye 3 cuerpos completos), reutilizamos la
            // primera disponible para que ninguna hormiga aparezca invisible.
            for (int i = 0; i < 4; i++)
            {
                ambientAntSprites[i] = LoadAntSprite(i + 1);
            }

            Sprite fallbackAnt = null;
            for (int i = 0; i < 4; i++)
            {
                if (ambientAntSprites[i] != null)
                {
                    fallbackAnt = ambientAntSprites[i];
                    break;
                }
            }
            if (fallbackAnt != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (ambientAntSprites[i] == null)
                        ambientAntSprites[i] = fallbackAnt;
                }
            }

            // Instanciar el pool de elementos visuales
            for (int i = 0; i < AmbientAntPoolSize; i++)
            {
                AmbientAntItem item = CreateAmbientAntItem();
                ambientAntPool.Add(item);
                ambientFaunaContainer.Add(item.Container);
            }

            faunaSpawnTimer = 0f;
            nextFaunaSpawnInterval = UnityEngine.Random.Range(20f, 40f);
            pendingPairSpawn = false;
        }

        private AmbientAntItem CreateAmbientAntItem()
        {
            var item = new AmbientAntItem();

            // Contenedor de posición y escala
            item.Container = new VisualElement();
            item.Container.name = "fauna-ant-container";
            item.Container.AddToClassList("fauna-ant-container");
            item.Container.pickingMode = PickingMode.Ignore;
            item.Container.style.display = DisplayStyle.None;

            // Cuerpo base del insecto
            item.BodyElement = new VisualElement();
            item.BodyElement.name = "fauna-ant-body";
            item.BodyElement.AddToClassList("fauna-ant");
            item.BodyElement.pickingMode = PickingMode.Ignore;

            // Capa superpuesta opcional de desenfoque (oculta para no duplicar el cuerpo del sprite completo)
            item.WingBlurElement = new VisualElement();
            item.WingBlurElement.name = "fauna-ant-wing-blur";
            item.WingBlurElement.AddToClassList("fauna-ant-wing-blur");
            item.WingBlurElement.pickingMode = PickingMode.Ignore;
            item.WingBlurElement.style.display = DisplayStyle.None;

            // Rig articulado procedural 2.5D
            item.Rig = new LeafcutterAntRigElement();
            item.Rig.style.width = Length.Percent(100);
            item.Rig.style.height = Length.Percent(100);
            item.Rig.style.display = DisplayStyle.None;
            item.Container.Add(item.Rig);

            item.Container.Add(item.BodyElement);

            // Animación de alta frecuencia de aleteo en USS cada 65ms
            item.ScheduledFlap = item.Container.schedule.Execute(() =>
            {
                if (!item.IsActive)
                    return;

                item.FlapState = !item.FlapState;
                if (item.FlapState)
                {
                    item.BodyElement.AddToClassList("aleteo-activo");
                    item.WingBlurElement.AddToClassList("aleteo-activo-wing");
                }
                else
                {
                    item.BodyElement.RemoveFromClassList("aleteo-activo");
                    item.WingBlurElement.RemoveFromClassList("aleteo-activo-wing");
                }
            }).Every(65);

            return item;
        }

        private void UpdateAmbientFauna(float simDt, float unscaledDt)
        {
            if (ambientFaunaContainer == null || controller == null)
                return;

            // Avanzar temporizador de spawn si el juego no está en pausa
            if (simDt > 0.0001f)
            {
                faunaSpawnTimer += simDt;
                if (faunaSpawnTimer >= nextFaunaSpawnInterval)
                {
                    faunaSpawnTimer = 0f;
                    nextFaunaSpawnInterval = UnityEngine.Random.Range(MinFaunaSpawnInterval, MaxFaunaSpawnInterval);
                    SpawnAmbientAnt();

                    // 20% de probabilidad de generar una pareja desfasada
                    if (UnityEngine.Random.value < 0.20f)
                    {
                        pendingPairSpawn = true;
                        faunaPairDelayTimer = UnityEngine.Random.Range(0.6f, 1.3f);
                    }
                }

                if (pendingPairSpawn)
                {
                    faunaPairDelayTimer -= simDt;
                    if (faunaPairDelayTimer <= 0f)
                    {
                        pendingPairSpawn = false;
                        SpawnAmbientAnt();
                    }
                }
            }

            // Evaluación de tinte atmosférico por hora solar
            GameState state = controller.State;
            float hour = state != null ? state.InGameHour : 12f;
            GameConfig cfg = (state != null && state.Config != null) ? state.Config : (database != null ? database.config : null);
            SolarLayerTints tints = AtmosphericLightingSystem.EvaluateSolarTints(hour, cfg);

            // Actualizar movimiento de insectos activos
            bool anyAntFlying = false;
            for (int i = 0; i < ambientAntPool.Count; i++)
            {
                AmbientAntItem item = ambientAntPool[i];
                if (!item.IsActive)
                    continue;

                if (simDt > 0.0001f)
                {
                    item.ElapsedFlightTime += simDt;

                    if (item.FlyingRight)
                    {
                        item.CurrentX += item.Speed * simDt;
                    }
                    else
                    {
                        item.CurrentX -= item.Speed * simDt;
                    }

                    // Suave oscilación senoidal en el eje Y
                    item.CurrentY = item.BaseY + Mathf.Sin(item.ElapsedFlightTime * item.WaveFrequency + item.WavePhase) * item.WaveAmplitude;

                    item.Container.style.left = item.CurrentX;
                    item.Container.style.top = item.CurrentY;
                }

                // Iluminación ambiental limpia para preservar los colores originales sin ensuciar los tonos pastel
                Color antTint = EvaluateAntLighting(hour);
                item.BodyElement.style.unityBackgroundImageTintColor = antTint;
                if (item.Rig != null && item.Rig.style.display == DisplayStyle.Flex)
                {
                    item.Rig.SetAtmosphericTint(antTint);
                    float animDt = (simDt > 0.0001f) ? simDt : unscaledDt;
                    Vector2 flightVel = new Vector2(item.FlyingRight ? item.Speed : -item.Speed, 0f);
                    item.Rig.UpdateAnimation(animDt, flightVel, Vector2.zero);
                }

                // Despawn al cruzar los límites horizontales de la pantalla
                if (item.FlyingRight && item.CurrentX >= item.TargetX)
                {
                    DespawnAmbientAnt(item);
                }
                else if (!item.FlyingRight && item.CurrentX <= item.TargetX)
                {
                    DespawnAmbientAnt(item);
                }

                if (item.IsActive)
                    anyAntFlying = true;
            }

            AudioManager.SetBugFlyLoopActive(anyAntFlying && simDt > 0.0001f);
        }

        private void SpawnAmbientAnt()
        {
            AmbientAntItem freeItem = null;
            for (int i = 0; i < ambientAntPool.Count; i++)
            {
                if (!ambientAntPool[i].IsActive)
                {
                    freeItem = ambientAntPool[i];
                    break;
                }
            }

            if (freeItem == null)
                return;

            // Elegir aleatoriamente una de las 4 variaciones de color
            int variantIdx = UnityEngine.Random.Range(0, 4);
            Sprite chosenSprite = ambientAntSprites[variantIdx];
            if (chosenSprite != null)
            {
                freeItem.BodyElement.style.backgroundImage = new StyleBackground(chosenSprite);
                freeItem.WingBlurElement.style.backgroundImage = new StyleBackground(chosenSprite);
            }
            freeItem.ColorVariationIndex = variantIdx;

            // Profundidad de 0.65x a 1.0x para dar sensación de lejanía/cercanía
            float depth = UnityEngine.Random.Range(0.65f, 1.0f);
            freeItem.Depth = depth;

            // Escala 3 veces mayor (~6m de longitud colosal: 255px a 285px de ancho por 122px a 137px de alto)
            float baseWidth = UnityEngine.Random.Range(255f, 285f) * depth;
            float baseHeight = baseWidth / BaseAntAspect;
            freeItem.Container.style.width = baseWidth;
            freeItem.Container.style.height = baseHeight;

            // Dirección de vuelo horizontal (50% a cada lado)
            bool flyingRight = UnityEngine.Random.value > 0.5f;
            freeItem.FlyingRight = flyingRight;

            if (flyingRight)
            {
                freeItem.CurrentX = -320f;
                freeItem.TargetX = 2240f;
                // Invertir eje X porque el sprite original mira hacia la izquierda
                freeItem.Container.AddToClassList("fauna-flip-right");
            }
            else
            {
                freeItem.CurrentX = 2240f;
                freeItem.TargetX = -320f;
                freeItem.Container.RemoveFromClassList("fauna-flip-right");
            }

            // Altura base en el cielo (por encima de las montañas, en área abierta)
            freeItem.BaseY = UnityEngine.Random.Range(40f, 380f);
            freeItem.CurrentY = freeItem.BaseY;

            // Velocidad constante majestuosa modulada por profundidad
            float baseSpeed = UnityEngine.Random.Range(110f, 175f);
            freeItem.Speed = baseSpeed * depth;

            // Parámetros de oscilación senoidal orgánica adaptados a gran escala
            freeItem.WaveAmplitude = UnityEngine.Random.Range(20f, 45f) * depth;
            freeItem.WaveFrequency = UnityEngine.Random.Range(1.4f, 2.2f);
            freeItem.WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            freeItem.ElapsedFlightTime = 0f;

            freeItem.Container.style.left = freeItem.CurrentX;
            freeItem.Container.style.top = freeItem.CurrentY;

            freeItem.IsActive = true;
            freeItem.IsTargetedByHunter = false;
            freeItem.Container.style.display = DisplayStyle.Flex;

            if (freeItem.Rig != null && LeafcutterAntTextureCache.IsLoaded)
            {
                freeItem.Rig.SetState(LeafcutterAntAnimState.Flying);
                freeItem.Rig.style.display = DisplayStyle.Flex;
                freeItem.BodyElement.style.display = DisplayStyle.None;
            }
            else
            {
                if (freeItem.Rig != null) freeItem.Rig.style.display = DisplayStyle.None;
                freeItem.BodyElement.style.display = DisplayStyle.Flex;
            }
        }

        private void DespawnAmbientAnt(AmbientAntItem item)
        {
            if (item == null)
                return;

            item.IsActive = false;
            item.IsTargetedByHunter = false;
            item.Container.style.display = DisplayStyle.None;
            if (item.Rig != null) item.Rig.style.display = DisplayStyle.None;
            item.BodyElement.RemoveFromClassList("aleteo-activo");
            item.WingBlurElement.RemoveFromClassList("aleteo-activo-wing");
        }

        /// <summary>
        /// Localiza una hormiga ambiental activa que esté cruzando el espacio aéreo sobre la nave
        /// y que aún no haya sido marcada como objetivo de caza.
        /// </summary>
        private AmbientAntItem FindPassingAntOverShip(float minCanvasX, float maxCanvasX)
        {
            if (ambientAntPool == null) return null;
            for (int i = 0; i < ambientAntPool.Count; i++)
            {
                AmbientAntItem item = ambientAntPool[i];
                if (item != null && item.IsActive && !item.IsTargetedByHunter)
                {
                    if (item.CurrentX >= minCanvasX && item.CurrentX <= maxCanvasX)
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Intercepta y desactiva del cielo la hormiga ambiental tras ser alcanzada por el arpón.
        /// </summary>
        private void InterceptAmbientAnt(AmbientAntItem item)
        {
            if (item == null) return;
            item.IsActive = false;
            item.IsTargetedByHunter = false;
            if (item.Container != null)
                item.Container.style.display = DisplayStyle.None;
            item.BodyElement?.RemoveFromClassList("aleteo-activo");
            item.WingBlurElement?.RemoveFromClassList("aleteo-activo-wing");
        }

        private void CleanupAmbientFauna()
        {
            for (int i = 0; i < ambientAntPool.Count; i++)
            {
                AmbientAntItem item = ambientAntPool[i];
                if (item != null)
                {
                    item.ScheduledFlap?.Pause();
                    DespawnAmbientAnt(item);
                }
            }
            ambientAntPool.Clear();
        }

        private static Sprite LoadAntSprite(int variant1To4)
        {
            string numStr = variant1To4.ToString("00");
            string resourcePath = $"Criaturas voladoras/Hormiga corta hoja/hormiga_cortahoja_v{numStr}";

            // El PNG está importado como sprite múltiple con un sprite recortado.
            // Resources.LoadAll devuelve ese sub-sprite, igual que AssetDatabase en el editor.
            Sprite[] sprites = Resources.LoadAll<Sprite>(resourcePath);
            if (sprites != null && sprites.Length > 0)
                return sprites[0];

            Sprite single = Resources.Load<Sprite>(resourcePath);
            if (single != null)
                return single;

            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex != null)
            {
                return Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }

            Debug.LogWarning($"[AmbientFauna] No se encontró el sprite de hormiga en Resources: {resourcePath}");
            return null;
        }

        public static Color EvaluateAntLighting(float hour)
        {
            // Pleno día (8.5h a 17.5h): Blanco puro para preservar los colores del sprite 100% limpios
            if (hour >= 8.5f && hour <= 17.5f)
                return Color.white;

            // Amanecer (4.5h a 8.5h): Transición suave de noche a día con ligero toque cálido
            if (hour >= 4.5f && hour < 8.5f)
            {
                float t = Mathf.InverseLerp(4.5f, 8.5f, hour);
                Color nightColor = new Color(0.40f, 0.44f, 0.58f, 1f);
                Color dawnColor = new Color(1.0f, 0.96f, 0.92f, 1f);
                return Color.Lerp(nightColor, dawnColor, t);
            }

            // Atardecer (17.5h a 21.5h): Transición de día a noche con suave calidez dorada
            if (hour > 17.5f && hour <= 21.5f)
            {
                float t = Mathf.InverseLerp(17.5f, 21.5f, hour);
                Color duskWarm = new Color(1.0f, 0.94f, 0.88f, 1f);
                Color nightColor = new Color(0.40f, 0.44f, 0.58f, 1f);
                return Color.Lerp(duskWarm, nightColor, t);
            }

            // Noche (21.5h a 4.5h): Atenuación limpia sin distorsión de matiz
            return new Color(0.38f, 0.42f, 0.55f, 1f);
        }

        /// <summary>
        /// Devuelve un sprite aleatorio de entre las 4 variantes de hormiga cortahojas aladas para el sistema de arpones.
        /// </summary>
        public Sprite GetRandomAmbientAntSprite()
        {
            int idx = UnityEngine.Random.Range(0, 4);
            if (ambientAntSprites[idx] != null)
                return ambientAntSprites[idx];
            return LoadAntSprite(idx + 1);
        }
    }
}
