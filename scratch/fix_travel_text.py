path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(path, 'r', encoding='utf-8') as f:
    text = f.read()

target = '''                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        int turns = WindSystem.CalculateTravelTurns(state, state.Map.CurrentNodeIndex, index);
                        string favText = route.favorability switch
                        {
                            WindFavorability.Tailwind => "Viento a favor (Rápido)",
                            WindFavorability.Headwind => "Viento en contra (Lento)",
                            _ => "Viento cruzado (Normal)"
                        };
                        mapTooltipTravel.text = $"✈ Rumbo accesible: {turns} {(turns == 1 ? "turno" : "turnos")} ({favText})";
                    }
                    else
                    {
                        mapTooltipTravel.text = "✖ Corrientes no conducen a este punto (espera cambio de vientos)";
                    }'''

replacement = '''                    WindRoute route = WindSystem.GetRoute(state, state.Map.CurrentNodeIndex, index);
                    if (route != null)
                    {
                        string favText = route.isFavorable ? "Viento favorable" : "Viento desfavorable";
                        mapTooltipTravel.text = $"✈ Rumbo accesible: {route.travelTurns} {(route.travelTurns == 1 ? "turno" : "turnos")} ({favText})";
                    }
                    else
                    {
                        mapTooltipTravel.text = "✖ Sin corriente directa (espera cambio de vientos)";
                    }'''

if target in text:
    text = text.replace(target, replacement, 1)
    print("Replaced successfully!")
else:
    print("Target not found!")

with open(path, 'w', encoding='utf-8') as f:
    f.write(text)
