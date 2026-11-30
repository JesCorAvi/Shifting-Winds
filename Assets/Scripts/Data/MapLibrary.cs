using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Catálogo predeterminado de Biomas, Nodos y Patrones de Viento.
    /// Diseñado a partir de los bocetos originales: 10 biomas, 19 nodos
    /// simétricos alrededor del Pueblo Central y 4 patrones de corrientes.
    /// Si los assets no existen en Assets/Data/, el juego usa estas definiciones.
    /// </summary>
    public static class MapLibrary
    {
        // -------------------------------------------------------------
        // BIOMAS
        // -------------------------------------------------------------
        public static List<BiomeDefinition> CreateDefaultBiomes()
        {
            List<BiomeDefinition> list = new List<BiomeDefinition>();

            list.Add(CreateBiome("hub", "Pueblo Central", BiomeCategory.CentralHub,
                "El refugio seguro de la tripulación. Sin botín restante, ideal para fondear.",
                new Color(0.28f, 0.42f, 0.45f, 1f), new Color(0.15f, 0.22f, 0.25f, 1f),
                food: 0, materials: 0, charges: 0, replenish: 0, expeditionTurns: 1, danger: 0f,
                trait: TraitId.Extrovertido));

            list.Add(CreateBiome("forest", "Bosque", BiomeCategory.Forest,
                "Árboles de madera resistente y fauna menor. Recursos básicos equilibrados.",
                new Color(0.22f, 0.45f, 0.28f, 1f), new Color(0.12f, 0.28f, 0.16f, 1f),
                food: 6, materials: 6, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.35f,
                trait: TraitId.Naturalista));

            list.Add(CreateBiome("dense_forest", "Bosque Denso", BiomeCategory.DenseForest,
                "Vegetación salvaje y densa niebla. Abundante alimento silvestre pero riesgo elevado.",
                new Color(0.14f, 0.35f, 0.20f, 1f), new Color(0.08f, 0.20f, 0.12f, 1f),
                food: 11, materials: 4, charges: 1, replenish: 0, expeditionTurns: 2, danger: 0.55f,
                trait: TraitId.Naturalista));

            list.Add(CreateBiome("ruined_city", "Ciudad Abandonada", BiomeCategory.RuinedCity,
                "Rascacielos derruidos y autopistas colapsadas. El mayor yacimiento de materiales y chatarra.",
                new Color(0.40f, 0.38f, 0.42f, 1f), new Color(0.22f, 0.20f, 0.24f, 1f),
                food: 2, materials: 14, charges: 1, replenish: 0, expeditionTurns: 2, danger: 0.70f,
                trait: TraitId.Manitas));

            list.Add(CreateBiome("small_town", "Pueblo Pequeño", BiomeCategory.SmallTown,
                "Casas bajas enterradas en polvo. Puede haber provisiones y supervivientes.",
                new Color(0.48f, 0.40f, 0.32f, 1f), new Color(0.28f, 0.22f, 0.18f, 1f),
                food: 7, materials: 7, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.40f,
                trait: TraitId.Extrovertido));

            list.Add(CreateBiome("nomad_settlement", "Asentamiento Nómada", BiomeCategory.NomadSettlement,
                "Tiendas y convoyes improvisados. Gran lugar para trueques y reclutamiento.",
                new Color(0.52f, 0.44f, 0.28f, 1f), new Color(0.30f, 0.24f, 0.14f, 1f),
                food: 8, materials: 5, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.30f,
                trait: TraitId.Optimista));

            list.Add(CreateBiome("desert", "Desierto", BiomeCategory.Desert,
                "Dunas eternas azotadas por tormentas de arena. Sin comida, pero con restos de naves caídas.",
                new Color(0.58f, 0.46f, 0.25f, 1f), new Color(0.36f, 0.28f, 0.12f, 1f),
                food: 0, materials: 9, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.65f,
                trait: TraitId.Gymrat));

            list.Add(CreateBiome("ocean", "Océano", BiomeCategory.Ocean,
                "Aguas profundas e inhóspitas. Corrientes de viento muy rápidas pero sin botín terrestre.",
                new Color(0.20f, 0.36f, 0.55f, 1f), new Color(0.10f, 0.20f, 0.35f, 1f),
                food: 1, materials: 1, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.45f,
                trait: TraitId.Manitas));

            list.Add(CreateBiome("farm", "Granja", BiomeCategory.Farm,
                "Antiguos silos y campos secos que aún conservan semillas y grano conservado.",
                new Color(0.50f, 0.48f, 0.22f, 1f), new Color(0.28f, 0.26f, 0.10f, 1f),
                food: 14, materials: 2, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.25f,
                trait: TraitId.Naturalista));

            list.Add(CreateBiome("theme_park", "Parque de Atracciones", BiomeCategory.ThemePark,
                "Atracciones oxidadas y norias colapsadas. Un lugar surrealista que eleva la moral o despierta nostalgia.",
                new Color(0.48f, 0.25f, 0.42f, 1f), new Color(0.28f, 0.12f, 0.24f, 1f),
                food: 4, materials: 8, charges: 1, replenish: 0, expeditionTurns: 2, danger: 0.50f,
                trait: TraitId.Optimista));

            list.Add(CreateBiome("church", "Iglesia Abandonada", BiomeCategory.AbandonedChurch,
                "Templo en ruinas con vidrieras rotas. Atmósfera solemne que disipa el trauma.",
                new Color(0.38f, 0.34f, 0.46f, 1f), new Color(0.20f, 0.18f, 0.28f, 1f),
                food: 1, materials: 5, charges: 1, replenish: 0, expeditionTurns: 1, danger: 0.30f,
                trait: TraitId.Optimista));

            return list;
        }

        private static BiomeDefinition CreateBiome(
            string id, string name, BiomeCategory cat, string desc,
            Color ambient, Color ground,
            int food, int materials, int charges, int replenish, int expeditionTurns, float danger,
            TraitId trait)
        {
            BiomeDefinition b = ScriptableObject.CreateInstance<BiomeDefinition>();
            b.name = id;
            b.biomeId = id;
            b.displayName = name;
            b.category = cat;
            b.description = desc;
            b.ambientColor = ambient;
            b.groundColor = ground;
            b.defaultFood = food;
            b.defaultMaterials = materials;
            b.defaultLootCharges = charges;
            b.replenishTurns = replenish;
            b.defaultExpeditionTurns = expeditionTurns;
            b.dangerChance = danger;
            b.favoredTrait = trait;
            return b;
        }

        // -------------------------------------------------------------
        // NODOS (19 nodos según la cuadrícula de los bocetos)
        // -------------------------------------------------------------
        public static List<MapNodeDefinition> CreateDefaultNodes(List<BiomeDefinition> biomes = null)
        {
            Dictionary<string, BiomeDefinition> biomeMap = new Dictionary<string, BiomeDefinition>();
            if (biomes == null || biomes.Count == 0)
                biomes = CreateDefaultBiomes();

            foreach (BiomeDefinition b in biomes)
            {
                if (b != null && !biomeMap.ContainsKey(b.biomeId))
                    biomeMap[b.biomeId] = b;
            }

            BiomeDefinition Get(string id) => biomeMap.TryGetValue(id, out BiomeDefinition b) ? b : null;

            List<MapNodeDefinition> nodes = new List<MapNodeDefinition>();

            // 0: Centro
            nodes.Add(Node("pueblo_central", "Pueblo Central", "Punto de partida de la nave. Sin botín.",
                new Vector2(0f, 0f), Get("hub")));

            // Fila Superior (1, 2, 3)
            nodes.Add(Node("granja_norte", "Granjas del Valle", "Antiguos silos de grano bajo el viento norte.",
                new Vector2(-120f, 210f), Get("farm")));
            nodes.Add(Node("ciudad_alta", "Metrópolis Alta", "Rascacielos cubiertos de nubes repletos de acero.",
                new Vector2(0f, 230f), Get("ruined_city")));
            nodes.Add(Node("iglesia_cumbres", "Capilla de las Alturas", "Monasterio solitario entre las rocas.",
                new Vector2(120f, 210f), Get("church")));

            // Fila Inferior (4, 5, 6)
            nodes.Add(Node("desierto_sur", "Dunas Rojas", "Mares de arena calcinada.",
                new Vector2(-120f, -210f), Get("desert")));
            nodes.Add(Node("oceano_vacio", "Golfo Silencioso", "Aguas oscuras con corrientes tempestuosas.",
                new Vector2(0f, -230f), Get("ocean")));
            nodes.Add(Node("parque_olvidado", "Parque del Olvido", "Noria abandonada y carruseles descoloridos.",
                new Vector2(120f, -210f), Get("theme_park")));

            // Flanco Izquierdo Interior (7, 8, 9)
            nodes.Add(Node("bosque_alto_o", "Bosque de Pinos", "Pinares fríos azotados por el viento.",
                new Vector2(-140f, 100f), Get("forest")));
            nodes.Add(Node("asentamiento_o", "Campamento Libre", "Comerciantes y nómadas del oeste.",
                new Vector2(-160f, 0f), Get("nomad_settlement")));
            nodes.Add(Node("bosque_denso_o", "Selva Umbría", "Espesura densa llena de bayas y caza.",
                new Vector2(-140f, -100f), Get("dense_forest")));

            // Flanco Izquierdo Exterior (10, 11, 12)
            nodes.Add(Node("ciudad_baja_o", "Distrito Industrial Oeste", "Fundiciones de metal abandonadas.",
                new Vector2(-290f, 110f), Get("ruined_city")));
            nodes.Add(Node("pueblo_viejo_o", "Poblado del Vado", "Aldea rural con casas de piedra.",
                new Vector2(-310f, 0f), Get("small_town")));
            nodes.Add(Node("desierto_borde_o", "Tierras Agrietadas", "Tierra yerma salpicada de huesos y chatarra.",
                new Vector2(-290f, -110f), Get("desert")));

            // Flanco Derecho Interior (13, 14, 15)
            nodes.Add(Node("granja_este", "Campos Dorados", "Huertos secos con raíces comestibles.",
                new Vector2(140f, 100f), Get("farm")));
            nodes.Add(Node("pueblo_este", "Aldea del Risco", "Comunidad de supervivientes amistosos.",
                new Vector2(160f, 0f), Get("small_town")));
            nodes.Add(Node("bosque_este", "Arboleda Brumosa", "Bosque espeso con senderos marcados.",
                new Vector2(140f, -100f), Get("forest")));

            // Flanco Derecho Exterior (16, 17, 18)
            nodes.Add(Node("asentamiento_este", "Caravana Oriental", "Puesto comercial de chatarra y telas.",
                new Vector2(290f, 110f), Get("nomad_settlement")));
            nodes.Add(Node("bosque_denso_este", "Frontera Salvaje", "Maleza impenetrable y secretos olvidados.",
                new Vector2(310f, 0f), Get("dense_forest")));
            nodes.Add(Node("oceano_este", "Costa Quebrada", "Acantilados con restos de barcos náufragos.",
                new Vector2(290f, -110f), Get("ocean")));

            return nodes;
        }

        private static MapNodeDefinition Node(
            string id, string name, string desc, Vector2 pos, BiomeDefinition biome)
        {
            MapNodeDefinition n = ScriptableObject.CreateInstance<MapNodeDefinition>();
            n.name = id;
            n.nodeId = id;
            n.displayName = name;
            n.description = desc;
            n.mapPosition = pos;
            n.biome = biome;
            n.placeholderColor = biome != null ? biome.ambientColor : Color.gray;
            n.lootFood = 0; // 0 significa que hereda de BiomeDefinition
            n.lootMaterials = 0;
            n.maxLootCharges = 0;
            n.replenishTurns = 0;
            return n;
        }

        // -------------------------------------------------------------
        // PATRONES DE VIENTO (Los 4 layouts exactos de navegación)
        // -------------------------------------------------------------
        public static List<WindPatternDefinition> CreateDefaultWindPatterns(int nodeCount = 19)
        {
            List<WindPatternDefinition> patterns = new List<WindPatternDefinition>();

            // PATRÓN 1 (Layout 1: Superior Derecho): Corrientes del este y vórtice hacia el norte
            WindPatternDefinition p1 = ScriptableObject.CreateInstance<WindPatternDefinition>();
            p1.name = "north_gale";
            p1.patternId = "north_gale";
            p1.patternName = "Patrón I: Galerna del Norte";
            p1.dramaticSubtitle = "Vientos ascendentes que impulsan la nave hacia las alturas y ruinas norteñas.";
            p1.visualWindAngle = 75f;
            p1.connections = new List<WindConnection>
            {
                // Desde Centro (0: Pun...) hacia la columna interior derecha
                new WindConnection(0, 13, true, 0),
                new WindConnection(0, 14, true, 0),
                new WindConnection(0, 15, true, 0),

                // Convergencia y bifurcaciones desde 2 (Top center)
                new WindConnection(2, 0, true, 0),
                new WindConnection(2, 7, true, 0),
                new WindConnection(2, 16, true, 0), // Gran arco sobre 3 hacia 16

                // Top right hacia Top center
                new WindConnection(3, 2, true, 0),

                // Top left
                new WindConnection(1, 11, true, 0), // S-curve hacia abajo a 11

                // Interior y exterior oeste superior
                new WindConnection(7, 1, true, 0),
                new WindConnection(10, 1, true, 0),
                new WindConnection(8, 10, true, 0),
                new WindConnection(8, 5, true, 0), // Curva hacia 5 (sur)

                // Ciclo y salidas en el flanco exterior izquierdo (11 y 12)
                new WindConnection(11, 12, true, 0),
                new WindConnection(12, 11, true, 0),
                new WindConnection(12, 8, true, 0),
                new WindConnection(12, 4, true, 0),

                // Sur-oeste
                new WindConnection(4, 9, true, 0),
                new WindConnection(5, 9, true, 0),
                new WindConnection(9, 8, true, 0),

                // Columna interior derecha
                new WindConnection(13, 3, true, 0),
                new WindConnection(13, 16, true, 0),
                new WindConnection(14, 13, true, 0),
                new WindConnection(14, 15, true, 0),
                new WindConnection(14, 16, true, 0),
                new WindConnection(15, 5, true, 0),
                new WindConnection(15, 6, true, 0),

                // Columna exterior derecha
                new WindConnection(16, 18, true, 0), // Arco derecho hacia abajo
                new WindConnection(18, 17, true, 0)
            };
            patterns.Add(p1);

            // PATRÓN 2 (Layout 2: Centro Derecho): Torbellino orbital transversal
            WindPatternDefinition p2 = ScriptableObject.CreateInstance<WindPatternDefinition>();
            p2.name = "orbital_drift";
            p2.patternId = "orbital_drift";
            p2.patternName = "Patrón II: Torbellino Orbital";
            p2.dramaticSubtitle = "Un gran vórtice circundante que arrastra la nave a través de los puestos laterales.";
            p2.visualWindAngle = 0f;
            p2.connections = new List<WindConnection>
            {
                // Desde Centro (0: Pun...)
                new WindConnection(0, 8, true, 0),
                new WindConnection(0, 15, true, 0),

                // Fila superior (3 -> 2 -> 1 -> 10)
                new WindConnection(3, 2, true, 0),
                new WindConnection(2, 1, true, 0),
                new WindConnection(1, 10, true, 0),

                // Flanco oeste superior e interior
                new WindConnection(10, 7, true, 0),
                new WindConnection(7, 1, true, 0),
                new WindConnection(7, 11, true, 0),
                new WindConnection(7, 13, true, 0), // Transversal hacia 13
                new WindConnection(7, 0, true, 0),  // Curva hacia Pun...
                new WindConnection(8, 2, true, 0),  // Curva ascendente hacia 2
                new WindConnection(8, 9, true, 0),
                new WindConnection(9, 12, true, 0),
                new WindConnection(11, 8, true, 0),
                new WindConnection(12, 11, true, 0),
                new WindConnection(12, 4, true, 0),

                // Fila inferior (6 -> 5 -> 4, 4 -> 6, 4 -> 9, 5 -> 14)
                new WindConnection(6, 5, true, 0),
                new WindConnection(5, 4, true, 0),
                new WindConnection(4, 6, true, 0),  // Arco inferior de 4 a 6
                new WindConnection(4, 9, true, 0),
                new WindConnection(5, 14, true, 0), // Curva hacia 14

                // Flanco este
                new WindConnection(15, 14, true, 0),
                new WindConnection(14, 13, true, 0),
                new WindConnection(13, 16, true, 0),
                new WindConnection(16, 17, true, 0),
                new WindConnection(16, 3, true, 0), // Arco hacia 3
                new WindConnection(17, 18, true, 0),
                new WindConnection(18, 15, true, 0),
                new WindConnection(18, 16, true, 0) // Arco derecho hacia arriba
            };
            patterns.Add(p2);

            // PATRÓN 3 (Layout 3: Inferior Izquierdo): Bucle bifurcado este-oeste
            WindPatternDefinition p3 = ScriptableObject.CreateInstance<WindPatternDefinition>();
            p3.name = "south_tempest";
            p3.patternId = "south_tempest";
            p3.patternName = "Patrón III: Temporal del Sur";
            p3.dramaticSubtitle = "Ráfagas intensas hacia el mar abierto y las dunas meridionales.";
            p3.visualWindAngle = 225f;
            p3.connections = new List<WindConnection>
            {
                // Desde Centro (0: Pun...)
                new WindConnection(0, 7, true, 0),
                new WindConnection(0, 14, true, 0),

                // Flanco este y norte
                new WindConnection(14, 2, true, 0), // S-curve hacia 2
                new WindConnection(2, 3, true, 0),
                new WindConnection(3, 16, true, 0),
                new WindConnection(16, 17, true, 0),
                new WindConnection(17, 18, true, 0),
                new WindConnection(17, 13, true, 0),
                new WindConnection(18, 16, true, 0), // Arco derecho hacia 16
                new WindConnection(18, 15, true, 0),
                new WindConnection(15, 6, true, 0),

                // Flanco oeste
                new WindConnection(7, 1, true, 0),
                new WindConnection(1, 10, true, 0),
                new WindConnection(10, 7, true, 0),
                new WindConnection(10, 11, true, 0),
                new WindConnection(11, 8, true, 0),
                new WindConnection(8, 7, true, 0),
                new WindConnection(8, 9, true, 0),
                new WindConnection(9, 12, true, 0),
                new WindConnection(12, 4, true, 0),

                // Fila inferior y retorno al centro
                new WindConnection(4, 5, true, 0),
                new WindConnection(5, 0, true, 0)
            };
            patterns.Add(p3);

            // PATRÓN 4 (Layout 4: Inferior Derecho): Convección simétrica en fuente
            WindPatternDefinition p4 = ScriptableObject.CreateInstance<WindPatternDefinition>();
            p4.name = "vertical_fountain";
            p4.patternId = "vertical_fountain";
            p4.patternName = "Patrón IV: Convección Simétrica";
            p4.dramaticSubtitle = "Frente térmico que bifurca las corrientes entre el cenit y el nadir de la región.";
            p4.visualWindAngle = 90f;
            p4.connections = new List<WindConnection>
            {
                // Desde Centro (0: Pun...) hacia 2 (Norte), 4 (Sur-Oeste), 6 (Sur-Este)
                new WindConnection(0, 2, true, 0),
                new WindConnection(0, 4, true, 0),
                new WindConnection(0, 6, true, 0),

                // Retorno al centro desde 5
                new WindConnection(5, 0, true, 0),

                // Fila superior: convergencia hacia 2
                new WindConnection(1, 2, true, 0),
                new WindConnection(3, 2, true, 0),

                // Circuito izquierdo
                new WindConnection(4, 9, true, 0),
                new WindConnection(9, 8, true, 0),
                new WindConnection(8, 11, true, 0),
                new WindConnection(11, 12, true, 0),
                new WindConnection(12, 10, true, 0), // Arco exterior hacia arriba
                new WindConnection(10, 7, true, 0),
                new WindConnection(7, 1, true, 0),

                // Circuito derecho (simétrico)
                new WindConnection(6, 15, true, 0),
                new WindConnection(15, 14, true, 0),
                new WindConnection(14, 17, true, 0),
                new WindConnection(17, 18, true, 0),
                new WindConnection(18, 16, true, 0), // Arco exterior hacia arriba
                new WindConnection(16, 13, true, 0),
                new WindConnection(13, 3, true, 0)
            };
            patterns.Add(p4);

            return patterns;
        }
    }
}
