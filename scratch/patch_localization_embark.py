with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

target = 'E("custom.prompt.title", "NEW CREW MEMBER", "NUEVO TRIPULANTE"),'
embark_keys = """E("embark.title", "NEW EXPEDITION: PREPARE SHIP", "NUEVA EXPEDICIÓN: PREPARAR NAVE"),
                E("embark.subtitle", "Customize your airship and select your starting crew before setting sail.", "Personaliza tu navío volador y selecciona la tripulación inicial antes de zarpar."),
                E("embark.ship_label", "Airship Name:", "Nombre de la Nave:"),
                E("embark.tab_prefix", "Crew Member", "Tripulante"),
                E("embark.traits_section", "PERSONALITY TRAITS (CHOOSE UP TO 2)", "RASGOS DE PERSONALIDAD (ELIGE HASTA 2)"),
                E("embark.traits_hint", "Select initial traits for this crew member.", "Selecciona los rasgos iniciales para este tripulante."),
                E("embark.traits_none", "No traits selected", "Sin rasgos seleccionados"),
                E("embark.launch", "🚀 SET SAIL: EMBARK", "🚀 ZARPAR: INICIAR EXPEDICIÓN"),
                E("log.embark_success", "The airship {0} sets sail into the shifting winds with its initial crew!", "¡La nave {0} zarpa hacia los vientos cambiantes con su tripulación inicial!"),
                """ + target

text = text.replace(target, embark_keys, 1)

with open('Assets/Scripts/Localization/Localization.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Added embark keys to Localization.cs")
