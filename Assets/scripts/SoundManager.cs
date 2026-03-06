using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Range(0f, 1f)]
    public float AudioVolume = 1f;

    [SerializeField] private AudioSource[] BackgroundMusic;

    [SerializeField] private AudioClip GameFinished;
    [SerializeField] private AudioClip GameBegin;
    [SerializeField] private AudioClip GameWon;
    [SerializeField] private AudioClip GameLost;
    [SerializeField] private AudioClip StudentCopying;
    [SerializeField] private AudioClip StudentCaught;
    [SerializeField] private AudioClip ItemGiven;
    [SerializeField] private AudioClip ItemPickedup;

    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        sfxSource = gameObject.AddComponent<AudioSource>();
    }

    public void SetVolume(float volume)
    {
        AudioVolume = Mathf.Clamp01(volume);
        sfxSource.volume = AudioVolume;

        foreach (var music in BackgroundMusic)
            if (music != null) music.volume = AudioVolume;
    }

    public void PlayBackgroundMusic(int index)
    {
        if (index < 0 || index >= BackgroundMusic.Length) return;

        StopAllBackgroundMusic();
        BackgroundMusic[index].volume = AudioVolume;
        BackgroundMusic[index].loop = true;
        BackgroundMusic[index].Play();
    }

    public void StopAllBackgroundMusic()
    {
        foreach (var music in BackgroundMusic)
            if (music != null) music.Stop();
    }

    public void PlayGameBegin() => PlayClip(GameBegin);
    public void PlayGameFinished() => PlayClip(GameFinished);
    public void PlayGameWon() => PlayClip(GameWon);
    public void PlayGameLost() => PlayClip(GameLost);
    public void PlayStudentCopying() => PlayClip(StudentCopying);
    public void PlayStudentCaught() => PlayClip(StudentCaught);
    public void PlayItemGiven() => PlayClip(ItemGiven);
    public void PlayItemPickedup() => PlayClip(ItemPickedup);

    public void PlayClip(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, AudioVolume);
    }
}