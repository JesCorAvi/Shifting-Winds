using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Banco centralizado de clips de audio para Shifting Winds.
    /// Se auto-puebla desde Assets/Sonidos mediante SoundBankSyncEditor y se carga desde Resources.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundBank", menuName = "Shifting Winds/Sound Bank")]
    public class SoundBank : ScriptableObject
    {
        [Header("Music")]
        public AudioClip bgmMainMenu;
        public AudioClip bgmGameplayLoop;
        public AudioClip bgmGameplayTension;

        [Header("UI")]
        public AudioClip uiBtnClick;
        public AudioClip uiErrorBlocked;
        public AudioClip uiEventOpen;
        public AudioClip uiEventResolve;
        public AudioClip uiWindShiftBanner;

        [Header("Ambience")]
        public AudioClip ambSkyWindLoop;

        [Header("Ship & Rooms")]
        public AudioClip sfxRoomBuild;
        public AudioClip sfxRepairHit;
        public AudioClip sfxRoomBreakdownAlert;
        public AudioClip sfxShipSetSail;
        public AudioClip sfxShipArriveLand;
        public AudioClip sfxSailsOpen;
        public AudioClip sfxSailsClose;

        [Header("Crew (Randomized)")]
        public AudioClip[] sfxCrewSelect;
        public AudioClip[] sfxCrewAssign;
        public AudioClip[] sfxCrewDeath;
        public AudioClip sfxCrewFightStart;

        [Header("Harpoon Hunt & Fauna")]
        public AudioClip sfxBugFlyLoop;
        public AudioClip sfxHarpoonLaunch;
        public AudioClip[] sfxHarpoonHit;
        public AudioClip sfxHarpoonMiss;

        [Header("Expeditions & Loot")]
        public AudioClip sfxLootReceived;
    }
}
