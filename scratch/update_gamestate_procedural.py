with open('Assets/Scripts/Core/GameState.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. NewGame
old_new_game = """            int crewToCreate = Mathf.Min(database.config.startingCrew, database.crew.Count);
            for (int i = 0; i < crewToCreate; i++)
                state.AddCrew(database.crew[i]);"""

new_new_game = """            int crewToCreate = database.config != null ? database.config.startingCrew : 2;
            for (int i = 0; i < crewToCreate; i++)
                state.AddRandomCrew();"""

text = text.replace(old_new_game, new_new_game)

# 2. HasRecruitAvailable
old_has_recruit = """        public bool HasRecruitAvailable => Database != null
                                          && Database.crew != null
                                          && Database.crew.Any(definition => definition != null && !usedCrewDefinitions.Contains(definition));"""

new_has_recruit = """        public bool HasRecruitAvailable => LivingCrewCount < CrewCapacity;"""

text = text.replace(old_has_recruit, new_has_recruit)

# 3. TryRecruitNext & AddRandomCrew
old_recruit = """        public bool TryRecruitNext(out string message, out CrewMember recruited)
        {
            recruited = null;
            message = string.Empty;

            if (LivingCrewCount >= CrewCapacity)
            {
                message = Localization.T("log.recruit_full", LivingCrewCount, CrewCapacity);
                return false;
            }

            CrewDefinition next = Database.crew.FirstOrDefault(d => d != null && !usedCrewDefinitions.Contains(d));
            if (next == null)
            {
                message = Localization.T("log.recruit_none");
                return false;
            }

            recruited = AddCrew(next);
            if (Stats != null)
                Stats.CrewRecruited++;
            message = Localization.T("log.recruit", recruited.FullName);
            return true;
        }"""

new_recruit = """        public bool TryRecruitNext(out string message, out CrewMember recruited)
        {
            recruited = null;
            message = string.Empty;

            if (LivingCrewCount >= CrewCapacity)
            {
                message = Localization.T("log.recruit_full", LivingCrewCount, CrewCapacity);
                return false;
            }

            CrewDefinition next = Database != null && Database.crew != null
                ? Database.crew.FirstOrDefault(d => d != null && !usedCrewDefinitions.Contains(d))
                : null;

            if (next != null)
                recruited = AddCrew(next);
            else
                recruited = AddRandomCrew();

            if (Stats != null)
                Stats.CrewRecruited++;
            message = Localization.T("log.recruit", recruited.FullName);
            return true;
        }

        public CrewMember AddRandomCrew()
        {
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = CrewMember.CreateRandomCrew(Config, lib, Database != null ? Database.traits : null);
            Crew.Add(member);
            PendingCustomizationCrew.Enqueue(member);
            OnCrewRecruited?.Invoke(member);
            return member;
        }"""

text = text.replace(old_recruit, new_recruit)

with open('Assets/Scripts/Core/GameState.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated GameState.cs with procedural crew generation!")
