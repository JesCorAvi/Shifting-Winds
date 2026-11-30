with open('Assets/Scripts/Core/GameState.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add ShipName and IsInitialEmbarkationPending
target1 = "public string GameOverReason = string.Empty;"
replacement1 = """public string GameOverReason = string.Empty;
        public string ShipName = "Céfiro Errante";
        public bool IsInitialEmbarkationPending = true;"""
text = text.replace(target1, replacement1, 1)

# 2. In GameState.Create, create starting crew with enqueueForPrompt: false
target2 = """            int crewToCreate = database.config != null ? database.config.startingCrew : 2;
            for (int i = 0; i < crewToCreate; i++)
                state.AddRandomCrew();"""

replacement2 = """            int crewToCreate = database.config != null ? database.config.startingCrew : 3;
            for (int i = 0; i < crewToCreate; i++)
                state.AddRandomCrew(enqueueForPrompt: false);"""
text = text.replace(target2, replacement2, 1)

# 3. Update AddRandomCrew and AddCrew to accept bool enqueueForPrompt = true
target3 = """        public CrewMember AddRandomCrew()
        {
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = CrewMember.CreateRandomCrew(Config, lib, Database != null ? Database.traits : null);
            Crew.Add(member);
            PendingCustomizationCrew.Enqueue(member);
            OnCrewRecruited?.Invoke(member);
            return member;
        }

        public CrewMember AddCrew(CrewDefinition definition)
        {
            if (definition == null)
                return null;

            usedCrewDefinitions.Add(definition);
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = new CrewMember(definition, Config, lib);
            Crew.Add(member);
            PendingCustomizationCrew.Enqueue(member);
            OnCrewRecruited?.Invoke(member);
            return member;
        }"""

replacement3 = """        public CrewMember AddRandomCrew(bool enqueueForPrompt = true)
        {
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = CrewMember.CreateRandomCrew(Config, lib, Database != null ? Database.traits : null);
            Crew.Add(member);
            if (enqueueForPrompt)
            {
                PendingCustomizationCrew.Enqueue(member);
                OnCrewRecruited?.Invoke(member);
            }
            return member;
        }

        public CrewMember AddCrew(CrewDefinition definition, bool enqueueForPrompt = true)
        {
            if (definition == null)
                return null;

            usedCrewDefinitions.Add(definition);
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = new CrewMember(definition, Config, lib);
            Crew.Add(member);
            if (enqueueForPrompt)
            {
                PendingCustomizationCrew.Enqueue(member);
                OnCrewRecruited?.Invoke(member);
            }
            return member;
        }"""
text = text.replace(target3, replacement3, 1)

with open('Assets/Scripts/Core/GameState.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Successfully patched GameState.cs for initial embarkation!")
