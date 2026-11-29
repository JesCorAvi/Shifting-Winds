using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Banco narrativo bilingüe (EN/ES) de viñetas de llegada para la cinemática de expedición.
    /// Proporciona ambientación atmosférica aleatoria para cada uno de los 11 biomas/escenarios.
    /// </summary>
    public static class ExpeditionArrivalLibrary
    {
        private readonly struct ArrivalSnippet
        {
            public readonly string English;
            public readonly string Spanish;

            public ArrivalSnippet(string english, string spanish)
            {
                English = english;
                Spanish = spanish;
            }
        }

        private static readonly Dictionary<BiomeCategory, ArrivalSnippet[]> Bank = new Dictionary<BiomeCategory, ArrivalSnippet[]>
        {
            [BiomeCategory.Forest] = new[]
            {
                new ArrivalSnippet(
                    "The ropes go slack above the pines. {0} lands softly on damp needles as strange glowing spores drift across {1}.",
                    "Las cuerdas se destensan sobre los pinos. {0} aterriza sobre la hojarasca húmeda mientras esporas luminosas flotan por {1}."),
                new ArrivalSnippet(
                    "Cool resin fills the air below the airship. {0} steadies the footing and scans the mossy clearing of {1}.",
                    "Un olor a resina fresca envuelve el descenso. {0} afirma las botas en el suelo blando y otea el claro musgoso de {1}."),
                new ArrivalSnippet(
                    "Birds scatter from the treetops at the creak of the ropes. {0} leads the sweep into the quiet glades of {1}.",
                    "Varias aves alzan el vuelo al crujir las cuerdas. {0} encabeza la marcha hacia los senderos silenciosos de {1}."),
                new ArrivalSnippet(
                    "Shafts of pale light pierce the leaves. {0} signals cautiously before stepping toward the heart of {1}.",
                    "Haces de luz pálida atraviesan el follaje. {0} hace un gesto de cautela antes de adentrarse en el corazón de {1}.")
            },
            [BiomeCategory.DenseForest] = new[]
            {
                new ArrivalSnippet(
                    "Even before reaching the roots, daylight vanishes beneath the choking canopy of {1}. {0} lights a small brass lantern.",
                    "Incluso antes de tocar las raíces, la luz desaparece bajo la bóveda cerrada de {1}. {0} enciende un pequeño farol de latón."),
                new ArrivalSnippet(
                    "Thick vines snag the ropes during descent. {0} cuts free and listens to unseen things rustling in the gloom of {1}.",
                    "Lianas gruesas rozan las cuerdas durante el descenso. {0} abre paso entre la penumbra mientras algo se desliza en la espesura de {1}."),
                new ArrivalSnippet(
                    "Cold mist clings to gnarled roots across {1}. {0} keeps a hand near the belt and watches the shadows between the trunks.",
                    "Una bruma helada se pega a las raíces retorcidas de {1}. {0} mantiene la mano cerca del cinto vigilando las sombras entre los troncos."),
                new ArrivalSnippet(
                    "The air feels heavy and damp inside {1}. {0} whispers for quiet as the party steps into the tangled darkness.",
                    "El aire es espeso y húmedo en el interior de {1}. {0} pide silencio con un susurro al pisar la maleza impenetrable.")
            },
            [BiomeCategory.RuinedCity] = new[]
            {
                new ArrivalSnippet(
                    "Broken asphalt and rusted street signs greet the boots at {1}. {0} checks the leaning walls before moving in.",
                    "Asfalto quebrado y señales oxidadas reciben las botas en {1}. {0} comprueba la estabilidad de los muros antes de avanzar."),
                new ArrivalSnippet(
                    "Wind howls down the hollow avenues of {1} like a distant siren. {0} spots untouched doorways amidst the concrete rubble.",
                    "El viento aúlla por las avenidas vacías de {1} como una sirena lejana. {0} distingue umbrales intactos entre los cascotes."),
                new ArrivalSnippet(
                    "Dust rises from cracked pavement as the party touches down in {1}. {0} sweeps the skyline of shattered towers.",
                    "El polvo se levanta del pavimento agrietado al tomar tierra en {1}. {0} recorre con la vista la silueta de las torres rotas."),
                new ArrivalSnippet(
                    "Ivy climbs concrete facades all across {1}. {0} leads carefully over glass shards and collapsed steel beams.",
                    "La hiedra trepa por las fachadas de hormigón de {1}. {0} avanza con cuidado sobre cristales rotos y vigas caídas.")
            },
            [BiomeCategory.SmallTown] = new[]
            {
                new ArrivalSnippet(
                    "Tin roofs glinting in the afternoon sun mark {1}. {0} steps onto the dusty square with wary curiosity.",
                    "Techos de chapa bajo el sol de la tarde dibujan {1}. {0} pisa la plaza polvorienta con cautelosa curiosidad."),
                new ArrivalSnippet(
                    "Wooden planters and mended shutters show life persists in {1}. {0} adjusts the pack and approaches the cottages.",
                    "Jardineras de madera y postigos reparados demuestran que aún hay vida en {1}. {0} se ajusta el macuto y se acerca a las casas."),
                new ArrivalSnippet(
                    "Smells of woodsmoke and dry earth drift up to the ropes over {1}. {0} lands first and waves to any watching eyes.",
                    "Olor a leña quemada y tierra seca sube hasta las cuerdas sobre {1}. {0} toca suelo primero y alza la mano por si alguien observa."),
                new ArrivalSnippet(
                    "A quiet lane winds between patched stone houses in {1}. {0} pauses by a doorstep to listen for voices nearby.",
                    "Un sendero tranquilo serpentea entre casitas de piedra remendadas en {1}. {0} se detiene junto a un umbral escuchando el murmullo del lugar.")
            },
            [BiomeCategory.NomadSettlement] = new[]
            {
                new ArrivalSnippet(
                    "Canvas tents snap in the desert breeze across {1}. {0} drops from the line as wooden wagons creak along the canyon.",
                    "Lonas tensas restallan con la brisa en {1}. {0} desciende mientras los carromatos crujen a lo largo del cañón."),
                new ArrivalSnippet(
                    "Bright rugs and clay jars line the camp at {1}. {0} steps down cleanly and greets the bustling horizon.",
                    "Alfombras vivas y tinajas de barro bordean el campamento de {1}. {0} pisa tierra firme observando el ir y venir de los viajeros."),
                new ArrivalSnippet(
                    "Dust trails and camel bells carry across {1}. {0} shields the eyes from the glare and heads toward the main tents.",
                    "Estelas de polvo y cencerros cruzan {1}. {0} se protege los ojos del resplandor antes de encaminarse a las tiendas principales."),
                new ArrivalSnippet(
                    "Warm spice smoke drifts from cooking braziers in {1}. {0} touches down beside the caravan trail with open palms.",
                    "Humo cálido de especias asciende desde los braseros de {1}. {0} aterriza junto al sendero de la caravana con actitud serena.")
            },
            [BiomeCategory.Desert] = new[]
            {
                new ArrivalSnippet(
                    "Blinding heat shimmers off the red dunes of {1}. {0} pulls a scarf over the mouth before the sand gets everywhere.",
                    "Un calor cegador reverbera sobre las dunas rojas de {1}. {0} se cubre el rostro con un pañuelo antes de que la arena se cuele por todas partes."),
                new ArrivalSnippet(
                    "Fine grit hisses across the ridges of {1}. {0} squints toward distant shapes half-buried beneath the sun.",
                    "La arena fina silba sobre las crestas de {1}. {0} entrecierra los ojos buscando siluetas semienterradas bajo el sol implacable."),
                new ArrivalSnippet(
                    "Bootprints vanish in seconds along the shifting slopes of {1}. {0} checks the wind direction and pushes onward.",
                    "Las huellas desaparecen en segundos por las laderas cambiantes de {1}. {0} comprueba la dirección del viento y emprende la marcha."),
                new ArrivalSnippet(
                    "Dry air cracks the lips as the ropes touch {1}. {0} spots weathered metal ribs jutting from a nearby dune.",
                    "El aire seco cuartea los labios en cuanto las cuerdas tocan {1}. {0} divisa cuadernas metálicas asomando de una duna cercana.")
            },
            [BiomeCategory.Ocean] = new[]
            {
                new ArrivalSnippet(
                    "Salt spray stings the skin as the ship hovers low over {1}. {0} drops onto a wave-swept reef jutting from the blue.",
                    "El salitre golpea el rostro mientras el dirigible se cierne sobre {1}. {0} desciende sobre un saliente rocoso batido por las olas."),
                new ArrivalSnippet(
                    "Crisp sea wind whips the ropes above {1}. {0} anchors onto slick rock and watches the tide swirl below.",
                    "El viento marino azota las cuerdas sobre {1}. {0} se afianza sobre la roca húmeda observando el remolino de la marea."),
                new ArrivalSnippet(
                    "Gulls wheel high above the bright expanse of {1}. {0} scans the shoreline debris washed up against the stone.",
                    "Las gaviotas trazan círculos sobre la inmensidad azul de {1}. {0} inspecciona los restos arrastrados por la corriente."),
                new ArrivalSnippet(
                    "Turquoise swells boom against the crags of {1}. {0} times the drop carefully and gathers breath in the sea air.",
                    "Olas turquesa rompen contra los escollos de {1}. {0} calcula el descenso y respira hondo el aire limpio del mar.")
            },
            [BiomeCategory.Farm] = new[]
            {
                new ArrivalSnippet(
                    "Golden grass and silent wooden fences frame {1}. {0} follows a worn dirt path leading toward the old red barn.",
                    "Pastos dorados y cercas de madera silenciosas rodean {1}. {0} sigue un viejo camino de tierra hacia el granero rojo."),
                new ArrivalSnippet(
                    "A gentle breeze ripples across overgrown fields in {1}. {0} kneels briefly by the dry furrows to check for surviving crops.",
                    "Una brisa suave mece los campos asilvestrados de {1}. {0} se agacha junto a los surcos buscando brotes aprovechables."),
                new ArrivalSnippet(
                    "Water trickles steadily beside the stone wall of {1}. {0} leads the expedition past the shade of a towering oak.",
                    "Un riachuelo murmura junto al muro de piedra de {1}. {0} guía a la partida bajo la sombra de un roble centenario."),
                new ArrivalSnippet(
                    "Sun-bleached silos rise quietly over {1}. {0} tests the latch on an old wooden gate before stepping inside.",
                    "Los silos blanqueados por el sol se alzan en calma sobre {1}. {0} prueba el pestillo de la vieja verja antes de cruzar.")
            },
            [BiomeCategory.ThemePark] = new[]
            {
                new ArrivalSnippet(
                    "Cold rain drizzles down chipped paint and rusted steel in {1}. {0} steps past a frozen carousel horse staring into the mist.",
                    "Una lluvia fría resbala por la pintura desconchada y el acero oxidado de {1}. {0} pasa junto a un caballo de tiovivo detenido en el tiempo."),
                new ArrivalSnippet(
                    "Creaking iron scaffolds sway faintly overhead in {1}. {0} walks beneath faded carnival banners toward the old booths.",
                    "Andamios de hierro chirrían suavemente sobre {1}. {0} avanza bajo banderines descoloridos hacia las viejas casetas."),
                new ArrivalSnippet(
                    "An eerie silence hangs over {1} where music once echoed. {0} spots warped tracks winding through tall weeds.",
                    "Un silencio inquietante flota sobre {1} donde antes sonaba música. {0} distingue raíles retorcidos entre la mala hierba."),
                new ArrivalSnippet(
                    "Raindrops patter onto tin awnings across {1}. {0} clears a path between toppled prize stalls and shattered bulbs.",
                    "La lluvia tamborilea sobre los toldos metálicos de {1}. {0} se abre paso entre puestos volcados y bombillas rotas.")
            },
            [BiomeCategory.AbandonedChurch] = new[]
            {
                new ArrivalSnippet(
                    "Crows burst from the cracked bell tower as the party reaches {1}. {0} pauses along the winding dirt path in solemn quiet.",
                    "Varios cuervos alzan el vuelo desde el campanario agrietado al llegar a {1}. {0} se detiene un instante en el sendero con gesto solemne."),
                new ArrivalSnippet(
                    "Grey clouds press low over the silent hilltop of {1}. {0} approaches the arched wooden doors beneath the weathered spire.",
                    "Nubes grises cubren la colina silenciosa de {1}. {0} se acerca a las puertas arqueadas bajo la aguja desgastada del templo."),
                new ArrivalSnippet(
                    "Wind whispers through shattered lancet windows in {1}. {0} steps respectfully across the threshold of the old nave.",
                    "El viento susurra a través de los ventanales rotos de {1}. {0} cruza con respeto el umbral de la antigua nave."),
                new ArrivalSnippet(
                    "Dry grass rustles over forgotten stones outside {1}. {0} keeps a quiet voice while scouting the ruined sanctuary.",
                    "La hierba seca roza las losas olvidadas alrededor de {1}. {0} baja la voz mientras inspecciona el santuario en ruinas.")
            },
            [BiomeCategory.Bunker] = new[]
            {
                new ArrivalSnippet(
                    "Among tangled grass near {1}, a heavy crimson valve glints beneath layers of rust and mud. {0} kneels to scrape the seal clean.",
                    "Entre la maleza de {1}, una pesada válvula carmesí brilla bajo el barro y el óxido. {0} se arrodilla para limpiar la escotilla."),
                new ArrivalSnippet(
                    "Hollow echoes answer when {0} knocks on the sunken steel hatch discovered near {1}. Cold stale air seeps from below.",
                    "Un eco hueco responde cuando {0} golpea la compuerta de acero semienterrada cerca de {1}. Aire frío y estancado escapa del interior."),
                new ArrivalSnippet(
                    "Concrete edges jut cleanly out of the turf at {1}. {0} wedges a pry-bar beneath the red wheel and braces for what lies inside.",
                    "Bordes de hormigón asoman entre la tierra removida de {1}. {0} encaja una palanca bajo la rueda roja preparándose para abrirla."),
                new ArrivalSnippet(
                    "Scratch marks around the buried vault door near {1} tell an old story. {0} breathes steadily and grips the rusted iron spokes.",
                    "Marcas de arañazos alrededor de la escotilla enterrada en {1} cuentan una vieja historia. {0} toma aire y sujeta los radios de hierro.")
            }
        };

        /// <summary>
        /// Devuelve un texto narrativo de llegada bilingüe adaptado al bioma o evento (ej. Búnker),
        /// al nombre del nodo y al nombre del expedicionario líder.
        /// </summary>
        public static string GetArrivalText(
            BiomeCategory biome,
            EventDefinition evt,
            MapNodeDefinition node,
            IReadOnlyList<CrewMember> party)
        {
            BiomeCategory key = biome;
            if (evt != null && !string.IsNullOrEmpty(evt.eventId) && evt.eventId.Contains("bunker"))
                key = BiomeCategory.Bunker;
            else if (key == BiomeCategory.CentralHub)
                key = BiomeCategory.Bunker;

            if (!Bank.TryGetValue(key, out ArrivalSnippet[] options) || options == null || options.Length == 0)
                options = Bank[BiomeCategory.Forest];

            ArrivalSnippet snippet = options[Random.Range(0, options.Length)];
            string template = Localization.CurrentLanguage == GameLanguage.Spanish
                ? snippet.Spanish
                : snippet.English;

            string leadName = string.Empty;
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                {
                    if (party[i] != null && party[i].IsAlive)
                    {
                        leadName = party[i].FirstName;
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(leadName))
                leadName = Localization.CurrentLanguage == GameLanguage.Spanish ? "El grupo" : "The party";

            string nodeName = node != null ? Localization.MapNodeName(node) : Localization.T("ui.exp_cinematic.unknown_place");
            if (string.IsNullOrEmpty(nodeName))
                nodeName = Localization.CurrentLanguage == GameLanguage.Spanish ? "la zona" : "the site";

            return string.Format(template, leadName, nodeName);
        }
    }
}
