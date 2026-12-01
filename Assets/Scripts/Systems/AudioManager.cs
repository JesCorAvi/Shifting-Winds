using UnityEngine;

namespace ShiftingWinds
{
    public enum MusicTrack
    {
        None,
        MainMenu,
        Gameplay,
        Expedition
    }

    /// <summary>
    /// Gestor central de audio: música/ambiente, SFX one-shot, loops de fauna y volúmenes persistentes.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public const string MasterPrefKey = "Settings.Volume.Master";
        public const string MusicPrefKey = "Settings.Volume.Music";
        public const string SfxPrefKey = "Settings.Volume.SFX";

        private SoundBank bank;
        private AudioSource musicSource;
        private AudioSource ambienceSource;
        private AudioSource sfxSource;
        private AudioSource bugLoopSource;

        private MusicTrack currentMusicTrack = MusicTrack.None;
        private MusicTrack targetMusicTrack = MusicTrack.None;
        private float musicFade = 1f;
        private float savedGameplayPlaybackTime = 0f;

        private float masterVolume = 0.8f;
        private float musicVolume = 0.7f;
        private float sfxVolume = 0.9f;

        // Diagnóstico WebGL: ?nomusic=1 desactiva la carga de pistas de música
        // para medir cuánta memoria aportan al heap.
        private bool musicDisabled;

        private int lastSelectIdx = -1;
        private int lastAssignIdx = -1;
        private int lastDeathIdx = -1;
        private int lastHarpoonHitIdx = -1;

        public static AudioManager EnsureInstance()
        {
            if (!Application.isPlaying)
                return null;

            if (Instance != null)
                return Instance;

            GameObject go = new GameObject("AudioManager");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<AudioManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicDisabled = (Application.absoluteURL ?? string.Empty).Contains("nomusic=1");
            bank = Resources.Load<SoundBank>("SoundBank");

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;

            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = false;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;

            bugLoopSource = gameObject.AddComponent<AudioSource>();
            bugLoopSource.loop = true;
            bugLoopSource.playOnAwake = false;

            LoadVolumesFromPrefs();
            StartAmbienceIfReady();
        }

        public void LoadVolumesFromPrefs()
        {
            masterVolume = PlayerPrefs.GetFloat(MasterPrefKey, 0.8f);
            musicVolume = PlayerPrefs.GetFloat(MusicPrefKey, 0.7f);
            sfxVolume = PlayerPrefs.GetFloat(SfxPrefKey, 0.9f);
            ApplyVolumes();
        }

        public void SetMasterVolume(float val)
        {
            masterVolume = Mathf.Clamp01(val);
            PlayerPrefs.SetFloat(MasterPrefKey, masterVolume);
            ApplyVolumes();
        }

        public void SetMusicVolume(float val)
        {
            musicVolume = Mathf.Clamp01(val);
            PlayerPrefs.SetFloat(MusicPrefKey, musicVolume);
            ApplyVolumes();
        }

        public void SetSfxVolume(float val)
        {
            sfxVolume = Mathf.Clamp01(val);
            PlayerPrefs.SetFloat(SfxPrefKey, sfxVolume);
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            AudioListener.volume = masterVolume;
            if (musicSource != null)
                musicSource.volume = musicVolume * musicFade;
            if (ambienceSource != null)
                ambienceSource.volume = sfxVolume * 0.28f;
            if (sfxSource != null)
                sfxSource.volume = sfxVolume;
            if (bugLoopSource != null)
                bugLoopSource.volume = sfxVolume * 0.55f;
        }

        private void Update()
        {
            if (musicSource == null || bank == null)
                return;

            if (targetMusicTrack != currentMusicTrack)
            {
                musicFade = Mathf.MoveTowards(musicFade, 0f, Time.unscaledDeltaTime * 2.2f);
                if (musicFade <= 0.001f)
                {
                    if (currentMusicTrack == MusicTrack.Gameplay && musicSource.clip != null &&
                        musicSource.clip.loadState == AudioDataLoadState.Loaded && musicSource.isPlaying)
                        savedGameplayPlaybackTime = musicSource.time;

                    MemoryTrace.Mark($"Music switch {currentMusicTrack}->{targetMusicTrack}");
                    currentMusicTrack = targetMusicTrack;
                    AudioClip nextClip = GetClipForTrack(currentMusicTrack);
                    if (nextClip != null)
                    {
                        EnsureClipLoaded(nextClip);
                        musicSource.clip = nextClip;
                        musicSource.Play();
                        if (currentMusicTrack == MusicTrack.Gameplay && savedGameplayPlaybackTime > 0f &&
                            nextClip.loadState == AudioDataLoadState.Loaded)
                            musicSource.time = Mathf.Clamp(savedGameplayPlaybackTime, 0f, Mathf.Max(0f, nextClip.length - 0.05f));
                    }
                    else
                    {
                        musicSource.Stop();
                    }

                    // Importante para WebGL: no llamar a UnloadAudioData() sobre la pista
                    // anterior. Unity WebGL decodifica el OGG completo a float32 y, tras
                    // descargarlo, el siguiente Play() vuelve a decodificar otra copia
                    // (el bucle de gameplay son ~139 MB ya en mono). Las pistas se
                    // mantienen cargadas y se reutilizan durante toda la sesión.
                    MemoryTrace.Mark($"Music switch done {currentMusicTrack}");
                }
                musicSource.volume = musicVolume * musicFade;
            }
            else if (musicFade < 1f)
            {
                musicFade = Mathf.MoveTowards(musicFade, 1f, Time.unscaledDeltaTime * 1.8f);
                musicSource.volume = musicVolume * musicFade;
            }
        }

        public static void SetMusicTrack(MusicTrack track)
        {
            AudioManager mgr = EnsureInstance();
            if (mgr == null || mgr.targetMusicTrack == track)
                return;

            mgr.targetMusicTrack = track;
            if (mgr.currentMusicTrack == MusicTrack.None && mgr.musicSource != null && !mgr.musicSource.isPlaying)
            {
                mgr.currentMusicTrack = track;
                mgr.musicFade = 0f;
                AudioClip clip = mgr.GetClipForTrack(track);
                if (clip != null)
                {
                    EnsureClipLoaded(clip);
                    mgr.musicSource.clip = clip;
                    mgr.musicSource.volume = 0f;
                    mgr.musicSource.Play();
                }
            }
        }

        /// <summary>
        /// Carga una sola vez el PCM de la pista. En WebGL, AudioClip.UnloadAudioData()
        /// seguido de Play() provoca una nueva decodificación completa del OGG; por eso
        /// las pistas se mantienen cargadas y se reutilizan.
        /// </summary>
        private static void EnsureClipLoaded(AudioClip clip)
        {
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();
        }

        /// <summary>
        /// Estado de audio para la sonda de diagnóstico de WebGL.
        /// </summary>
        public string DebugMusicInfo
        {
            get
            {
                string clipName = musicSource != null && musicSource.clip != null ? musicSource.clip.name : "none";
                string state = musicSource != null && musicSource.clip != null ? musicSource.clip.loadState.ToString() : "none";
                bool playing = musicSource != null && musicSource.isPlaying;
                return $"{currentMusicTrack}->{targetMusicTrack} clip={clipName} state={state} playing={playing} disabled={musicDisabled}";
            }
        }

        private AudioClip GetClipForTrack(MusicTrack track)
        {
            if (musicDisabled) return null;
            if (bank == null) return null;
            switch (track)
            {
                case MusicTrack.MainMenu: return bank.bgmMainMenu;
                case MusicTrack.Gameplay: return bank.bgmGameplayLoop;
                case MusicTrack.Expedition: return bank.bgmGameplayTension;
                default: return null;
            }
        }

        private void StartAmbienceIfReady()
        {
            if (bank == null || bank.ambSkyWindLoop == null || ambienceSource == null)
                return;

            if (ambienceSource.clip != bank.ambSkyWindLoop)
                ambienceSource.clip = bank.ambSkyWindLoop;

            if (!ambienceSource.isPlaying)
                ambienceSource.Play();
        }

        public static void PlayUiClick() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.uiBtnClick, 0.75f, 0.03f); }
        public static void PlayErrorBlocked() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.uiErrorBlocked, 0.9f, 0f); }
        public static void PlayEventOpen() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.uiEventOpen, 0.9f, 0f); }
        public static void PlayEventResolve() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.uiEventResolve, 0.9f, 0.03f); }
        public static void PlayWindShiftBanner() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.uiWindShiftBanner, 0.9f, 0f); }

        public static void PlayRoomBuild() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxRoomBuild, 0.95f, 0.03f); }
        public static void PlayRepairHit() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxRepairHit, 0.9f, 0.05f); }
        public static void PlayRoomBreakdownAlert() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxRoomBreakdownAlert, 0.95f, 0f); }
        public static void PlayShipSetSail()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr == null) return;
            mgr.PlayOneShot(mgr.bank?.sfxShipSetSail, 0.95f, 0f);
            mgr.PlayOneShot(mgr.bank?.sfxSailsOpen, 0.75f, 0f);
        }

        public static void PlayShipArriveLand()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr == null) return;
            mgr.PlayOneShot(mgr.bank?.sfxShipArriveLand, 0.95f, 0f);
            mgr.PlayOneShot(mgr.bank?.sfxSailsClose, 0.75f, 0f);
        }

        public static void PlaySailsOpen() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxSailsOpen, 0.85f, 0.03f); }
        public static void PlaySailsClose() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxSailsClose, 0.85f, 0.03f); }
        public static void PlayLootReceived() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxLootReceived, 0.95f, 0f); }
        public static void PlayCrewFightStart() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxCrewFightStart, 0.95f, 0f); }

        public static void PlayCrewSelect()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr != null) mgr.PlayRandomOneShot(mgr.bank?.sfxCrewSelect, ref mgr.lastSelectIdx, 0.85f, 0.04f);
        }

        public static void PlayCrewAssign()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr != null) mgr.PlayRandomOneShot(mgr.bank?.sfxCrewAssign, ref mgr.lastAssignIdx, 0.9f, 0.04f);
        }

        public static void PlayCrewDeath()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr != null) mgr.PlayRandomOneShot(mgr.bank?.sfxCrewDeath, ref mgr.lastDeathIdx, 0.95f, 0.02f);
        }

        public static void PlayHarpoonLaunch() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxHarpoonLaunch, 0.95f, 0.03f); }
        public static void PlayHarpoonMiss() { AudioManager mgr = EnsureInstance(); if (mgr != null) mgr.PlayOneShot(mgr.bank?.sfxHarpoonMiss, 0.9f, 0.03f); }

        public static void PlayHarpoonHit()
        {
            AudioManager mgr = EnsureInstance();
            if (mgr != null) mgr.PlayRandomOneShot(mgr.bank?.sfxHarpoonHit, ref mgr.lastHarpoonHitIdx, 0.95f, 0.04f);
        }

        public static void SetBugFlyLoopActive(bool active)
        {
            AudioManager mgr = EnsureInstance();
            if (mgr == null || mgr.bugLoopSource == null || mgr.bank == null || mgr.bank.sfxBugFlyLoop == null)
                return;

            if (active)
            {
                if (mgr.bugLoopSource.clip != mgr.bank.sfxBugFlyLoop)
                    mgr.bugLoopSource.clip = mgr.bank.sfxBugFlyLoop;
                if (!mgr.bugLoopSource.isPlaying)
                    mgr.bugLoopSource.Play();
            }
            else if (mgr.bugLoopSource.isPlaying)
            {
                mgr.bugLoopSource.Stop();
            }
        }

        private void PlayOneShot(AudioClip clip, float volumeScale, float pitchJitter)
        {
            if (clip == null || sfxSource == null)
                return;

            sfxSource.pitch = pitchJitter > 0f ? 1f + Random.Range(-pitchJitter, pitchJitter) : 1f;
            sfxSource.PlayOneShot(clip, volumeScale);
        }

        private void PlayRandomOneShot(AudioClip[] clips, ref int lastIndex, float volumeScale, float pitchJitter)
        {
            if (clips == null || clips.Length == 0)
                return;

            int idx = clips.Length == 1 ? 0 : Random.Range(0, clips.Length);
            if (clips.Length > 1 && idx == lastIndex)
                idx = (idx + 1) % clips.Length;
            lastIndex = idx;

            PlayOneShot(clips[idx], volumeScale, pitchJitter);
        }
    }
}
