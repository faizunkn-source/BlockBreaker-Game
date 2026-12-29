
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip menuBGM;
    [SerializeField] private AudioClip gameplayBGM;

    [Header("Volume BGM")]
    [Range(0f, 1f)]
    [SerializeField] private float bgmVolume = 0.35f;

    [Header("SFX Volume Global")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.8f;

    [System.Serializable]
    public class SFXSetting
    {
        public AudioClip clip;

        [Range(0f, 1f)]
        public float volume = 0.8f;
    }

    [Header("Sound Effect Gameplay")]
    [SerializeField] private SFXSetting ballBounce;
    [SerializeField] private SFXSetting brickHit;
    [SerializeField] private SFXSetting brickBreak;
    [SerializeField] private SFXSetting ballFall;
    [SerializeField] private SFXSetting waveComplete;
    [SerializeField] private SFXSetting upgradeSelect;
    [SerializeField] private SFXSetting gameOver;

    [Header("Sound Effect Button")]
    [SerializeField] private SFXSetting buttonClick;
    [SerializeField] private SFXSetting buttonHover;
    [SerializeField] private SFXSetting buttonPlay;
    [SerializeField] private SFXSetting buttonBack;

    [Header("Nama Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;

        sfxSource.playOnAwake = false;

        bgmSource.volume = bgmVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlaySceneBGM(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlaySceneBGM(scene.name);
    }

    private void PlaySceneBGM(string sceneName)
    {
        AudioClip clip = sceneName == mainMenuSceneName
            ? menuBGM
            : gameplayBGM;

        if (clip == null)
            return;

        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    private void PlaySFX(SFXSetting setting)
    {
        if (setting == null || setting.clip == null)
            return;

        float finalVolume = sfxVolume * setting.volume;

        sfxSource.PlayOneShot(
            setting.clip,
            finalVolume
        );
    }

    // GAMEPLAY SFX
    public void PlayBallBounce() => PlaySFX(ballBounce);
    public void PlayBrickHit() => PlaySFX(brickHit);
    public void PlayBrickBreak() => PlaySFX(brickBreak);
    public void PlayBallFall() => PlaySFX(ballFall);
    public void PlayWaveComplete() => PlaySFX(waveComplete);
    public void PlayUpgradeSelect() => PlaySFX(upgradeSelect);
    public void PlayGameOver() => PlaySFX(gameOver);

    // BUTTON SFX
    public void PlayButtonClick() => PlaySFX(buttonClick);
    public void PlayButtonHover() => PlaySFX(buttonHover);
    public void PlayButtonPlay() => PlaySFX(buttonPlay);
    public void PlayButtonBack() => PlaySFX(buttonBack);

    // GLOBAL VOLUME
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }
}
