import re

path = 'Assets/Scripts/Localization/Localization.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add Biome and WindPattern helper methods after MapNodeDescription
helper_methods = '''        public static string BiomeName(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.name";
            return entries.ContainsKey(key) ? T(key) : biome.displayName;
        }

        public static string BiomeDescription(BiomeDefinition biome)
        {
            if (biome == null)
                return string.Empty;

            string key = $"biome.{biome.biomeId}.desc";
            return entries.ContainsKey(key) ? T(key) : biome.description;
        }

        public static string WindPatternName(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.name";
            return entries.ContainsKey(key) ? T(key) : pattern.patternName;
        }

        public static string WindPatternSubtitle(WindPatternDefinition pattern)
        {
            if (pattern == null)
                return string.Empty;

            string key = $"wind.pattern.{pattern.patternId}.subtitle";
            return entries.ContainsKey(key) ? T(key) : pattern.dramaticSubtitle;
        }
'''

target_insert = '''        public static string MapNodeDescription(MapNodeDefinition node)
        {
            if (node == null)
                return string.Empty;

            string key = $"map.node.{node.nodeId}.desc";
            return entries.ContainsKey(key) ? T(key) : node.description;
        }'''

if target_insert in text:
    text = text.replace(target_insert, target_insert + '\n\n' + helper_methods, 1)
    print("Helper methods added!")
else:
    print("Warning: target_insert not found!")

# 2. Add full entries for biomes, nodes, wind patterns, and UI
new_entries = ''',

                // --- BIOMAS ---
                E("biome.hub.name", "Central Town", "Pueblo Central"),
                E("biome.hub.desc", "Safe crew shelter. No salvage left, ideal for anchoring.", "El refugio seguro de la tripulación. Sin botín restante, ideal para fondear."),
                E("biome.forest.name", "Forest", "Bosque"),
                E("biome.forest.desc", "Resilient timber trees and small game. Balanced basic resources.", "Árboles de madera resistente y fauna menor. Recursos básicos equilibrados."),
                E("biome.dense_forest.name", "Dense Forest", "Bosque Denso"),
                E("biome.dense_forest.desc", "Wild vegetation and thick fog. Abundant forage, higher danger.", "Vegetación salvaje y densa niebla. Abundante alimento silvestre pero riesgo elevado."),
                E("biome.ruined_city.name", "Ruined City", "Ciudad Abandonada"),
                E("biome.ruined_city.desc", "Crumbling skyscrapers and collapsed highways. Rich in scrap and materials.", "Rascacielos derruidos y autopistas colapsadas. El mayor yacimiento de materiales y chatarra."),
                E("biome.small_town.name", "Small Town", "Pueblo Pequeño"),
                E("biome.small_town.desc", "Low houses buried in dust. May hold provisions and survivors.", "Casas bajas enterradas en polvo. Puede haber provisiones y supervivientes."),
                E("biome.nomad_settlement.name", "Nomad Settlement", "Asentamiento Nómada"),
                E("biome.nomad_settlement.desc", "Makeshift tents and convoys. Great place for bartering and recruitment.", "Tiendas y convoyes improvisados. Gran lugar para trueques y reclutamiento."),
                E("biome.desert.name", "Desert", "Desierto"),
                E("biome.desert.desc", "Endless scorched dunes whipped by sandstorms. Fallen airship wreckage.", "Dunas eternas azotadas por tormentas de arena. Restos de naves caídas."),
                E("biome.ocean.name", "Ocean", "Océano"),
                E("biome.ocean.desc", "Deep inhospitable waters. Fast currents but no land salvage.", "Aguas profundas e inhóspitas. Corrientes de viento muy rápidas pero sin botín terrestre."),
                E("biome.farm.name", "Farm", "Granja"),
                E("biome.farm.desc", "Old silos and dry fields still holding grain and seeds.", "Antiguos silos y campos secos que aún conservan semillas y grano conservado."),
                E("biome.theme_park.name", "Theme Park", "Parque de Atracciones"),
                E("biome.theme_park.desc", "Rusted rides and collapsed Ferris wheels. Surreal mood stirring nostalgia.", "Atracciones oxidadas y norias colapsadas. Un lugar surrealista que despierta nostalgia."),
                E("biome.church.name", "Abandoned Church", "Iglesia Abandonada"),
                E("biome.church.desc", "Ruined sanctuary with broken stained glass. Solemn atmosphere that eases trauma.", "Templo en ruinas con vidrieras rotas. Atmósfera solemne que disipa el trauma."),

                // --- NODOS DEL MAPA ---
                E("map.node.pueblo_central.name", "Central Town", "Pueblo Central"),
                E("map.node.pueblo_central.desc", "Starting point of the airship. No salvage left.", "Punto de partida de la nave. Sin botín."),
                E("map.node.granja_norte.name", "Valley Farms", "Granjas del Valle"),
                E("map.node.granja_norte.desc", "Old grain silos beneath the northern winds.", "Antiguos silos de grano bajo el viento norte."),
                E("map.node.ciudad_alta.name", "High Metropolis", "Metrópolis Alta"),
                E("map.node.ciudad_alta.desc", "Cloud-shrouded skyscrapers packed with structural steel.", "Rascacielos cubiertos de nubes repletos de acero."),
                E("map.node.iglesia_cumbres.name", "Peak Chapel", "Capilla de las Alturas"),
                E("map.node.iglesia_cumbres.desc", "Solitary monastery nestled among the rocky crags.", "Monasterio solitario entre las rocas."),
                E("map.node.desierto_sur.name", "Red Dunes", "Dunas Rojas"),
                E("map.node.desierto_sur.desc", "Seas of scorched sand whipped by dry squalls.", "Mares de arena calcinada."),
                E("map.node.oceano_vacio.name", "Silent Gulf", "Golfo Silencioso"),
                E("map.node.oceano_vacio.desc", "Dark waters churned by tempestuous air currents.", "Aguas oscuras con corrientes tempestuosas."),
                E("map.node.parque_olvidado.name", "Forgotten Park", "Parque del Olvido"),
                E("map.node.parque_olvidado.desc", "Abandoned Ferris wheel and bleached carousels.", "Noria abandonada y carruseles descoloridos."),
                E("map.node.bosque_alto_o.name", "Pine Forest", "Bosque de Pinos"),
                E("map.node.bosque_alto_o.desc", "Cold pinewoods lashed by prevailing winds.", "Pinares fríos azotados por el viento."),
                E("map.node.asentamiento_o.name", "Free Camp", "Campamento Libre"),
                E("map.node.asentamiento_o.desc", "Traders and nomads of the western plains.", "Comerciantes y nómadas del oeste."),
                E("map.node.bosque_denso_o.name", "Umbral Jungle", "Selva Umbría"),
                E("map.node.bosque_denso_o.desc", "Dense undergrowth bursting with wild berries and game.", "Espesura densa llena de bayas y caza."),
                E("map.node.ciudad_baja_o.name", "West Industrial District", "Distrito Industrial Oeste"),
                E("map.node.ciudad_baja_o.desc", "Abandoned metal foundries and rusting factories.", "Fundiciones de metal abandonadas."),
                E("map.node.pueblo_viejo_o.name", "Ford Village", "Poblado del Vado"),
                E("map.node.pueblo_viejo_o.desc", "Rural village with sturdy stone homesteads.", "Aldea rural con casas de piedra."),
                E("map.node.desierto_borde_o.name", "Cracked Lands", "Tierras Agrietadas"),
                E("map.node.desierto_borde_o.desc", "Barren earth strewn with sun-bleached bones and scrap.", "Tierra yerma salpicada de huesos y chatarra."),
                E("map.node.granja_este.name", "Golden Fields", "Campos Dorados"),
                E("map.node.granja_este.desc", "Dry orchards preserving resilient edible roots.", "Huertos secos con raíces comestibles."),
                E("map.node.pueblo_este.name", "Cliffside Village", "Aldea del Risco"),
                E("map.node.pueblo_este.desc", "A peaceful community of friendly survivors.", "Comunidad de supervivientes amistosos."),
                E("map.node.bosque_este.name", "Misty Grove", "Arboleda Brumosa"),
                E("map.node.bosque_este.desc", "Thick woodland crisscrossed by ancient trails.", "Bosque espeso con senderos marcados."),
                E("map.node.asentamiento_este.name", "Eastern Caravan", "Caravana Oriental"),
                E("map.node.asentamiento_este.desc", "Bustling trade outpost dealing in cloth and salvaged metal.", "Puesto comercial de chatarra y telas."),
                E("map.node.bosque_denso_este.name", "Wild Frontier", "Frontera Salvaje"),
                E("map.node.bosque_denso_este.desc", "Impenetrable brush concealing long-lost secrets.", "Maleza impenetrable y secretos olvidados."),
                E("map.node.playa_este.name", "Shattered Coast", "Costa Quebrada"),
                E("map.node.playa_este.desc", "Jagged cliffs beaten by relentless sea spray and updrafts.", "Acantilados afilados batidos por la bruma marina."),

                // --- PATRONES DE VIENTO ---
                E("wind.pattern.north_gale.name", "Pattern I: North Gale", "Patrón I: Galerna del Norte"),
                E("wind.pattern.north_gale.subtitle", "Ascending winds driving the ship toward northern heights and ruins.", "Vientos ascendentes que impulsan la nave hacia las alturas y ruinas norteñas."),
                E("wind.pattern.orbital_drift.name", "Pattern II: Orbital Vortex", "Patrón II: Torbellino Orbital"),
                E("wind.pattern.orbital_drift.subtitle", "A massive vortex sweeping the ship across lateral outposts.", "Un gran vórtice circundante que arrastra la nave a través de los puestos laterales."),
                E("wind.pattern.south_tempest.name", "Pattern III: South Tempest", "Patrón III: Temporal del Sur"),
                E("wind.pattern.south_tempest.subtitle", "Fierce gusts toward the open sea and southern dunes.", "Ráfagas intensas hacia el mar abierto y las dunas meridionales."),
                E("wind.pattern.vertical_fountain.name", "Pattern IV: Symmetric Convection", "Patrón IV: Convección Simétrica"),
                E("wind.pattern.vertical_fountain.subtitle", "Thermal front splitting currents between zenith and nadir.", "Frente térmico que bifurca las corrientes entre el cenit y el nadir de la región."),

                // --- UI DEL MAPA Y TOOLTIP ---
                E("ui.map.turn", "turn", "turno"),
                E("ui.map.turns", "turns", "turnos"),
                E("wind.favorable", "Favorable wind", "Viento favorable"),
                E("wind.unfavorable", "Unfavorable wind", "Viento desfavorable"),
                E("ui.map.tooltip.loot", "Salvage: {0}/{1} charges (+{2} food, +{3} mat.) · {4}t expedition", "Botín: {0}/{1} cargas (+{2} com., +{3} mat.) · {4}t de expedición"),
                E("ui.map.tooltip.no_loot", "Shelter Zone · No salvageable loot", "Zona de Refugio · Sin botín de saqueo"),
                E("ui.map.tooltip.here_landed", "📍 Your ship is here (Landed)", "📍 Tu nave está aquí (Aterrizada)"),
                E("ui.map.tooltip.here_anchored", "📍 Your ship is here (Anchored)", "📍 Tu nave está aquí (Anclada)"),
                E("ui.map.tooltip.in_flight", "✈ In flight to {0} ({1}t left)", "✈ En vuelo hacia {0} ({1}t restantes)"),
                E("ui.map.tooltip.route", "✈ Accessible route: {0} {1} ({2})", "✈ Rumbo accesible: {0} {1} ({2})"),
                E("ui.map.tooltip.no_current", "✖ No direct current (wait for wind shift)", "✖ Sin corriente directa (espera cambio de vientos)"),
                E("ui.map.expedition_active", "Expedition in progress ({0} turns left).", "Expedición en curso ({0} turnos restantes)."),
                E("ui.map.status.expedition", "{0} · EXPEDITION ({1} turns left)", "{0} · EXPEDICIÓN ({1} turnos restantes)"),
                E("ui.button.expedition", "EXPEDITION · {0}", "EXPEDICIÓN · {0}")'''

target_end_list = '''                E("ui.wind_shift.title", "WIND SHIFT", "CAMBIO DE VIENTO"),
                E("ui.wind_shift.eyebrow", "ATMOSPHERIC SHIFT", "EVENTO CLIMÁTICO"),
                E("ui.wind_shift.close", "CONTINUE FLIGHT", "CONTINUAR VUELO")
            };'''

if target_end_list in text:
    text = text.replace(target_end_list, target_end_list[:-2] + new_entries + '\n            };', 1)
    print("Entries appended!")
else:
    print("Warning: target_end_list not found!")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)

print("Localization.cs updated successfully!")
