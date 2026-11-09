with open('Assets/Scripts/Core/GameState.cs', 'r', encoding='utf-8') as f:
    text = f.read()

old_block = """        public bool TryRecruitNext(out string message)
        {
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

            AddCrew(next);
            if (Stats != null)
                Stats.CrewRecruited++;
            message = Localization.T("log.recruit", next.FullName);
            return true;
        }

        public void AddCrew(CrewDefinition definition)
        {
            if (definition == null)
                return;

            usedCrewDefinitions.Add(definition);
            Crew.Add(new CrewMember(definition, Config));
        }"""

new_block = """        public bool TryRecruitNext(out string message)
        {
            return TryRecruitNext(out message, out _);
        }

        public bool TryRecruitNext(out string message, out CrewMember recruited)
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
        }

        public CrewMember AddCrew(CrewDefinition definition)
        {
            if (definition == null)
                return null;

            usedCrewDefinitions.Add(definition);
            CharacterCustomizationLibrary lib = Database != null ? Database.characterLibrary : null;
            CrewMember member = new CrewMember(definition, Config, lib);
            Crew.Add(member);
            return member;
        }"""

# Normalize \r\n to match
if old_block in text:
    text = text.replace(old_block, new_block, 1)
    print("Replaced with LF/CRLF")
elif old_block.replace('\n', '\r\n') in text:
    text = text.replace(old_block.replace('\n', '\r\n'), new_block.replace('\n', '\r\n'), 1)
    print("Replaced with CRLF")
else:
    print("Target not found directly, trying line-by-line")

with open('Assets/Scripts/Core/GameState.cs', 'w', encoding='utf-8') as f:
    f.write(text)
print("Updated GameState.cs")
