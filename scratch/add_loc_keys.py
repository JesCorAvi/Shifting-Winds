with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

target = 'E("ui.button.expedition", "EXPEDITION'
end_line = text.find(target)
if end_line != -1:
    line_end = text.find('\n', end_line)
    
    new_keys = """,

                // --- PERSONALIZACIÓN DE PERSONAJES (ESTILO KENSHI) ---
                E("custom.prompt.title", "NEW CREW MEMBER", "NUEVO TRIPULANTE"),
                E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia al estilo Kenshi?"),
                E("custom.prompt.skip", "KEEP APPEARANCE", "MANTENER ASPECTO"),
                E("custom.prompt.edit", "CUSTOMIZE", "PERSONALIZAR"),
                E("custom.editor.title", "CUSTOMIZE CREW MEMBER", "PERSONALIZAR TRIPULANTE"),
                E("custom.editor.save", "SAVE CREW MEMBER", "GUARDAR TRIPULANTE"),
                E("custom.editor.cancel", "CANCEL", "CANCELAR"),
                E("custom.editor.random_all", "RANDOMIZE ALL", "ALEATORIO COMPLETO"),
                E("custom.editor.random_name", "RANDOM NAME", "GENERAR NOMBRE"),
                E("custom.editor.reset", "RESET", "RESTABLECER"),
                E("custom.editor.identity", "IDENTITY", "IDENTIDAD"),
                E("custom.editor.firstname", "First Name:", "Nombre:"),
                E("custom.editor.surname", "Surname:", "Apellido:"),
                E("custom.editor.body_section", "PHYSIQUE & SKIN", "FISIONOMÍA Y PIEL"),
                E("custom.editor.body_type", "Body Type:", "Tipo de Cuerpo:"),
                E("custom.editor.skin_tone", "Skin Tone:", "Tono de Piel:"),
                E("custom.editor.hair_section", "HAIR & FACIAL HAIR", "CABELLO Y VELLO FACIAL"),
                E("custom.editor.hair_style", "Hairstyle:", "Estilo de Pelo:"),
                E("custom.editor.hair_color", "Hair Color:", "Color de Pelo:"),
                E("custom.editor.facial_hair", "Facial Hair:", "Barba / Vello:"),
                E("custom.editor.face_section", "FACE & ACCESSORIES (KENSHI)", "ROSTRO Y ACCESORIOS (KENSHI)"),
                E("custom.editor.face_detail", "Facial Detail:", "Detalle Facial:"),
                E("custom.editor.outfit_section", "OUTFIT & CLOTHING", "ATUENDO Y VESTIMENTA"),
                E("custom.editor.outfit", "Outfit / Clothes:", "Ropa / Uniforme:"),
                E("custom.editor.cloth_primary", "Primary Color:", "Color Principal:"),
                E("custom.editor.cloth_secondary", "Secondary Color:", "Color Secundario:"),

                E("custom.body.standard", "Standard", "Estándar"),
                E("custom.body.slender", "Slender", "Delgado"),
                E("custom.body.muscular", "Athletic", "Atlético"),
                E("custom.body.heavy", "Heavy", "Robusto"),

                E("custom.hair.bald", "Bald", "Calvo"),
                E("custom.hair.short", "Short Crop", "Corto"),
                E("custom.hair.messy", "Messy Tufts", "Despeinado"),
                E("custom.hair.ponytail", "Ponytail", "Coleta"),
                E("custom.hair.shaved", "Undercut", "Rapado Lateral"),
                E("custom.hair.braids", "Warrior Braids", "Trenzas"),
                E("custom.hair.long", "Wild Mane", "Melena Salvaje"),
                E("custom.hair.mohawk", "Wasteland Mohawk", "Cresta Mohawk"),
                E("custom.hair.topknot", "High Topknot", "Moño Alto"),
                E("custom.hair.dreads", "Desert Dreads", "Rastas"),

                E("custom.facial.none", "Clean Shaven", "Sin Barba"),
                E("custom.facial.stubble", "Five O'Clock Shadow", "Barba Corta"),
                E("custom.facial.full_beard", "Full Bushy Beard", "Barba Espesa"),
                E("custom.facial.goatee", "Pointed Goatee", "Perilla"),
                E("custom.facial.mustache", "Grown Mustache", "Bigote"),
                E("custom.facial.braided", "Braided Beard", "Barba Trenzada"),

                E("custom.detail.none", "Clean Face", "Sin Detalles"),
                E("custom.detail.eyepatch", "Leather Eyepatch", "Parche de Ojo"),
                E("custom.detail.eye_scar", "Eye Slash Scar", "Cicatriz en Ojo"),
                E("custom.detail.cross_scar", "Crossed Battle Scar", "Cicatriz en Cruz"),
                E("custom.detail.goggles", "Forehead Goggles", "Gafas de Piloto"),
                E("custom.detail.war_paint", "Rust War Paint", "Pintura de Guerra"),
                E("custom.detail.dust_mask", "Filter Dust Mask", "Máscara de Polvo"),

                E("custom.outfit.pilot", "Flight Pilot Tunic", "Túnica de Piloto"),
                E("custom.outfit.mechanic", "Mechanic Overalls", "Mono de Mecánico"),
                E("custom.outfit.nomad", "Nomad Wanderer Robes", "Ropajes Nómadas"),
                E("custom.outfit.sailor", "Heavy Sailor Coat", "Capote Marinero"),
                E("custom.outfit.scrap", "Riveted Scrap Armor", "Armadura de Chatarra"),
                E("custom.outfit.wanderer", "Rugged Scavenger Vest", "Chaleco de Vagabundo")"""

    text = text[:line_end] + new_keys + text[line_end:]
    with open('Assets/Scripts/Localization/Localization.cs', 'w', encoding='utf-8') as f:
        f.write(text)
    print("Added localization keys to Localization.cs")
else:
    print("Target not found in Localization.cs")
