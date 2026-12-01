using System;
using System.Collections.Generic;

namespace ShiftingWinds
{
    /// <summary>
    /// Localización centralizada. El inglés es el idioma por defecto y el español
    /// queda incluido como segundo idioma. Los textos se pueden sobrescribir con
    /// el asset LocalizationDatabase sin tocar código.
    /// </summary>
    public static partial class Localization
    {
        public static GameLanguage CurrentLanguage { get; private set; } = GameLanguage.English;
        public static event Action LanguageChanged;

        private static readonly Dictionary<string, LocalizationEntry> entries = new Dictionary<string, LocalizationEntry>();

        // Etiquetas de sistema que deben seguir a la build aunque el asset de
        // localización venga de una fase anterior.
        private static readonly HashSet<string> SystemKeys = new HashSet<string>
        {
            "ui.phase",
            "ui.help",
            "ui.debug.title",
            "log.hint",
            "menu.title",
            "menu.subtitle",
            "menu.tagline",
            "menu.new_game",
            "menu.new_game_sub",
            "menu.continue",
            "menu.settings",
            "menu.settings_sub",
            "menu.credits",
            "menu.credits_sub",
            "credits.title",
            "credits.back",
            "menu.quit",
            "menu.quit_sub",
            "menu.no_save",
            "menu.save_info",
            "menu.version",
            "menu.quick_lang",
            "settings.title",
            "settings.language",
            "settings.master_volume",
            "settings.music_volume",
            "settings.sfx_volume",
            "settings.fullscreen",
            "settings.reset_tutorials",
            "settings.reset_tutorials_done",
            "settings.close",
            "pause.title",
            "pause.resume",
            "pause.save",
            "pause.load",
            "pause.settings",
            "pause.main_menu",
            "pause.quit",
            "pause.saved_toast",
            "pause.loaded_toast",
            "pause.return_confirm",
            "ui.menu_button",
            "slots.title_manage",
            "slots.title_load",
            "slots.title_save",
            "slots.title_new",
            "slots.subtitle_load",
            "slots.subtitle_save",
            "slots.subtitle_new",
            "slots.active_indicator",
            "slots.active_prefix",
            "slots.slot_header",
            "slots.active_badge",
            "slots.empty",
            "slots.empty_desc",
            "slots.btn_load",
            "slots.btn_save",
            "slots.btn_overwrite",
            "slots.btn_new",
            "slots.btn_delete",
            "slots.close",
            "slots.meta_format",
            "slots.toast_saved",
            "slots.toast_loaded",
            "slots.toast_deleted",
            "slots.toast_autosave",
            "slots.autosave_toast",
            "slots.slot_format",
            "map.node.oceano_este.name",
            "map.node.oceano_este.desc",
            "custom.editor.role_default",
            "embark.random",
            "embark.no_traits",
            "embark.crew_member",
            "custom.prompt.title",
            "custom.prompt.subtitle",
            "custom.prompt.skip",
            "custom.prompt.edit",
            "embark.title",
            "embark.subtitle",
            "embark.ship_label",
            "embark.launch",
            "embark.traits_section",
            "embark.traits_hint",
            "custom.editor.body_section",
            "custom.editor.skin_tone",
            "custom.editor.hair_section",
            "custom.editor.face_section",
            "custom.editor.eyes",
            "custom.editor.eyebrows",
            "custom.editor.outfit_section",
            "custom.editor.top_outfit",
            "custom.editor.bottom_outfit",
            "custom.editor.cloth_primary",
            "custom.editor.cloth_secondary",
            "custom.picker.open",
            "custom.picker.done",
            "assignment.expedition",
            "log.loot_dispatched",
            "log.expedition_progress",
            "log.cannot_takeoff_expedition",
            "ui.map.tooltip.loot",
            "ui.map.cannot_takeoff_tooltip",
            "ui.help.subtitle",
            "ui.help.body",
            "tutorial.welcome.subtitle",
            "tutorial.topbar.obj",
            "tutorial.topbar.desc",
            "tutorial.camera.desc",
            "tutorial.crew.title",
            "tutorial.crew.desc",
            "tutorial.jobs.desc",
            "tutorial.jobs.obj",
            "tutorial.rooms.title",
            "tutorial.rooms.desc",
            "tutorial.rooms.obj",
            "tutorial.map.desc",
            "tutorial.map.obj",
            "tutorial.expeditions.title",
            "tutorial.expeditions.desc",
            "tutorial.expeditions.obj",
            "ui.gameover.title",
            "ui.gameover.turns",
            "ui.gameover.summary",
            "ui.gameover.score",
            "ui.gameover.new_best",
            "ui.gameover.restart",
            "ui.gameover.ended",
            "ui.room.food_status",
            "ui.room.repair_status",
            "ui.room.recreation_status",
            "ui.tooltip.mast_effect_full",
            "room.beds.name",
            "room.beds.desc",
            "room.kitchen.desc",
            "room.workshop.desc",
            "room.recreation.desc",
            "room.mast.desc",
            "room.crow_nest.desc",
            "trait.Optimista.desc",
            "trait.Pesimista.desc"
        };

        static Localization()
        {
            ResetToDefaults();
        }

        public static void Initialize(LocalizationDatabase database)
        {
            ResetToDefaults();

            if (database == null || database.entries == null)
                return;

            foreach (LocalizationEntry entry in database.entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.key))
                    continue;

                entries[entry.key] = entry;
            }

            ApplySystemDefaults();
        }

        private static void ApplySystemDefaults()
        {
            foreach (LocalizationEntry entry in GetDefaultEntries())
            {
                if (entry != null && SystemKeys.Contains(entry.key))
                    entries[entry.key] = entry;
            }
        }

        public static void SetLanguage(GameLanguage language)
        {
            if (CurrentLanguage == language)
                return;

            CurrentLanguage = language;
            LanguageChanged?.Invoke();
        }

        public static string T(string key, params object[] args)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (!entries.TryGetValue(key, out LocalizationEntry entry))
                return args != null && args.Length > 0 ? SafeFormat(key, args) : key;

            string value = CurrentLanguage == GameLanguage.Spanish ? entry.spanish : entry.english;
            if (string.IsNullOrEmpty(value))
                value = string.IsNullOrEmpty(entry.english) ? entry.spanish : entry.english;
            if (string.IsNullOrEmpty(value))
                value = key;

            return args != null && args.Length > 0 ? SafeFormat(value, args) : value;
        }

        public static bool TryGetEntry(string key, out string english, out string spanish)
        {
            if (!string.IsNullOrEmpty(key) && entries.TryGetValue(key, out LocalizationEntry entry))
            {
                english = entry.english;
                spanish = entry.spanish;
                return true;
            }
            english = null;
            spanish = null;
            return false;
        }

        public static void SetEntry(string key, string english, string spanish)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (entries.TryGetValue(key, out LocalizationEntry existing))
            {
                existing.english = english;
                existing.spanish = spanish;
            }
            else
            {
                entries[key] = new LocalizationEntry { key = key, english = english, spanish = spanish };
            }
        }

        public static List<LocalizationEntry> GetDefaultEntries()
        {
            List<LocalizationEntry> list = new List<LocalizationEntry>();
            AddDefaultUIEntries(list);
            AddDefaultGameplayEntries(list);
            AddDefaultTutorialEntries(list);
            return list;
        }

        private static void ResetToDefaults()
        {
            entries.Clear();
            foreach (LocalizationEntry entry in GetDefaultEntries())
                entries[entry.key] = entry;
        }

        private static LocalizationEntry E(string key, string english, string spanish)
        {
            return new LocalizationEntry { key = key, english = english, spanish = spanish };
        }

        private static string SafeFormat(string value, object[] args)
        {
            try
            {
                return string.Format(value, args);
            }
            catch (FormatException)
            {
                return value;
            }
        }
    }
}
