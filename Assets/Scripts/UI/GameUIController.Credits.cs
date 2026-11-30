using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private struct CreditAudioEntry
        {
            public string Author;
            public (string Id, string EsDesc, string EnDesc, string Url)[] Sounds;
        }

        private VisualElement creditsOverlay;
        private Label creditsEyebrow;
        private Label creditsTitle;
        private VisualElement creditsViewport;
        private VisualElement creditsScrollTrack;
        private Button creditsPauseBtn;
        private Button creditsSpeedBtn;
        private Button creditsBackBtn;

        private Button menuBtnCredits;
        private Label menuBtnCreditsText;
        private Label menuBtnCreditsSub;

        private float creditsScrollY;
        private float creditsSpeedMultiplier = 1f;
        private bool creditsPaused;
        private bool creditsWheelRegistered;

        private static readonly CreditAudioEntry[] AudioCreditsData = new[]
        {
            new CreditAudioEntry { Author = "_bliind", Sounds = new[] { ("524589", "Habitación rota - electricidad", "Broken room - electricity", "https://freesound.org/people/_bliind/sounds/524589/") } },
            new CreditAudioEntry { Author = "AlexCoover", Sounds = new[] { ("709597", "Impacto de arpón", "Harpoon hit", "https://freesound.org/people/AlexCoover/sounds/709597/") } },
            new CreditAudioEntry { Author = "AlfredHitch", Sounds = new[] { ("704895", "Alerta", "Alert", "https://freesound.org/people/AlfredHitch/sounds/704895/") } },
            new CreditAudioEntry { Author = "antoineopeng", Sounds = new[] { ("447319", "Bicho", "Bug", "https://freesound.org/people/antoineopeng/sounds/447319/") } },
            new CreditAudioEntry { Author = "bolkmar", Sounds = new[] { ("503474", "Agua fregadero", "Sink water", "https://freesound.org/people/bolkmar/sounds/503474/") } },
            new CreditAudioEntry { Author = "bruno.auzet", Sounds = new[] { ("661642", "Cárcel - abrir", "Prison - open", "https://freesound.org/people/bruno.auzet/sounds/661642/"), ("528079", "Habitación rota - fuego", "Broken room - fire", "https://freesound.org/people/bruno.auzet/sounds/528079/") } },
            new CreditAudioEntry { Author = "CheatinSloth", Sounds = new[] { ("738784", "Aterrizaje de la nave", "Ship landing", "https://freesound.org/people/CheatinSloth/sounds/738784/") } },
            new CreditAudioEntry { Author = "craigsmith", Sounds = new[] { ("675716", "Viento tenebroso", "Eerie wind", "https://freesound.org/people/craigsmith/sounds/675716/"), ("481145", "Cambiar los vientos", "Changing winds", "https://freesound.org/people/craigsmith/sounds/481145/") } },
            new CreditAudioEntry { Author = "crashoverride6", Sounds = new[] { ("146932", "Sonido de viento", "Wind sound", "https://freesound.org/people/crashoverride6/sounds/146932/") } },
            new CreditAudioEntry { Author = "DARTEKZ_GAMEZ", Sounds = new[] { ("719560", "Sonido de viento / Impacto de arpón", "Wind sound / Harpoon hit", "https://freesound.org/people/DARTEKZ_GAMEZ/sounds/719560/") } },
            new CreditAudioEntry { Author = "dashelpetranek", Sounds = new[] { ("587097", "Habitación rota - agua", "Broken room - water", "https://freesound.org/people/dashelpetranek/sounds/587097/") } },
            new CreditAudioEntry { Author = "DBlover", Sounds = new[] { ("478667", "Crujido de velero de madera", "Creaking wooden sailboat", "https://freesound.org/people/DBlover/sounds/478667/") } },
            new CreditAudioEntry { Author = "Deganoth", Sounds = new[] { ("165911", "Habitación rota", "Broken room", "https://freesound.org/people/Deganoth/sounds/165911/") } },
            new CreditAudioEntry { Author = "emptysound", Sounds = new[] { ("205979", "Curiosos", "Curious", "https://freesound.org/people/emptysound/sounds/205979/") } },
            new CreditAudioEntry { Author = "endritprenku", Sounds = new[] { ("613498", "Cárcel - cerrar", "Prison - close", "https://freesound.org/people/endritprenku/sounds/613498/") } },
            new CreditAudioEntry { Author = "FairhavenCollection", Sounds = new[] { ("767073", "Grain Raiser", "Grain Raiser", "https://freesound.org/people/FairhavenCollection/sounds/767073/") } },
            new CreditAudioEntry { Author = "felix.blume", Sounds = new[] { ("162350", "Bocina de barco", "Ship horn", "https://freesound.org/people/felix.blume/sounds/162350/") } },
            new CreditAudioEntry { Author = "florianreichelt", Sounds = new[] { ("683096", "Sonido de viento", "Wind sound", "https://freesound.org/people/florianreichelt/sounds/683096/") } },
            new CreditAudioEntry { Author = "freemaster2", Sounds = new[] { ("348974", "Cadenas", "Chains", "https://freesound.org/people/freemaster2/sounds/348974/") } },
            new CreditAudioEntry { Author = "funkysandwich", Sounds = new[] { ("871035", "Recarga de arpón", "Harpoon reload", "https://freesound.org/people/funkysandwich/sounds/871035/") } },
            new CreditAudioEntry { Author = "hackerb9", Sounds = new[] { ("555246", "Sonido de viento", "Wind sound", "https://freesound.org/people/hackerb9/sounds/555246/") } },
            new CreditAudioEntry { Author = "haulaway", Sounds = new[] { ("733333", "Ganar dinero", "Earning money", "https://freesound.org/people/haulaway/sounds/733333/") } },
            new CreditAudioEntry { Author = "Heigh-hoo", Sounds = new[] { ("59434", "Alerta", "Alert", "https://freesound.org/people/Heigh-hoo/sounds/59434/") } },
            new CreditAudioEntry { Author = "HenKonen", Sounds = new[] { ("682137", "Pelea de tripulación", "Crew fight", "https://freesound.org/people/HenKonen/sounds/682137/") } },
            new CreditAudioEntry { Author = "imuchi", Sounds = new[] { ("647318", "Timón", "Helm", "https://freesound.org/people/imuchi/sounds/647318/") } },
            new CreditAudioEntry { Author = "jackstraton", Sounds = new[] { ("760241", "Sonido de viento", "Wind sound", "https://freesound.org/people/jackstraton/sounds/760241/") } },
            new CreditAudioEntry { Author = "Jarryd28", Sounds = new[] { ("655899", "Gimnasio", "Gym", "https://freesound.org/people/Jarryd28/sounds/655899/") } },
            new CreditAudioEntry { Author = "jergonda", Sounds = new[] { ("254735", "Sonidos de cuerda", "Rope sounds", "https://freesound.org/people/jergonda/sounds/254735/") } },
            new CreditAudioEntry { Author = "kermite607", Sounds = new[] { ("362623", "UI - sello", "UI - stamp", "https://freesound.org/people/kermite607/sounds/362623/") } },
            new CreditAudioEntry { Author = "KikeVilaplana", Sounds = new[] { ("511402", "Biblioteca", "Library", "https://freesound.org/people/KikeVilaplana/sounds/511402/") } },
            new CreditAudioEntry { Author = "kirmm", Sounds = new[] { ("392180", "Cambiar los vientos", "Changing winds", "https://freesound.org/people/kirmm/sounds/392180/") } },
            new CreditAudioEntry { Author = "kyles", Sounds = new[] { ("453984", "Almacenaje", "Storage", "https://freesound.org/people/kyles/sounds/453984/"), ("637910", "Aterrizaje de la nave", "Ship landing", "https://freesound.org/people/kyles/sounds/637910/"), ("635537", "Habitación rota - fuego", "Broken room - fire", "https://freesound.org/people/kyles/sounds/635537/") } },
            new CreditAudioEntry { Author = "L.i.Z.e.L.l.E_+", Sounds = new[] { ("707864", "Construir habitaciones", "Building rooms", "https://freesound.org/people/L.i.Z.e.L.l.E_+/sounds/707864/") } },
            new CreditAudioEntry { Author = "ldezem", Sounds = new[] { ("386245", "Reparaciones", "Repairs", "https://freesound.org/people/ldezem/sounds/386245/"), ("386276", "Reparaciones / Lugares de la nave", "Repairs / Ship rooms", "https://freesound.org/people/ldezem/sounds/386276/"), ("386174", "Disparo de arpón", "Harpoon shoot", "https://freesound.org/people/ldezem/sounds/386174/") } },
            new CreditAudioEntry { Author = "leonelmail", Sounds = new[] { ("427850", "Pelea de tripulación", "Crew fight", "https://freesound.org/people/leonelmail/sounds/427850/") } },
            new CreditAudioEntry { Author = "Logicogonist", Sounds = new[] { ("807976", "Despegue de la nave", "Ship takeoff", "https://freesound.org/people/Logicogonist/sounds/807976/") } },
            new CreditAudioEntry { Author = "LozKaye", Sounds = new[] { ("94024", "Campana", "Bell", "https://freesound.org/people/LozKaye/sounds/94024/") } },
            new CreditAudioEntry { Author = "LukaCafuka", Sounds = new[] { ("753358", "Alerta", "Alert", "https://freesound.org/people/LukaCafuka/sounds/753358/") } },
            new CreditAudioEntry { Author = "martian", Sounds = new[] { ("503820", "Alerta", "Alert", "https://freesound.org/people/martian/sounds/503820/") } },
            new CreditAudioEntry { Author = "Mihacappy", Sounds = new[] { ("814249", "UI - sello", "UI - stamp", "https://freesound.org/people/Mihacappy/sounds/814249/") } },
            new CreditAudioEntry { Author = "mil0001", Sounds = new[] { ("241190", "Hélice", "Propeller", "https://freesound.org/people/mil0001/sounds/241190/") } },
            new CreditAudioEntry { Author = "mrmccormack", Sounds = new[] { ("182359", "Habitación rota - vapor", "Broken room - steam", "https://freesound.org/people/mrmccormack/sounds/182359/") } },
            new CreditAudioEntry { Author = "msavioti", Sounds = new[] { ("558254", "Aterrizaje de la nave", "Ship landing", "https://freesound.org/people/msavioti/sounds/558254/") } },
            new CreditAudioEntry { Author = "noisesounds", Sounds = new[] { ("333449", "Habitación rota - vapor", "Broken room - steam", "https://freesound.org/people/noisesounds/sounds/333449/") } },
            new CreditAudioEntry { Author = "Nox_Sound", Sounds = new[] { ("560510", "Aterrizaje de la nave", "Ship landing", "https://freesound.org/people/Nox_Sound/sounds/560510/") } },
            new CreditAudioEntry { Author = "olevevle", Sounds = new[] { ("209464", "Cartografía", "Cartography", "https://freesound.org/people/olevevle/sounds/209464/") } },
            new CreditAudioEntry { Author = "radiojaja", Sounds = new[] { ("527744", "Pelea de tripulación", "Crew fight", "https://freesound.org/people/radiojaja/sounds/527744/") } },
            new CreditAudioEntry { Author = "RavenWolfProds", Sounds = new[] { ("503663", "UI - pergamino", "UI - parchment", "https://freesound.org/people/RavenWolfProds/sounds/503663/") } },
            new CreditAudioEntry { Author = "Rickplayer", Sounds = new[] { ("575934", "Sonidos de cuerda", "Rope sounds", "https://freesound.org/people/Rickplayer/sounds/575934/") } },
            new CreditAudioEntry { Author = "Rooms_Boxes", Sounds = new[] { ("424169", "Ancla", "Anchor", "https://freesound.org/people/Rooms_Boxes/sounds/424169/") } },
            new CreditAudioEntry { Author = "Sadiquecat", Sounds = new[] { ("706457", "UI - reloj", "UI - clock", "https://freesound.org/people/Sadiquecat/sounds/706457/") } },
            new CreditAudioEntry { Author = "sevenbsb", Sounds = new[] { ("349398", "Reparaciones / Lugares de la nave", "Repairs / Ship rooms", "https://freesound.org/people/sevenbsb/sounds/349398/") } },
            new CreditAudioEntry { Author = "SketchComPod", Sounds = new[] { ("256770", "Pelea de tripulación", "Crew fight", "https://freesound.org/people/SketchComPod/sounds/256770/") } },
            new CreditAudioEntry { Author = "sophiehall3535", Sounds = new[] { ("245934", "Hélice", "Propeller", "https://freesound.org/people/sophiehall3535/sounds/245934/"), ("245932", "Hélice", "Propeller", "https://freesound.org/people/sophiehall3535/sounds/245932/") } },
            new CreditAudioEntry { Author = "ssierra1202", Sounds = new[] { ("391946", "Sonidos de cuerda", "Rope sounds", "https://freesound.org/people/ssierra1202/sounds/391946/") } },
            new CreditAudioEntry { Author = "stevielematt", Sounds = new[] { ("760036", "Camas", "Beds", "https://freesound.org/people/stevielematt/sounds/760036/") } },
            new CreditAudioEntry { Author = "SuperPhat", Sounds = new[] { ("404562", "Disparo de arpón", "Harpoon shoot", "https://freesound.org/people/SuperPhat/sounds/404562/") } },
            new CreditAudioEntry { Author = "tom_woysky", Sounds = new[] { ("232495", "Farm", "Farm", "https://freesound.org/people/tom_woysky/sounds/232495/") } },
            new CreditAudioEntry { Author = "TRP", Sounds = new[] { ("572419", "Despegue de la nave", "Ship takeoff", "https://freesound.org/people/TRP/sounds/572419/") } },
            new CreditAudioEntry { Author = "ValentinPetiteau", Sounds = new[] { ("624488", "Aterrizaje de la nave", "Ship landing", "https://freesound.org/people/ValentinPetiteau/sounds/624488/") } },
            new CreditAudioEntry { Author = "weaveofkev", Sounds = new[] { ("396240", "Habitación rota - electricidad", "Broken room - electricity", "https://freesound.org/people/weaveofkev/sounds/396240/") } },
            new CreditAudioEntry { Author = "Wigglesworth", Sounds = new[] { ("852785", "Pelea de tripulación", "Crew fight", "https://freesound.org/people/Wigglesworth/sounds/852785/") } }
        };

        private void OpenCreditsOverlay()
        {
            if (creditsOverlay == null)
                return;

            creditsPaused = false;
            creditsSpeedMultiplier = 1f;
            UpdateCreditsPauseButtonLabel();
            if (creditsSpeedBtn != null)
                creditsSpeedBtn.text = "1x";

            BuildCreditsContent();
            mainMenuOverlay?.AddToClassList("hidden");
            Show(creditsOverlay);
            targetElevation = 1f;
            targetPanOffset = new Vector2(215f, 15f);

            float vpHeight = creditsViewport != null && creditsViewport.resolvedStyle.height > 40f
                ? creditsViewport.resolvedStyle.height
                : 520f;
            creditsScrollY = vpHeight;
            if (creditsScrollTrack != null)
                creditsScrollTrack.style.top = creditsScrollY;

            if (!creditsWheelRegistered && creditsViewport != null)
            {
                creditsWheelRegistered = true;
                creditsViewport.RegisterCallback<WheelEvent>(evt =>
                {
                    creditsScrollY -= evt.delta.y * 28f;
                    evt.StopPropagation();
                });
            }
        }

        private void CloseCreditsOverlay()
        {
            Hide(creditsOverlay);
            if (isMainMenuActive)
            {
                targetElevation = 0f;
                targetPanOffset = new Vector2(170f, 15f);
                mainMenuOverlay?.RemoveFromClassList("hidden");
            }
        }

        private void ToggleCreditsPause()
        {
            creditsPaused = !creditsPaused;
            UpdateCreditsPauseButtonLabel();
        }

        private void UpdateCreditsPauseButtonLabel()
        {
            if (creditsPauseBtn == null)
                return;

            bool isEs = Localization.CurrentLanguage == GameLanguage.Spanish;
            if (creditsPaused)
                creditsPauseBtn.text = isEs ? "REANUDAR" : "RESUME";
            else
                creditsPauseBtn.text = isEs ? "PAUSAR" : "PAUSE";
        }

        private void ToggleCreditsSpeed()
        {
            creditsSpeedMultiplier = creditsSpeedMultiplier < 1.5f ? 2.5f : 1f;
            if (creditsSpeedBtn != null)
                creditsSpeedBtn.text = creditsSpeedMultiplier > 1.5f ? "2.5x" : "1x";
        }

        private void UpdateCreditsRoll(float unscaledDt)
        {
            if (creditsOverlay == null || !IsOpen(creditsOverlay) || creditsScrollTrack == null || creditsViewport == null)
                return;

            if (creditsPaused)
                return;

            float vpHeight = creditsViewport.resolvedStyle.height > 40f ? creditsViewport.resolvedStyle.height : 520f;
            float trackHeight = creditsScrollTrack.resolvedStyle.height > 40f ? creditsScrollTrack.resolvedStyle.height : 2400f;

            creditsScrollY -= 46f * creditsSpeedMultiplier * unscaledDt;
            if (creditsScrollY < -trackHeight - 40f)
                creditsScrollY = vpHeight;

            creditsScrollTrack.style.top = creditsScrollY;
        }

        private void BuildCreditsContent()
        {
            if (creditsScrollTrack == null)
                return;

            creditsScrollTrack.Clear();
            bool isEs = Localization.CurrentLanguage == GameLanguage.Spanish;

            if (creditsTitle != null) creditsTitle.text = Localization.T("credits.title");
            if (creditsBackBtn != null) creditsBackBtn.text = Localization.T("credits.back");

            AddCreditsSectionTitle(isEs ? "EQUIPO DE DESARROLLO" : "DEVELOPMENT TEAM");

            AddTeamCard(isEs ? "ARTISTAS" : "ARTISTS", ("Mar Montilla", "@imaginegnomos"), ("Nico Izquierdo", "@niklasdouglas"));
            AddTeamCard(isEs ? "DISEÑADORES" : "DESIGNERS", ("Daniel Blancas Jiménez", "@Dani"), ("Miguel Gallardo Cota", "@Jusm8"));
            AddTeamCard(isEs ? "PROGRAMADOR" : "PROGRAMMER", ("Jesús Cordero Ávila", "@JesCorAvi"));
            AddTeamCard(isEs ? "PRODUCCIÓN Y SONIDO" : "PRODUCTION & SOUND", ("Antonio Luis Macías", "@MaziuDevIt"));

            AddCreditsSectionTitle(isEs ? "CRÉDITOS DE AUDIO" : "AUDIO CREDITS");

            Label sourceNote = new Label(isEs ? "Efectos y ambiente vía Freesound.org" : "Sound effects & ambience via Freesound.org");
            sourceNote.AddToClassList("credits-audio-source-note");
            creditsScrollTrack.Add(sourceNote);

            VisualElement audioGrid = new VisualElement();
            audioGrid.AddToClassList("credits-audio-grid");
            for (int i = 0; i < AudioCreditsData.Length; i++)
            {
                CreditAudioEntry entry = AudioCreditsData[i];
                VisualElement card = new VisualElement();
                card.AddToClassList("credits-audio-card");

                Label authorLbl = new Label(entry.Author);
                authorLbl.AddToClassList("credits-audio-author");
                card.Add(authorLbl);

                for (int s = 0; s < entry.Sounds.Length; s++)
                {
                    var snd = entry.Sounds[s];
                    string desc = isEs ? snd.EsDesc : snd.EnDesc;
                    Label sndLbl = new Label($"#{snd.Id} · {desc}");
                    sndLbl.AddToClassList("credits-audio-line");
                    card.Add(sndLbl);

                    string url = snd.Url;
                    Label urlLbl = new Label(url);
                    urlLbl.AddToClassList("credits-audio-url");
                    urlLbl.RegisterCallback<ClickEvent>(_ => Application.OpenURL(url));
                    card.Add(urlLbl);
                }

                audioGrid.Add(card);
            }
            creditsScrollTrack.Add(audioGrid);

            Label thanks = new Label(isEs ? "¡Gracias por surcar los cielos!" : "Thank you for sailing the skies!");
            thanks.AddToClassList("credits-footer-thanks");
            creditsScrollTrack.Add(thanks);
        }

        private void AddCreditsSectionTitle(string text)
        {
            Label lbl = new Label(text);
            lbl.AddToClassList("credits-section-title");
            creditsScrollTrack.Add(lbl);
        }

        private void AddTeamCard(string roleTitle, params (string Name, string Handle)[] members)
        {
            VisualElement card = new VisualElement();
            card.AddToClassList("credits-team-card");

            Label roleLbl = new Label(roleTitle);
            roleLbl.AddToClassList("credits-role-title");
            card.Add(roleLbl);

            for (int i = 0; i < members.Length; i++)
            {
                Label nameLbl = new Label(members[i].Name);
                nameLbl.AddToClassList("credits-person-name");
                card.Add(nameLbl);

                Label handleLbl = new Label(members[i].Handle);
                handleLbl.AddToClassList("credits-person-handle");
                card.Add(handleLbl);
            }

            creditsScrollTrack.Add(card);
        }
    }
}
