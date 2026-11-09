with open("Assets/Editor/MapVisualEditorWindow.cs", "r", encoding="utf-8") as f:
    text = f.read()

# Remove DrawCrewAssets
idx1 = text.find("        // -------------------------------------------------------------------------\n        // 2. TRIPULANTES (CREW)\n        // -------------------------------------------------------------------------\n        private void DrawCrewAssets()")
idx2 = text.find("        // -------------------------------------------------------------------------\n        // 3. SALAS DEL BARCO (ROOMS)")

if idx1 != -1 and idx2 != -1:
    text = text[:idx1] + text[idx2:]
    print("Removed DrawCrewAssets successfully")
else:
    print("Could not find DrawCrewAssets markers")

# Remove CreateNewCrewMember
idx3 = text.find("        private void CreateNewCrewMember()\n")
idx4 = text.find("        private void CreateNewRoomDefinition(bool buildable)\n")

if idx3 != -1 and idx4 != -1:
    text = text[:idx3] + text[idx4:]
    print("Removed CreateNewCrewMember successfully")
else:
    print("Could not find CreateNewCrewMember markers")

with open("Assets/Editor/MapVisualEditorWindow.cs", "w", encoding="utf-8") as f:
    f.write(text)

print("Finished cleaning MapVisualEditorWindow.cs")
