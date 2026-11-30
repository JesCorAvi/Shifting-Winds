using System.IO;
using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Crea y actualiza Assets/Resources/SoundBank.asset con todos los clips de Assets/Sonidos.
    /// </summary>
    public static class SoundBankSyncEditor
    {
        private const string SoundBankPath = "Assets/Resources/SoundBank.asset";

        [MenuItem("Shifting Winds/Sincronizar SoundBank (Audio)")]
        public static void SyncSoundBank()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            SoundBank bank = AssetDatabase.LoadAssetAtPath<SoundBank>(SoundBankPath);
            if (bank == null)
            {
                bank = ScriptableObject.CreateInstance<SoundBank>();
                AssetDatabase.CreateAsset(bank, SoundBankPath);
            }

            bank.bgmMainMenu = LoadClip("Assets/Sonidos/Music/bgm_main_menu.ogg");
            bank.bgmGameplayLoop = LoadClip("Assets/Sonidos/Music/bgm_gameplay_loop.ogg");
            bank.bgmGameplayTension = LoadClip("Assets/Sonidos/Music/bgm_gameplay_tension.ogg");

            bank.uiBtnClick = LoadClip("Assets/Sonidos/UI/ui_btn_click.wav");
            bank.uiErrorBlocked = LoadClip("Assets/Sonidos/UI/ui_error_blocked.wav");
            bank.uiEventOpen = LoadClip("Assets/Sonidos/UI/ui_event_open.wav");
            bank.uiEventResolve = LoadClip("Assets/Sonidos/UI/ui_event_resolve.wav");
            bank.uiWindShiftBanner = LoadClip("Assets/Sonidos/Situations/Viento/ui_wind_shift_banner.wav");

            bank.ambSkyWindLoop = LoadClip("Assets/Sonidos/Situations/Viento/amb_sky_wind_loop.wav");

            bank.sfxRoomBuild = LoadClip("Assets/Sonidos/Boat/sfx_room_build.wav");
            bank.sfxRepairHit = LoadClip("Assets/Sonidos/Boat/sfx_repair_hit.wav");
            bank.sfxRoomBreakdownAlert = LoadClip("Assets/Sonidos/Boat/Habitaciones/sfx_room_breakdown_alert.wav");
            bank.sfxShipSetSail = LoadClip("Assets/Sonidos/Boat/sfx_ship_set_sail.wav");
            bank.sfxShipArriveLand = LoadClip("Assets/Sonidos/Boat/sfx_ship_arrive_land.wav");
            bank.sfxSailsOpen = LoadClip("Assets/Sonidos/Boat/Sails/sfx_sails_open.wav");
            bank.sfxSailsClose = LoadClip("Assets/Sonidos/Boat/Sails/sfx_sails_close.wav");

            bank.sfxCrewSelect = LoadClips(
                "Assets/Sonidos/Crew/sfx_crew_select_1.wav",
                "Assets/Sonidos/Crew/sfx_crew_select_2.wav");

            bank.sfxCrewAssign = LoadClips(
                "Assets/Sonidos/Crew/sfx_crew_assign_1.wav",
                "Assets/Sonidos/Crew/sfx_crew_assign_2_1.wav");

            bank.sfxCrewDeath = LoadClips(
                "Assets/Sonidos/Crew/sfx_crew_death_1.wav",
                "Assets/Sonidos/Crew/sfx_crew_death_2.wav",
                "Assets/Sonidos/Crew/sfx_crew_death_3.wav",
                "Assets/Sonidos/Crew/sfx_crew_death_4.wav");

            bank.sfxCrewFightStart = LoadClip("Assets/Sonidos/Situations/sfx_crew_fight_start.wav");

            bank.sfxBugFlyLoop = LoadClip("Assets/Sonidos/Ants/sfx_bug_fly.wav");
            bank.sfxHarpoonLaunch = LoadClip("Assets/Sonidos/Situations/Hapoon/sfx_harpoon_launch.wav");
            bank.sfxHarpoonHit = LoadClips(
                "Assets/Sonidos/Situations/Hapoon/sfx_harpoon_hit_1.wav",
                "Assets/Sonidos/Situations/Hapoon/sfx_harpoon_hit_2.wav");
            bank.sfxHarpoonMiss = LoadClip("Assets/Sonidos/Situations/Hapoon/sfx_harpoon_miss.wav");

            bank.sfxLootReceived = LoadClip("Assets/Sonidos/Situations/sfx_loot_recieved.wav");

            EditorUtility.SetDirty(bank);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SoundBankSyncEditor] SoundBank actualizado correctamente en " + SoundBankPath);
        }

        private static AudioClip LoadClip(string path)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null && File.Exists(path))
                Debug.LogWarning($"[SoundBankSyncEditor] No se pudo cargar AudioClip en {path}");
            return clip;
        }

        private static AudioClip[] LoadClips(params string[] paths)
        {
            var list = new System.Collections.Generic.List<AudioClip>();
            foreach (string p in paths)
            {
                AudioClip c = LoadClip(p);
                if (c != null) list.Add(c);
            }
            return list.ToArray();
        }
    }
}
