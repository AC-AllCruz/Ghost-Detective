using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }



    [Header("AudioSource")]
    [SerializeField] private AudioSource BGAudioSource;
    [SerializeField] private AudioSource PlayerAudioSource;
    [SerializeField] private AudioSource EnemyAudioSource;


    [Header("Enemy SFX Limit")]
    [SerializeField] private int maxConcurrentEnemySfx = 3;
    private int activeEnemySfxCount = 0;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        //หาค่าเสียงที่ตั้งค่าไว้
        float mainVolume = PlayerPrefs.GetFloat("BGVolume", 0.5f);
        SetMasterVolume(mainVolume);

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
        SetSFXVolume(sfxVolume);
    }

    //====== PlaySound ======
    public void PlayBGSound(AudioClip clip)
    {
        if (BGAudioSource == null) return;
        if (BGAudioSource.clip == clip && BGAudioSource.isPlaying) return; //ถ้าเกิดเพลงเล่นอยู่ แล้วเสียงเดิม ไม่รีสดาร์ท แต่ถ้าไปอีกฉากแล้วเป็นเสียงใหม่ จะเล่นเสียงใหม่

        BGAudioSource.clip = clip;
        BGAudioSource.loop = true;
        BGAudioSource.Play();

    }
    public void PlayPlayerSfxSound(AudioClip Sfx)
    {
        if (PlayerAudioSource != null) PlayerAudioSource.PlayOneShot(Sfx);
    }


    public void PlayEnemySfxSound(AudioClip sfx)
    {
        if (EnemyAudioSource != null) EnemyAudioSource.PlayOneShot(sfx);
    }


    public bool TryPlayEnemySfxSound(AudioClip sfx)
    {
        if (EnemyAudioSource == null || sfx == null) return false;
        if (activeEnemySfxCount >= maxConcurrentEnemySfx) return false;

        StartCoroutine(PlayEnemySfxRoutine(sfx));
        return true;
    }

    private IEnumerator PlayEnemySfxRoutine(AudioClip sfx)
    {
        activeEnemySfxCount++;
        EnemyAudioSource.PlayOneShot(sfx);
        yield return new WaitForSeconds(sfx.length);
        activeEnemySfxCount = Mathf.Max(0, activeEnemySfxCount - 1);
    }


    //====== SetVolume ======
    public void SetSFXVolume(float volume)
    {
        if (PlayerAudioSource != null) PlayerAudioSource.volume = volume;
        if (EnemyAudioSource != null) EnemyAudioSource.volume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }
    public void SetMasterVolume(float volume)
    {
        if (BGAudioSource != null) BGAudioSource.volume = volume;

        PlayerPrefs.SetFloat("BGVolume", volume);
        PlayerPrefs.Save();

    }


}
