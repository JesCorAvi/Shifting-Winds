using System;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public enum LeafcutterAntAnimState
    {
        Flying,         // Vuelo libre y planeo majestuoso con aleteo fluido 2.5D
        HookedImpact,   // Impacto balístico del arpón: latigazo, squash & stretch súbito y apertura refleja
        Struggling,     // Forcejeo desesperado al ser arrastrada: aleteo de pánico, tensión de cuerda y pataleo asíncrono
        Captured,       // Atrapada en reposo sobre cubierta
        Exhausted       // Agotamiento progresivo, aleteos espasmódicos lentos
    }

    /// <summary>
    /// Rig procedural articulado 2D de 9 capas para la hormiga cortahojas colosal mediante 100% UI Toolkit.
    /// Ensambla y articula anatómicamente las partes modulares exportadas sobre el lienzo compartido de 2083x1000:
    /// Ala trasera, Pata delantera lejana, Pata media lejana, Pata trasera lejana (duplicada con desfase),
    /// Cuerpo (tórax/cabeza/abdomen), Pata delantera cercana, Pata media cercana, Pata trasera cercana y Ala delantera.
    /// </summary>
    public class LeafcutterAntRigElement : VisualElement
    {
        public const float CanvasAspect = 2.083f; // 2083x1000 px

        // Clases y jerarquía
        private readonly VisualElement bodyContainer;
        private readonly VisualElement wingBack;
        private readonly VisualElement legFrontFar;
        private readonly VisualElement legMidFar;
        private readonly VisualElement legBackFar;
        private readonly VisualElement bodyMain;
        private readonly VisualElement legFrontNear;
        private readonly VisualElement legMidNear;
        private readonly VisualElement legBackNear;
        private readonly VisualElement wingFront;

        // Estado y temporizadores
        private LeafcutterAntAnimState currentState = LeafcutterAntAnimState.Flying;
        private float animTime = 0f;
        private float stateTimer = 0f;
        private bool facingRight = false;
        private Color currentBaseTint = Color.white;

        // Tinte de profundidad relativo por capa (2.5D)
        private static readonly Color TintWingBack = new Color(0.86f, 0.86f, 0.90f, 0.92f);
        private static readonly Color TintLegFar = new Color(0.82f, 0.82f, 0.85f, 1f);
        private static readonly Color TintLegFarBack = new Color(0.80f, 0.80f, 0.83f, 1f);

        // Puntos de pivote anatómicos exactos calculados sobre el lienzo de 2083x1000
        // Centro de masa del tórax: X ~24.5%, Y ~51.0%
        public static readonly TransformOrigin BodyPivot = new TransformOrigin(Length.Percent(24.5f), Length.Percent(51.0f));
        // Alas: anclaje en el nacimiento del tórax
        public static readonly TransformOrigin WingFrontPivot = new TransformOrigin(Length.Percent(16.61f), Length.Percent(52.9f));
        public static readonly TransformOrigin WingBackPivot = new TransformOrigin(Length.Percent(16.85f), Length.Percent(50.1f));
        // Patas cercanas: coxas en el tórax ventral
        public static readonly TransformOrigin LegFrontNearPivot = new TransformOrigin(Length.Percent(18.77f), Length.Percent(53.4f));
        public static readonly TransformOrigin LegMidNearPivot = new TransformOrigin(Length.Percent(27.36f), Length.Percent(49.5f));
        public static readonly TransformOrigin LegBackNearPivot = new TransformOrigin(Length.Percent(28.90f), Length.Percent(51.2f));
        // Patas lejanas: coxas detrás del tórax ventral
        public static readonly TransformOrigin LegFrontFarPivot = new TransformOrigin(Length.Percent(15.70f), Length.Percent(51.0f));
        public static readonly TransformOrigin LegMidFarPivot = new TransformOrigin(Length.Percent(24.87f), Length.Percent(51.1f));
        public static readonly TransformOrigin LegBackFarPivot = new TransformOrigin(Length.Percent(27.80f), Length.Percent(51.2f));

        // Ángulos y escalas actuales suavizados para transiciones orgánicas
        private float curPitch = 0f;
        private float curBodyBob = 0f;
        private float curScaleX = 1f;
        private float curScaleY = 1f;
        private float curWingFrontAngle = 0f;
        private float curWingBackAngle = 0f;
        private float curWingScaleY = 1f;
        private float curLegFrontNear = 0f;
        private float curLegMidNear = 0f;
        private float curLegBackNear = 0f;
        private float curLegFrontFar = 0f;
        private float curLegMidFar = 0f;
        private float curLegBackFar = 0f;

        public LeafcutterAntAnimState CurrentState => currentState;
        public bool FacingRight => facingRight;

        public LeafcutterAntRigElement()
        {
            name = "leafcutter-ant-rig";
            AddToClassList("leafcutter-ant-rig");
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;

            // Contenedor principal del cuerpo: hereda traslación, pitch, escala y orientación horizontal
            bodyContainer = new VisualElement { name = "ant-body-container" };
            bodyContainer.pickingMode = PickingMode.Ignore;
            bodyContainer.style.position = Position.Absolute;
            bodyContainer.style.left = 0;
            bodyContainer.style.top = 0;
            bodyContainer.style.width = Length.Percent(100);
            bodyContainer.style.height = Length.Percent(100);
            bodyContainer.style.transformOrigin = BodyPivot;
            Add(bodyContainer);

            // Instanciar las 9 capas en su orden estricto de atrás hacia delante (Z-Order)
            // 1. Ala trasera
            wingBack = CreateLayerElement("ant-layer-wing-back", WingBackPivot, TintWingBack);
            bodyContainer.Add(wingBack);

            // 2. Pata delantera lejana
            legFrontFar = CreateLayerElement("ant-layer-leg-front-far", LegFrontFarPivot, TintLegFar);
            bodyContainer.Add(legFrontFar);

            // 3. Pata media lejana
            legMidFar = CreateLayerElement("ant-layer-leg-mid-far", LegMidFarPivot, TintLegFar);
            bodyContainer.Add(legMidFar);

            // 4. Pata trasera larga lejana (duplicada con leve desfase horizontal para volumen 2.5D)
            legBackFar = CreateLayerElement("ant-layer-leg-back-far", LegBackFarPivot, TintLegFarBack);
            legBackFar.style.left = Length.Percent(-1.6f); // Leve retracción en X para perspectiva
            bodyContainer.Add(legBackFar);

            // 5. Cuerpo principal (cabeza, tórax, abdomen)
            bodyMain = CreateLayerElement("ant-layer-body-main", BodyPivot, Color.white);
            bodyContainer.Add(bodyMain);

            // 6. Pata delantera cercana
            legFrontNear = CreateLayerElement("ant-layer-leg-front-near", LegFrontNearPivot, Color.white);
            bodyContainer.Add(legFrontNear);

            // 7. Pata media cercana
            legMidNear = CreateLayerElement("ant-layer-leg-mid-near", LegMidNearPivot, Color.white);
            bodyContainer.Add(legMidNear);

            // 8. Pata trasera larga cercana
            legBackNear = CreateLayerElement("ant-layer-leg-back-near", LegBackNearPivot, Color.white);
            bodyContainer.Add(legBackNear);

            // 9. Ala delantera
            wingFront = CreateLayerElement("ant-layer-wing-front", WingFrontPivot, Color.white);
            bodyContainer.Add(wingFront);

            // Asignar texturas modulares desde la caché
            ApplyModularTextures();
            ResetPose();
        }

        private static VisualElement CreateLayerElement(string className, TransformOrigin origin, Color tint)
        {
            var el = new VisualElement();
            el.AddToClassList(className);
            el.pickingMode = PickingMode.Ignore;
            el.style.position = Position.Absolute;
            el.style.left = 0;
            el.style.top = 0;
            el.style.width = Length.Percent(100);
            el.style.height = Length.Percent(100);
            el.style.transformOrigin = origin;
            el.style.unityBackgroundImageTintColor = tint;
            return el;
        }

        private void ApplyModularTextures()
        {
            LeafcutterAntTextureCache.EnsureLoaded();

            SetLayerTexture(bodyMain, LeafcutterAntTextureCache.TexBody);
            SetLayerTexture(wingFront, LeafcutterAntTextureCache.TexWingFront);
            SetLayerTexture(wingBack, LeafcutterAntTextureCache.TexWingBack);
            SetLayerTexture(legMidNear, LeafcutterAntTextureCache.TexLegMidNear);
            SetLayerTexture(legFrontNear, LeafcutterAntTextureCache.TexLegFrontNear);
            SetLayerTexture(legBackNear, LeafcutterAntTextureCache.TexLegBackNear);
            SetLayerTexture(legMidFar, LeafcutterAntTextureCache.TexLegMidFar);
            SetLayerTexture(legFrontFar, LeafcutterAntTextureCache.TexLegFrontFar);
            SetLayerTexture(legBackFar, LeafcutterAntTextureCache.TexLegBackNear); // Pata trasera duplicada
        }

        private static void SetLayerTexture(VisualElement layer, Texture2D tex)
        {
            if (layer != null && tex != null)
            {
                layer.style.backgroundImage = new StyleBackground(tex);
            }
        }

        /// <summary>
        /// Cambia la máquina de estados de animación.
        /// </summary>
        public void SetState(LeafcutterAntAnimState state)
        {
            if (currentState == state) return;
            currentState = state;
            stateTimer = 0f;
        }

        /// <summary>
        /// Modula la dirección horizontal. La criatura en sprite mira originalmente a la izquierda.
        /// </summary>
        public void SetFlipX(bool lookRight)
        {
            facingRight = lookRight;
        }

        /// <summary>
        /// Aplica tinte atmosférico o solar preservando el balance 2.5D de cada capa.
        /// </summary>
        public void SetAtmosphericTint(Color tint)
        {
            currentBaseTint = tint;
            bodyMain.style.unityBackgroundImageTintColor = tint;
            legFrontNear.style.unityBackgroundImageTintColor = tint;
            legMidNear.style.unityBackgroundImageTintColor = tint;
            legBackNear.style.unityBackgroundImageTintColor = tint;
            wingFront.style.unityBackgroundImageTintColor = tint;

            wingBack.style.unityBackgroundImageTintColor = tint * TintWingBack;
            legFrontFar.style.unityBackgroundImageTintColor = tint * TintLegFar;
            legMidFar.style.unityBackgroundImageTintColor = tint * TintLegFar;
            legBackFar.style.unityBackgroundImageTintColor = tint * TintLegFarBack;
        }

        /// <summary>
        /// Restablece la pose base de reposo anatómico.
        /// </summary>
        public void ResetPose()
        {
            curPitch = 0f;
            curBodyBob = 0f;
            curScaleX = 1f;
            curScaleY = 1f;
            curWingFrontAngle = 0f;
            curWingBackAngle = 0f;
            curWingScaleY = 1f;
            curLegFrontNear = 0f;
            curLegMidNear = 0f;
            curLegBackNear = 0f;
            curLegFrontFar = 0f;
            curLegMidFar = 0f;
            curLegBackFar = 0f;
            ApplyTransforms();
        }

        /// <summary>
        /// Actualización procedural en tiempo real: calcula aleteo 2.5D, ondulación corporal,
        /// movimiento secundario pendular y reacciones de captura/forcejeo.
        /// </summary>
        public void UpdateAnimation(float dt, Vector2 velocity, Vector2 pullDirection)
        {
            if (dt <= 0.00001f) return;

            animTime += dt;
            stateTimer += dt;

            // Auto-transición de impacto súbito a forcejeo
            if (currentState == LeafcutterAntAnimState.HookedImpact && stateTimer >= 0.16f)
            {
                SetState(LeafcutterAntAnimState.Struggling);
            }

            // Objetivos de animación según el estado activo
            float targetPitch = 0f;
            float targetBobY = 0f;
            float targetRecoilX = 0f;
            float targetScaleX = 1f;
            float targetScaleY = 1f;
            float targetWingFront = 0f;
            float targetWingBack = 0f;
            float targetWingScaleY = 1f;
            float targetLegFrontNear = 0f;
            float targetLegMidNear = 0f;
            float targetLegBackNear = 0f;
            float targetLegFrontFar = 0f;
            float targetLegMidFar = 0f;
            float targetLegBackFar = 0f;

            switch (currentState)
            {
                case LeafcutterAntAnimState.Flying:
                {
                    // 1. Aleteo de insecto en 2.5D: frecuencia orgánica de ~15.5 Hz
                    float flapFreq = 15.5f * Mathf.PI * 2f;
                    float flapPhase = animTime * flapFreq;

                    // Curva asimétrica de batido: golpe descendente más rápido y enérgico
                    float downstrokeWeight = Mathf.Sin(flapPhase) + 0.28f * Mathf.Sin(2f * flapPhase);
                    float normalizedFlap = (downstrokeWeight + 1.28f) / 2.56f;

                    // Desfase de volumen 2.5D entre alas (~0.35 rad)
                    float flapBackPhase = flapPhase - 0.35f;
                    float downstrokeBack = Mathf.Sin(flapBackPhase) + 0.28f * Mathf.Sin(2f * flapBackPhase);
                    float normalizedFlapBack = (downstrokeBack + 1.28f) / 2.56f;

                    // Ángulos de aleteo (ala delantera y trasera)
                    targetWingFront = Mathf.Lerp(-16f, 28f, normalizedFlap);
                    targetWingBack = Mathf.Lerp(-18f, 25f, normalizedFlapBack);

                    // Escorzo de perspectiva / compresión en extremos del batido
                    float escorzo = 1.0f - 0.18f * Mathf.Abs(Mathf.Sin(flapPhase));
                    targetWingScaleY = escorzo;

                    // Opacidad sutil al alcanzar la máxima velocidad angular del batido
                    float wingSpeed = Mathf.Abs(Mathf.Cos(flapPhase));
                    wingFront.style.opacity = Mathf.Lerp(1.0f, 0.86f, wingSpeed);
                    wingBack.style.opacity = Mathf.Lerp(0.92f, 0.78f, wingSpeed);

                    // 2. Sustentación del cuerpo, flotación y micro-retroceso acoplado
                    targetBobY = Mathf.Sin(animTime * 3.4f) * 3.8f;
                    targetRecoilX = -downstrokeWeight * 1.8f;
                    targetPitch = Mathf.Clamp(velocity.y * -0.06f + velocity.x * 0.02f, -14f, 14f);

                    // Squash & stretch orgánico acoplado al batido (±2%)
                    targetScaleX = 1f + 0.02f * downstrokeWeight;
                    targetScaleY = 1f / targetScaleX;

                    // 3. Patas recogidas en vuelo con movimiento secundario pendular en cascada
                    float pendNear = Mathf.Sin(animTime * 4.2f);
                    float pendMid = Mathf.Sin(animTime * 4.2f - 0.45f);
                    float pendFarBack = Mathf.Sin(animTime * 4.2f - 0.90f);
                    float pendFarBackDup = Mathf.Sin(animTime * 4.2f - 1.65f); // Desfase clave para silueta 2.5D

                    // Delanteras recogidas con baja amplitud
                    targetLegFrontNear = -7f + pendNear * 3.5f;
                    targetLegFrontFar = -9f + pendNear * 3.5f;

                    // Medias con ligera caída
                    targetLegMidNear = 3f + pendMid * 5.0f;
                    targetLegMidFar = 1f + pendMid * 5.0f;

                    // Traseras largas con mayor inercia y retraso a la velocidad
                    float inertiaLag = Mathf.Clamp(velocity.x * -0.04f, -8f, 8f);
                    targetLegBackNear = 14f + pendFarBack * 9.5f + inertiaLag;
                    targetLegBackFar = 12f + pendFarBackDup * 9.5f + inertiaLag;
                    break;
                }

                case LeafcutterAntAnimState.HookedImpact:
                {
                    // Latigazo violento súbito con squash & stretch
                    float t = Mathf.Clamp01(stateTimer / 0.16f);
                    float impactJerk = Mathf.Sin(t * Mathf.PI);

                    targetScaleX = 1f + 0.22f * impactJerk;
                    targetScaleY = 1f - 0.18f * impactJerk;
                    targetPitch = -24f * (1f - t);

                    // Alas sacudidas bruscamente hacia arriba
                    targetWingFront = 38f + Mathf.Sin(stateTimer * 45f) * 6f;
                    targetWingBack = 34f + Mathf.Sin(stateTimer * 45f + 0.5f) * 6f;

                    // Apertura refleja de las 6 patas ante el golpe
                    targetLegFrontNear = -28f * impactJerk;
                    targetLegFrontFar = -32f * impactJerk;
                    targetLegMidNear = 12f * impactJerk;
                    targetLegMidFar = 10f * impactJerk;
                    targetLegBackNear = 36f * impactJerk;
                    targetLegBackFar = 40f * impactJerk;
                    break;
                }

                case LeafcutterAntAnimState.Struggling:
                {
                    // Aleteo frenético de pánico a ~32 Hz con ciclos de ráfaga y agotamiento
                    float cycle = Mathf.Repeat(animTime, 0.55f);
                    bool isBurst = cycle < 0.42f;
                    float panicFreq = isBurst ? (32f * Mathf.PI * 2f) : (14f * Mathf.PI * 2f);
                    float panicPhase = animTime * panicFreq;

                    // Ruido multi-armónico para aleteo errático
                    float jitter = Mathf.Sin(animTime * 48f) * 4.5f + Mathf.Sin(animTime * 82f) * 2.8f;
                    float amp = isBurst ? 38f : 18f;

                    targetWingFront = Mathf.Sin(panicPhase) * amp + jitter;
                    targetWingBack = Mathf.Sin(panicPhase - 0.4f) * (amp * 0.95f) + jitter;
                    targetWingScaleY = 1f - 0.22f * Mathf.Abs(Mathf.Sin(panicPhase));

                    // Tensión de tiro orientada según el vector de arrastre de la cuerda
                    if (pullDirection.sqrMagnitude > 0.001f)
                    {
                        float angleToPull = Mathf.Atan2(pullDirection.y, Mathf.Abs(pullDirection.x)) * Mathf.Rad2Deg;
                        targetPitch = Mathf.Clamp(angleToPull * 0.6f + jitter * 1.5f, -32f, 32f);
                    }
                    else
                    {
                        targetPitch = Mathf.Sin(animTime * 14f) * 12f + jitter;
                    }

                    targetScaleX = 1f + Mathf.Sin(animTime * 28f) * 0.05f;
                    targetScaleY = 1f / targetScaleX;

                    // Pataleo frenético asíncrono
                    float kickPhase = animTime * 18f;
                    // Delanteras manotean y rasgan hacia delante
                    targetLegFrontNear = Mathf.Sin(kickPhase) * 26f - 14f;
                    targetLegFrontFar = Mathf.Sin(kickPhase + 1.4f) * 28f - 16f;

                    // Medias patalean con amplitud media
                    targetLegMidNear = Mathf.Sin(kickPhase + 0.8f) * 20f + 6f;
                    targetLegMidFar = Mathf.Sin(kickPhase + 2.2f) * 22f + 4f;

                    // Ambas patas traseras largas lanzan patadas amplias desfasadas entre sí
                    targetLegBackNear = Mathf.Sin(kickPhase + 1.2f) * 36f + 16f;
                    targetLegBackFar = Mathf.Sin(kickPhase + 2.8f) * 38f + 14f;
                    break;
                }

                case LeafcutterAntAnimState.Captured:
                case LeafcutterAntAnimState.Exhausted:
                {
                    // Caída progresiva aletargada, alas bajas y temblor débil
                    float exhaustPhase = animTime * 3f;
                    float tremor = Mathf.Sin(animTime * 36f) * 0.8f;

                    targetWingFront = 14f + tremor;
                    targetWingBack = 12f + tremor;
                    targetWingScaleY = 0.94f;
                    targetPitch = 6f;

                    targetLegFrontNear = -4f + tremor;
                    targetLegFrontFar = -6f + tremor;
                    targetLegMidNear = 8f;
                    targetLegMidFar = 6f;
                    targetLegBackNear = 18f;
                    targetLegBackFar = 16f;
                    break;
                }
            }

            // Suavizado continuo de interpolación (sin saltos bruscos)
            float smoothSpeed = (currentState == LeafcutterAntAnimState.HookedImpact) ? 26f : 16f;
            float lerpT = Mathf.Clamp01(dt * smoothSpeed);

            curPitch = Mathf.Lerp(curPitch, targetPitch, lerpT);
            curBodyBob = Mathf.Lerp(curBodyBob, targetBobY, lerpT);
            curScaleX = Mathf.Lerp(curScaleX, targetScaleX, lerpT);
            curScaleY = Mathf.Lerp(curScaleY, targetScaleY, lerpT);

            curWingFrontAngle = Mathf.Lerp(curWingFrontAngle, targetWingFront, Mathf.Clamp01(dt * 32f));
            curWingBackAngle = Mathf.Lerp(curWingBackAngle, targetWingBack, Mathf.Clamp01(dt * 32f));
            curWingScaleY = Mathf.Lerp(curWingScaleY, targetWingScaleY, Mathf.Clamp01(dt * 28f));

            curLegFrontNear = Mathf.Lerp(curLegFrontNear, targetLegFrontNear, lerpT);
            curLegMidNear = Mathf.Lerp(curLegMidNear, targetLegMidNear, lerpT);
            curLegBackNear = Mathf.Lerp(curLegBackNear, targetLegBackNear, lerpT);
            curLegFrontFar = Mathf.Lerp(curLegFrontFar, targetLegFrontFar, lerpT);
            curLegMidFar = Mathf.Lerp(curLegMidFar, targetLegMidFar, lerpT);
            curLegBackFar = Mathf.Lerp(curLegBackFar, targetLegBackFar, lerpT);

            ApplyTransforms();
        }

        private void ApplyTransforms()
        {
            // El sprite original mira hacia la IZQUIERDA. Si facingRight es true, invertimos X con -1.
            float dirSign = facingRight ? -1f : 1f;

            // Contenedor del cuerpo: orienta horizontalmente, rota el cabeceo y traslada el micro-retroceso
            bodyContainer.style.scale = new Scale(new Vector2(curScaleX * dirSign, curScaleY));
            bodyContainer.style.rotate = new Rotate(Angle.Degrees(curPitch));
            bodyContainer.style.top = curBodyBob;

            // Alas
            wingFront.style.rotate = new Rotate(Angle.Degrees(curWingFrontAngle));
            wingFront.style.scale = new Scale(new Vector2(1f, curWingScaleY));

            wingBack.style.rotate = new Rotate(Angle.Degrees(curWingBackAngle));
            wingBack.style.scale = new Scale(new Vector2(1f, curWingScaleY));

            // Patas cercanas
            legFrontNear.style.rotate = new Rotate(Angle.Degrees(curLegFrontNear));
            legMidNear.style.rotate = new Rotate(Angle.Degrees(curLegMidNear));
            legBackNear.style.rotate = new Rotate(Angle.Degrees(curLegBackNear));

            // Patas lejanas
            legFrontFar.style.rotate = new Rotate(Angle.Degrees(curLegFrontFar));
            legMidFar.style.rotate = new Rotate(Angle.Degrees(curLegMidFar));
            legBackFar.style.rotate = new Rotate(Angle.Degrees(curLegBackFar));
        }
    }

    /// <summary>
    /// Caché y cargador de texturas modulares de alta fidelidad para el rig de la hormiga cortahojas.
    /// Funciona tanto en el Editor como en compilaciones Standalone runtime sin dependencias de AssetDatabase.
    /// </summary>
    public static class LeafcutterAntTextureCache
    {
        private const string BaseDir = "Assets/Sprites/Criaturas voladoras/Hormiga corta hoja";

        public static Texture2D TexBody { get; private set; }
        public static Texture2D TexWingFront { get; private set; }
        public static Texture2D TexWingBack { get; private set; }
        public static Texture2D TexLegMidNear { get; private set; }
        public static Texture2D TexLegFrontNear { get; private set; }
        public static Texture2D TexLegBackNear { get; private set; }
        public static Texture2D TexLegMidFar { get; private set; }
        public static Texture2D TexLegFrontFar { get; private set; }

        public static bool IsLoaded => TexBody != null && TexWingFront != null;

        public static void EnsureLoaded()
        {
            if (IsLoaded) return;

            TexBody = LoadTexture($"{BaseDir}/Cuerpo hormiga/cuerpo_hormiga_cortahoja_v01.png");
            TexWingFront = LoadTexture($"{BaseDir}/Alas hormigas/ala_hormiga_cortahoja_v01.png");
            TexWingBack = LoadTexture($"{BaseDir}/Alas hormigas/ala_hormiga_cortahoja_v02.png");
            TexLegMidNear = LoadTexture($"{BaseDir}/Patas hormigas/pata_hormiga_cortahoja_v01.png");
            TexLegFrontNear = LoadTexture($"{BaseDir}/Patas hormigas/pata_hormiga_cortahoja_v02.png");
            TexLegBackNear = LoadTexture($"{BaseDir}/Patas hormigas/pata_hormiga_cortahoja_v03.png");
            TexLegMidFar = LoadTexture($"{BaseDir}/Patas hormigas/pata_hormiga_cortahoja_v04.png");
            TexLegFrontFar = LoadTexture($"{BaseDir}/Patas hormigas/pata_hormiga_cortahoja_v05.png");
        }

        private static Texture2D LoadTexture(string path)
        {
#if UNITY_EDITOR
            Texture2D editorTex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (editorTex != null)
                return editorTex;
#endif

            if (File.Exists(path))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(bytes))
                    {
                        tex.filterMode = FilterMode.Bilinear;
                        tex.wrapMode = TextureWrapMode.Clamp;
                        return tex;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[LeafcutterAntRig] Error cargando textura {path}: {ex.Message}");
                }
            }

            return null;
        }
    }
}
