# -*- coding: utf-8 -*-
with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add CloudItem class and fields near top of Phase1UIController class
fields_target = "private Label shipNameLabel;"
new_fields = """private Label shipNameLabel;

        // Capas y elementos de Ambiente, Nubes y Viento
        private class CloudItem
        {
            public VisualElement Element;
            public float X;
            public float Y;
            public float BaseSpeed;
            public float WavePhase;
            public float WaveAmp;
            public float Width;
            public float Height;
            public bool IsWindStreak;
            public bool IsForeground;
        }

        private VisualElement cloudsContainer;
        private VisualElement foreWindContainer;
        private readonly List<CloudItem> cloudItems = new List<CloudItem>();
        private float currentShipFloatingTop = 80f;
        private float currentShipTilt = 0f;"""

if fields_target not in text:
    raise RuntimeError("fields_target not found!")
text = text.replace(fields_target, new_fields, 1)

# 2. Update Initialize() to remove schedule.Execute(AnimateTokens).Every(50)
schedule_target = "            root.schedule.Execute(AnimateTokens).Every(50);"
if schedule_target not in text:
    raise RuntimeError("schedule_target not found!")
text = text.replace(schedule_target, "            // Animaciones de entorno y tokens ahora se ejecutan en Update() a 60 FPS nativos", 1)

# 3. Update CacheStaticElements() to cache cloudsContainer and foreWindContainer
cache_target = """            shipElement = root.Q<VisualElement>("ship");
            roomLayer = root.Q<VisualElement>("room-layer");
            crewDeck = root.Q<VisualElement>("crew-deck");"""

new_cache = """            shipElement = root.Q<VisualElement>("ship");
            roomLayer = root.Q<VisualElement>("room-layer");
            crewDeck = root.Q<VisualElement>("crew-deck");

            cloudsContainer = root.Q<VisualElement>("clouds-container");
            foreWindContainer = root.Q<VisualElement>("fore-wind-container");
            if (cloudsContainer != null) cloudsContainer.pickingMode = PickingMode.Ignore;
            if (foreWindContainer != null) foreWindContainer.pickingMode = PickingMode.Ignore;
            InitCloudEnvironment();"""

if cache_target not in text:
    raise RuntimeError("cache_target not found!")
text = text.replace(cache_target, new_cache, 1)

# 4. Update OnDestroy() to clear cloud sprite cache
destroy_target = """        private void OnDestroy()
        {
            if (controller != null)
                controller.StateChanged -= Refresh;

            Localization.LanguageChanged -= OnLanguageChanged;
        }"""

new_destroy = """        private void OnDestroy()
        {
            if (controller != null)
                controller.StateChanged -= Refresh;

            Localization.LanguageChanged -= OnLanguageChanged;
            CloudSpriteGenerator.ClearCache();
        }"""

if destroy_target not in text:
    raise RuntimeError("destroy_target not found!")
text = text.replace(destroy_target, new_destroy, 1)

# 5. Update Update() to call AnimateEnvironment and AnimateTokens
update_target = """        private void Update()
        {
            if (!initialized || Keyboard.current == null)
                return;"""

new_update = """        private void Update()
        {
            if (!initialized)
                return;

            float dt = Time.deltaTime;
            AnimateEnvironment(dt);
            AnimateTokens(dt);

            if (Keyboard.current == null)
                return;"""

if update_target not in text:
    raise RuntimeError("update_target not found!")
text = text.replace(update_target, new_update, 1)

# 6. Update UpdateEnvironment to not override shipElement.style.top directly
old_landed_top = "shipElement.style.top = 145f;"
new_landed_top = "// shipElement.style.top gestionado fluidamente por AnimateEnvironment"
if old_landed_top not in text:
    raise RuntimeError("old_landed_top not found!")
text = text.replace(old_landed_top, new_landed_top, 1)

old_flight_top = "shipElement.style.top = 80f;"
new_flight_top = "// shipElement.style.top gestionado fluidamente por AnimateEnvironment"
if old_flight_top not in text:
    raise RuntimeError("old_flight_top not found!")
text = text.replace(old_flight_top, new_flight_top, 1)

# 7. Replace CrewTokenUI class
old_token_class_start = "        private class CrewTokenUI"
old_token_class_end = "        private class BuildRowUI"
idx1 = text.find(old_token_class_start)
idx2 = text.find(old_token_class_end)

if idx1 < 0 or idx2 < 0:
    raise RuntimeError("CrewTokenUI class boundaries not found!")

new_token_class = """        private class CrewTokenUI
        {
            public readonly VisualElement Root;
            public readonly Image Character;
            public readonly Label Name;
            public readonly Label StatusIcon;
            public CrewMember Crew { get; private set; }

            public float FacingDirection = 1f;
            public float DeckLeft;
            public float DeckTop;
            public float CurrentLeft;
            public float CurrentTop;
            public float TargetLeft;
            public float TargetTop;
            public float NextWanderTime;
            public bool MotionInitialized;
            public bool Pressed;
            public bool Moved;
            public int PointerId;
            public Vector2 StartPointer;
            public float StartLeft;
            public float StartTop;

            public CrewTokenUI(VisualElement root)
            {
                Root = root;
                Character = root.Q<Image>("token-character");
                Name = root.Q<Label>("token-name");
                StatusIcon = root.Q<Label>("token-status-icon");

                Character.scaleMode = ScaleMode.ScaleToFit;
                Character.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));
                Root.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));

                if (StatusIcon != null)
                    StatusIcon.pickingMode = PickingMode.Ignore;

                SetChildrenPickingIgnore(root);
                root.pickingMode = PickingMode.Position;
            }

            public void SetCrew(CrewMember crew, bool selected)
            {
                Crew = crew;
                if (crew == null || crew.IsOnExpedition)
                {
                    Root.style.display = DisplayStyle.None;
                    return;
                }

                Root.style.display = DisplayStyle.Flex;
                if (selected)
                    Root.AddToClassList("selected");
                else
                    Root.RemoveFromClassList("selected");

                Sprite character = crew.CharacterSprite;

                Character.sprite = character;
                Character.style.backgroundColor = character == null && crew.Definition != null
                    ? crew.Definition.placeholderColor
                    : Color.clear;
                Name.text = crew.FirstName;
            }
        }

"""

text = text[:idx1] + new_token_class + text[idx2:]

# 8. Replace AnimateTokens and add InitCloudEnvironment and AnimateEnvironment
animate_start = text.find("        private void AnimateTokens()")
animate_end = text.find("        private void UpdateLog()")
if animate_start < 0 or animate_end < 0:
    raise RuntimeError("AnimateTokens boundaries not found!")

new_animation_methods = """        #region Animaciones de Ambiente y Personajes

        private void InitCloudEnvironment()
        {
            if (cloudsContainer == null) return;
            cloudsContainer.Clear();
            if (foreWindContainer != null) foreWindContainer.Clear();
            cloudItems.Clear();

            // 1. Capa de Nubes Lejanas (fondos altos, lentas)
            for (int i = 0; i < 5; i++)
            {
                VisualElement el = new VisualElement();
                el.AddToClassList("cloud-element");
                el.pickingMode = PickingMode.Ignore;
                Sprite sp = (i % 2 == 0) ? CloudSpriteGenerator.WispyCloud : CloudSpriteGenerator.PuffyCloud;
                el.style.backgroundImage = new StyleBackground(sp);
                float w = sp.rect.width * UnityEngine.Random.Range(0.85f, 1.25f);
                float h = sp.rect.height * (w / sp.rect.width);
                el.style.width = w;
                el.style.height = h;
                el.style.opacity = UnityEngine.Random.Range(0.6f, 0.8f);

                float startX = (ReferenceWidth / 5f) * i + UnityEngine.Random.Range(-50f, 50f);
                float startY = UnityEngine.Random.Range(20f, 160f);

                cloudsContainer.Add(el);
                cloudItems.Add(new CloudItem
                {
                    Element = el,
                    X = startX,
                    Y = startY,
                    Width = w,
                    Height = h,
                    BaseSpeed = UnityEngine.Random.Range(18f, 32f),
                    WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                    WaveAmp = UnityEngine.Random.Range(3f, 8f),
                    IsWindStreak = false,
                    IsForeground = false
                });
            }

            // 2. Capa de Nubes Medias (altitud de la nave y por debajo)
            for (int i = 0; i < 6; i++)
            {
                VisualElement el = new VisualElement();
                el.AddToClassList("cloud-element");
                el.pickingMode = PickingMode.Ignore;
                Sprite sp;
                int type = i % 3;
                if (type == 0) sp = CloudSpriteGenerator.LargeCloud;
                else if (type == 1) sp = CloudSpriteGenerator.StratusCloud;
                else sp = CloudSpriteGenerator.PuffyCloud;

                el.style.backgroundImage = new StyleBackground(sp);
                float w = sp.rect.width * UnityEngine.Random.Range(0.9f, 1.35f);
                float h = sp.rect.height * (w / sp.rect.width);
                el.style.width = w;
                el.style.height = h;
                el.style.opacity = UnityEngine.Random.Range(0.75f, 0.95f);

                float startX = (ReferenceWidth / 6f) * i + UnityEngine.Random.Range(-70f, 70f);
                float startY = UnityEngine.Random.Range(150f, 620f);

                cloudsContainer.Add(el);
                cloudItems.Add(new CloudItem
                {
                    Element = el,
                    X = startX,
                    Y = startY,
                    Width = w,
                    Height = h,
                    BaseSpeed = UnityEngine.Random.Range(45f, 75f),
                    WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                    WaveAmp = UnityEngine.Random.Range(5f, 12f),
                    IsWindStreak = false,
                    IsForeground = false
                });
            }

            // 3. Estelas de Viento en Primer Plano (sensación de velocidad atmosférica)
            if (foreWindContainer != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    VisualElement el = new VisualElement();
                    el.AddToClassList("cloud-element");
                    el.pickingMode = PickingMode.Ignore;
                    Sprite sp = CloudSpriteGenerator.WindStreak;
                    el.style.backgroundImage = new StyleBackground(sp);
                    float w = sp.rect.width * UnityEngine.Random.Range(1.0f, 1.8f);
                    float h = sp.rect.height * UnityEngine.Random.Range(1.0f, 1.5f);
                    el.style.width = w;
                    el.style.height = h;
                    el.style.opacity = UnityEngine.Random.Range(0.5f, 0.75f);

                    float startX = (ReferenceWidth / 5f) * i + UnityEngine.Random.Range(-60f, 60f);
                    float startY = UnityEngine.Random.Range(100f, 700f);

                    foreWindContainer.Add(el);
                    cloudItems.Add(new CloudItem
                    {
                        Element = el,
                        X = startX,
                        Y = startY,
                        Width = w,
                        Height = h,
                        BaseSpeed = UnityEngine.Random.Range(130f, 210f),
                        WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                        WaveAmp = UnityEngine.Random.Range(2f, 5f),
                        IsWindStreak = true,
                        IsForeground = true
                    });
                }
            }
        }

        private void AnimateEnvironment(float dt)
        {
            if (shipElement == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool isLanded = state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            bool isTraveling = state.Map != null && state.Map.Travel != null;

            float speedMult = isTraveling ? 2.6f : (isLanded ? 0.25f : 1.0f);
            float now = Time.time;

            // Actualizar nubes y corrientes de viento
            for (int i = 0; i < cloudItems.Count; i++)
            {
                CloudItem item = cloudItems[i];
                item.X -= item.BaseSpeed * speedMult * dt;
                float wave = Mathf.Sin(now * 0.9f + item.WavePhase) * item.WaveAmp;

                if (isLanded && item.IsWindStreak)
                {
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, 0f, dt * 4f);
                }
                else
                {
                    float targetOp = item.IsForeground ? 0.65f : 0.85f;
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, targetOp, dt * 4f);
                }

                if (item.X < -item.Width - 60f)
                {
                    item.X = ReferenceWidth + UnityEngine.Random.Range(30f, 160f);
                    if (item.IsWindStreak)
                        item.Y = UnityEngine.Random.Range(100f, 700f);
                    else if (item.BaseSpeed < 40f)
                        item.Y = UnityEngine.Random.Range(20f, 160f);
                    else
                        item.Y = UnityEngine.Random.Range(150f, 620f);
                }

                item.Element.style.left = item.X;
                item.Element.style.top = item.Y + wave;
            }

            // Física y flotación suave del barco volador
            float targetTop;
            float targetTilt;

            if (isLanded)
            {
                targetTop = 145f;
                targetTilt = 0f;
            }
            else
            {
                float heave = Mathf.Sin(now * 1.3f) * 6.5f;
                float pitch = Mathf.Sin(now * 0.85f) * 0.75f;

                if (isTraveling)
                {
                    float engineVibe = Mathf.Sin(now * 32f) * 1.2f;
                    targetTop = 80f + heave + engineVibe;
                    targetTilt = pitch - 1.2f; // Inclinación aerodinámica hacia adelante al navegar rápido
                }
                else
                {
                    float windBob = Mathf.Sin(now * 2.7f) * 1.8f;
                    targetTop = 80f + heave + windBob;
                    targetTilt = pitch;
                }
            }

            currentShipFloatingTop = Mathf.Lerp(currentShipFloatingTop, targetTop, dt * 8f);
            currentShipTilt = Mathf.Lerp(currentShipTilt, targetTilt, dt * 8f);

            shipElement.style.top = currentShipFloatingTop;
            shipElement.style.rotate = new Rotate(Angle.Degrees(currentShipTilt));
        }

        private void AnimateTokens(float dt)
        {
            if (!initialized || controller == null || controller.State == null
                || controller.State.IsGameOver || controller.HasPendingEvent)
            {
                return;
            }

            float now = Time.time;
            Vector2 tokenSize = TokenSize;
            float shipCenter = ShipSize.x * 0.5f;
            float deckY = CanvasToShipUi(GetDeckCanvasPosition(0)).y;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token.Crew == null || token.Crew.IsOnExpedition)
                {
                    token.Root.style.display = DisplayStyle.None;
                    continue;
                }

                token.Root.style.display = DisplayStyle.Flex;

                if (token.Pressed)
                {
                    if (token.StatusIcon != null) token.StatusIcon.text = "✊";
                    token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(now * 9f) * 8f));
                    token.Character.style.scale = new Scale(new Vector2(1.12f, 1.12f));
                    continue;
                }

                Vector2 target;
                bool isAssigned = token.Crew.AssignedRoom != null && token.Crew.AssignedRoom.IsBuilt;

                if (isAssigned)
                {
                    RoomState room = token.Crew.AssignedRoom;
                    int workerIndex = room.Workers.IndexOf(token.Crew);
                    if (workerIndex < 0)
                        workerIndex = 0;

                    Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
                    float offsetX = (workerIndex - (room.Workers.Count - 1) * 0.5f) * 24f;
                    float centerX = roomCenter.x + offsetX;
                    float centerY = roomCenter.y + RoomSize.y * 0.5f - 14f;
                    target = new Vector2(centerX - tokenSize.x * 0.5f, centerY - tokenSize.y * 0.5f);
                }
                else
                {
                    Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                    Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);
                    if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 2f)
                    {
                        token.TargetLeft = UnityEngine.Random.Range(shipCenter - 320f, shipCenter + 320f) - tokenSize.x * 0.5f;
                        token.TargetTop = deckY - tokenSize.y * 0.5f + UnityEngine.Random.Range(-6f, 6f);
                        token.NextWanderTime = now + UnityEngine.Random.Range(2.5f, 5f);
                    }

                    target = new Vector2(token.TargetLeft, token.TargetTop);
                }

                Vector2 from = new Vector2(token.CurrentLeft, token.CurrentTop);
                Vector2 next = Vector2.MoveTowards(from, target, 110f * dt);
                bool moving = (next - from).sqrMagnitude > 0.0001f;
                token.CurrentLeft = next.x;
                token.CurrentTop = next.y;

                if (moving)
                {
                    float diffX = next.x - from.x;
                    if (Mathf.Abs(diffX) > 0.01f)
                        token.FacingDirection = Mathf.Sign(diffX);

                    if (token.StatusIcon != null) token.StatusIcon.text = "";
                    float walkBob = Mathf.Sin(now * 12f) * 2.8f;
                    float walkTilt = Mathf.Sin(now * 12f) * 3.5f * token.FacingDirection;

                    token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(walkTilt));
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop + walkBob;
                }
                else
                {
                    // Personaje quieto o trabajando según su sala
                    if (isAssigned)
                    {
                        RoomType type = token.Crew.AssignedRoom.Definition.type;
                        switch (type)
                        {
                            case RoomType.Beds:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "💤";
                                    token.StatusIcon.style.top = -16f + Mathf.Sin(now * 2f + i) * 2.5f;
                                }
                                float breath = Mathf.Sin(now * 1.4f + i) * 1.0f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(5f * token.FacingDirection));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + 4f + breath;
                                break;

                            case RoomType.Kitchen:
                                float chopHop = Mathf.Abs(Mathf.Sin(now * 7f + i)) * 2.8f;
                                float chopTilt = Mathf.Sin(now * 7f + i) * 3f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🍳";
                                    token.StatusIcon.style.top = -16f - chopHop;
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(chopTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop - chopHop;
                                break;

                            case RoomType.Workshop:
                                float cycle = (now * 2.2f + i * 0.4f) % 1f;
                                float strikeBob = cycle < 0.7f ? -cycle * 3f : (cycle - 0.7f) * 8f;
                                float strikeTilt = cycle < 0.7f ? -cycle * 4.5f : (cycle - 0.7f) * 6f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🔨";
                                    token.StatusIcon.style.top = -16f + (cycle >= 0.7f ? 2f : 0f);
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(strikeTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + strikeBob;
                                break;

                            case RoomType.Helm:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🧭";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float helmSway = Mathf.Sin(now * 1.8f) * 3.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(helmSway));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Sin(now * 1.8f) * 1.2f;
                                break;

                            case RoomType.Recreation:
                                float recHop = Mathf.Max(0f, Mathf.Sin(now * 3f + i)) * 2.5f;
                                float recTilt = Mathf.Sin(now * 2.5f + i) * 3.5f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "☕";
                                    token.StatusIcon.style.top = -16f - recHop;
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(recTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop - recHop;
                                break;

                            default:
                                if (token.StatusIcon != null) token.StatusIcon.text = "";
                                float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + idleB;
                                break;
                        }
                    }
                    else
                    {
                        // En cubierta / paseando (idle)
                        if (token.StatusIcon != null) token.StatusIcon.text = "";
                        float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop + idleB;
                    }
                }
            }
        }

        #endregion

"""

text = text[:animate_start] + new_animation_methods + text[animate_end:]

with open('Assets/Scripts/UI/Phase1UIController.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Phase1UIController.cs updated with environment and character animations successfully!")
