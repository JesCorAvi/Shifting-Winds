with open('Assets/Editor/Phase1Setup.cs', 'r', encoding='utf-8') as f:
    text = f.read()

target = "database.localization = localization;"
replacement = """database.localization = localization;

            CharacterCustomizationLibrary charLib = CreateOrLoad<CharacterCustomizationLibrary>($"{DataRoot}/CharacterCustomizationLibrary.asset");
            if (charLib.hairStyles == null || charLib.hairStyles.Count == 0)
            {
                CharacterCustomizationLibrary defaults = CharacterCustomizationLibrary.CreateDefault();
                charLib.bodyTypes = defaults.bodyTypes;
                charLib.hairStyles = defaults.hairStyles;
                charLib.facialHairs = defaults.facialHairs;
                charLib.faceDetails = defaults.faceDetails;
                charLib.outfits = defaults.outfits;
                charLib.skinTones = defaults.skinTones;
                charLib.hairColors = defaults.hairColors;
                charLib.clothingColors = defaults.clothingColors;
                charLib.randomFirstNames = defaults.randomFirstNames;
                charLib.randomSurnames = defaults.randomSurnames;
                EditorUtility.SetDirty(charLib);
            }
            database.characterLibrary = charLib;"""

text = text.replace(target, replacement, 1)

with open('Assets/Editor/Phase1Setup.cs', 'w', encoding='utf-8') as f:
    f.write(text)
print("Updated Phase1Setup.cs")
