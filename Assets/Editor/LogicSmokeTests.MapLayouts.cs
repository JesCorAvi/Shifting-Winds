using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    public static partial class LogicSmokeTests
    {
        private static void RunMapAndFogOfWarSmokeTests(GameState state, GameDatabase database)
        {
            if (state == null || database == null)
            {
                Check(false, "RunMapAndFogOfWarSmokeTests received null state or database");
                return;
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Iniciando Smoke Tests de los 4 Layouts de Navegación y Niebla de Guerra...");

            // 1. Verificación estructural de los 4 layouts exactos
            List<WindPatternDefinition> patterns = MapLibrary.CreateDefaultWindPatterns(19);
            Check(patterns.Count == 4, "exact 4 wind pattern layouts created");

            WindPatternDefinition p1 = patterns[0];
            WindPatternDefinition p2 = patterns[1];
            WindPatternDefinition p3 = patterns[2];
            WindPatternDefinition p4 = patterns[3];

            // Layout 1: 28 conexiones
            Check(p1.connections.Count == 28, $"layout 1 has exactly 28 connections (got {p1.connections.Count})");
            Check(p1.HasConnection(0, 13, out _, out _), "layout 1: 0 -> 13");
            Check(p1.HasConnection(0, 14, out _, out _), "layout 1: 0 -> 14");
            Check(p1.HasConnection(0, 15, out _, out _), "layout 1: 0 -> 15");
            Check(p1.HasConnection(2, 0, out _, out _), "layout 1: 2 -> 0");
            Check(p1.HasConnection(2, 16, out _, out _), "layout 1: 2 -> 16 arc");
            Check(p1.HasConnection(16, 18, out _, out _), "layout 1: 16 -> 18 arc");
            Check(p1.HasConnection(18, 17, out _, out _), "layout 1: 18 -> 17");
            Check(!p1.HasConnection(0, 2, out _, out _), "layout 1: strict 0 does not flow to 2");

            // Layout 2: 29 conexiones
            Check(p2.connections.Count == 29, $"layout 2 has exactly 29 connections (got {p2.connections.Count})");
            Check(p2.HasConnection(0, 8, out _, out _), "layout 2: 0 -> 8");
            Check(p2.HasConnection(0, 15, out _, out _), "layout 2: 0 -> 15");
            Check(p2.HasConnection(7, 0, out _, out _), "layout 2: 7 -> 0");
            Check(p2.HasConnection(7, 13, out _, out _), "layout 2: 7 -> 13");
            Check(p2.HasConnection(5, 14, out _, out _), "layout 2: 5 -> 14");
            Check(p2.HasConnection(4, 6, out _, out _), "layout 2: 4 -> 6 arc");
            Check(p2.HasConnection(18, 16, out _, out _), "layout 2: 18 -> 16 arc");

            // Layout 3: 22 conexiones
            Check(p3.connections.Count == 22, $"layout 3 has exactly 22 connections (got {p3.connections.Count})");
            Check(p3.HasConnection(0, 7, out _, out _), "layout 3: 0 -> 7");
            Check(p3.HasConnection(0, 14, out _, out _), "layout 3: 0 -> 14");
            Check(p3.HasConnection(14, 2, out _, out _), "layout 3: 14 -> 2 S-curve");
            Check(p3.HasConnection(2, 3, out _, out _), "layout 3: 2 -> 3");
            Check(p3.HasConnection(3, 16, out _, out _), "layout 3: 3 -> 16");
            Check(p3.HasConnection(17, 13, out _, out _), "layout 3: 17 -> 13");
            Check(p3.HasConnection(5, 0, out _, out _), "layout 3: 5 -> 0");

            // Layout 4: 20 conexiones
            Check(p4.connections.Count == 20, $"layout 4 has exactly 20 connections (got {p4.connections.Count})");
            Check(p4.HasConnection(0, 2, out _, out _), "layout 4: 0 -> 2");
            Check(p4.HasConnection(0, 4, out _, out _), "layout 4: 0 -> 4");
            Check(p4.HasConnection(0, 6, out _, out _), "layout 4: 0 -> 6");
            Check(p4.HasConnection(5, 0, out _, out _), "layout 4: 5 -> 0");
            Check(p4.HasConnection(1, 2, out _, out _), "layout 4: 1 -> 2");
            Check(p4.HasConnection(3, 2, out _, out _), "layout 4: 3 -> 2");
            Check(p4.HasConnection(12, 10, out _, out _), "layout 4: 12 -> 10 arc");
            Check(p4.HasConnection(18, 16, out _, out _), "layout 4: 18 -> 16 arc");

            // 2. Navegación estrictamente restringida por corrientes
            GameState testState = GameState.Create(database);
            testState.Map.WindPatternIndex = 0; // Layout 1
            testState.Map.CurrentNodeIndex = 0;
            testState.Map.IsLanded = false;
            MapSystem.UpdateNodeDiscovery(testState);

            // En Layout 1, desde 0 se puede ir a 13, 14, 15
            Check(WindSystem.GetRoute(testState, 0, 13) != null, "direct route 0 -> 13 exists in layout 1");
            Check(WindSystem.GetRoute(testState, 0, 14) != null, "direct route 0 -> 14 exists in layout 1");
            Check(WindSystem.GetRoute(testState, 0, 15) != null, "direct route 0 -> 15 exists in layout 1");
            Check(WindSystem.GetRoute(testState, 0, 1) == null, "no direct route 0 -> 1 in layout 1");
            Check(WindSystem.GetRoute(testState, 0, 2) == null, "no direct route 0 -> 2 in layout 1 (2 flows to 0)");

            bool invalidTravel = MapSystem.TryStartTravel(testState, 2, out string invalidMsg);
            Check(!invalidTravel, "cannot travel against the wind from 0 to 2");

            // 3. Niebla de Guerra y Nodos Inexplorados con Interrogante (?)
            // Al inicio, el nodo actual (0) y los alcanzables a los que iniciar viaje (13, 14, 15) son visibles.
            // Los nodos no alcanzables directamente están ocultos con interrogante (?).
            Check(testState.Map.IsNodeVisited(0), "starting node 0 is visited");
            Check(!testState.Map.IsNodeVisited(14), "reachable node 14 is not visited yet");
            Check(testState.Map.IsNodeDiscovered(0), "starting node 0 is discovered");
            Check(testState.Map.IsNodeDiscovered(13), "reachable node 13 is discovered");
            Check(testState.Map.IsNodeDiscovered(14), "reachable node 14 is discovered");
            Check(testState.Map.IsNodeDiscovered(15), "reachable node 15 is discovered");

            // Visibilidad UI: A los que se puede iniciar viaje se ven; a los que no, interrogante (?)
            Check(GameUIController.IsNodeRevealed(testState, 0), "starting node 0 is revealed");
            Check(GameUIController.IsNodeRevealed(testState, 13), "reachable node 13 to start travel is revealed");
            Check(GameUIController.IsNodeRevealed(testState, 14), "reachable node 14 to start travel is revealed");
            Check(GameUIController.IsNodeRevealed(testState, 15), "reachable node 15 to start travel is revealed");
            Check(!GameUIController.IsNodeRevealed(testState, 1), "unreachable node 1 cannot be seen (shows ?)");
            Check(!GameUIController.IsNodeRevealed(testState, 2), "unreachable node 2 cannot be seen (shows ?)");
            Check(!GameUIController.IsNodeRevealed(testState, 16), "unreachable node 16 cannot be seen (shows ?)");
            Check(!GameUIController.IsNodeRevealed(testState, 17), "unreachable node 17 cannot be seen (shows ?)");
            Check(!GameUIController.IsNodeRevealed(testState, 18), "unreachable node 18 cannot be seen (shows ?)");

            // Nodos no alcanzables directamente están ocultos
            Check(!testState.Map.IsNodeDiscovered(1), "node 1 is hidden initially");
            Check(!testState.Map.IsNodeDiscovered(2), "node 2 is hidden initially");
            Check(!testState.Map.IsNodeDiscovered(16), "node 16 is hidden initially");
            Check(!testState.Map.IsNodeDiscovered(17), "node 17 is hidden initially");
            Check(!testState.Map.IsNodeDiscovered(18), "node 18 is hidden initially");

            // No se puede iniciar viaje a un nodo no descubierto / sin ruta
            bool hiddenTravel = MapSystem.TryStartTravel(testState, 16, out _);
            Check(!hiddenTravel, "cannot travel to hidden node 16");

            // Viajar a 14 y llegar
            bool validTravel = MapSystem.TryStartTravel(testState, 14, out _);
            Check(validTravel && testState.Map.Travel != null, "travel started successfully to node 14");

            // Simular llegada a 14
            testState.Map.CurrentNodeIndex = 14;
            testState.Map.Travel = null;
            testState.Map.IsLanded = false;
            testState.Map.VisitNode(14);
            MapSystem.UpdateNodeDiscovery(testState);

            // Al llegar a 14, pasa a estar visitado y se desbloquean los nodos alcanzables desde 14 (13, 15, 16)
            Check(testState.Map.IsNodeVisited(14), "node 14 is now visited after arrival (revealed)");
            Check(testState.Map.IsNodeVisited(0), "previous node 0 remains visited");
            Check(!testState.Map.IsNodeVisited(16), "unreached node 16 remains unvisited");
            Check(testState.Map.IsNodeDiscovered(16), "node 16 unlocked and discovered after arriving at 14");
            // En UI: 16 ahora se puede ver porque se puede viajar a él
            Check(GameUIController.IsNodeRevealed(testState, 16), "newly reachable node 16 to start travel is now revealed");
            Check(!GameUIController.IsNodeRevealed(testState, 17), "still unreachable node 17 cannot be seen (shows ?)");
            // Los nodos anteriores (0, 13, 14, 15) permanecen visibles
            Check(testState.Map.IsNodeDiscovered(0), "previous node 0 remains discovered");
            Check(testState.Map.IsNodeDiscovered(13), "previous node 13 remains discovered");
            Check(testState.Map.IsNodeDiscovered(14), "current node 14 is discovered");
            Check(testState.Map.IsNodeDiscovered(15), "previous node 15 remains discovered");
            // Nodos que siguen fuera del alcance (e.g. 17, 18, 1) continúan ocultos
            Check(!testState.Map.IsNodeDiscovered(17), "node 17 remains hidden");
            Check(!testState.Map.IsNodeDiscovered(1), "node 1 remains hidden");

            // 4. Persistencia en guardado y carga
            SaveSystem.Save(testState, 2);
            GameState loadedState = GameState.Create(database);
            bool loadedOk = SaveSystem.Load(loadedState, database, 2);
            Check(loadedOk, "save and load with fog of war succeeded");
            Check(loadedState.Map.IsNodeDiscovered(0), "loaded state preserves discovered node 0");
            Check(loadedState.Map.IsNodeDiscovered(16), "loaded state preserves unlocked node 16");
            Check(!loadedState.Map.IsNodeDiscovered(17), "loaded state preserves hidden node 17");
            Check(loadedState.Map.IsNodeVisited(0), "loaded state preserves visited node 0");
            Check(loadedState.Map.IsNodeVisited(14), "loaded state preserves visited node 14");
            Check(!loadedState.Map.IsNodeVisited(16), "loaded state preserves unvisited node 16");
            Check(GameUIController.IsNodeRevealed(loadedState, 14), "loaded state preserves revealed node 14");
            Check(GameUIController.IsNodeRevealed(loadedState, 16), "loaded state preserves revealed reachable node 16");
            Check(!GameUIController.IsNodeRevealed(loadedState, 17), "loaded state preserves hidden node 17 (shows ?)");

            // 5. Verificación de textura de pergamino náutico ("rutas a papel")
            Sprite parchmentSprite = ParchmentTextureUtility.GetOrCreateParchmentSprite();
            Check(parchmentSprite != null, "parchment sprite created successfully in memory");
            Check(parchmentSprite.texture != null, "parchment texture exists");
            Check(parchmentSprite.texture.width == 512, "parchment texture width is 512");
            Check(parchmentSprite.texture.height == 320, "parchment texture height is 320");
            Check(ParchmentTextureUtility.GetOrCreateParchmentSprite() == parchmentSprite, "parchment sprite caching works");

            Debug.Log("[ShiftingWinds][SmokeTest] Smoke Tests de los 4 Layouts de Navegación y Niebla de Guerra completados con éxito.");
        }
    }
}
