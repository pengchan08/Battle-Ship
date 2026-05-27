using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    // Sound Manager Singletone
    public static SoundManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<SoundManager>();
            }

            return instance;
        }
    }

    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioSource sfxSource;

    public float masterVolumeSFX = 1f;
    public float masterVolumeBGM = 1f;

    [SerializeField]
    private AudioClip mainBgmAudioClip; //BGM for Main Scene

    [SerializeField]
    private AudioClip battleBgmAudioClip; //BGM for Battle Scene

    [SerializeField]
    private AudioClip[] sfxAudioClips; // Effect sounds

    Dictionary<string, AudioClip> audioClipsDic = new Dictionary<string, AudioClip>(); // Use Dictionary to manage Key, Value for AudioClip

    private void Awake()
    {
        if (Instance != this)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);

        bgmSource = GameObject.Find("BGMSource").GetComponent<AudioSource>();
        sfxSource = GameObject.Find("SFXSource").GetComponent<AudioSource>();

        foreach (AudioClip audioclip in sfxAudioClips)
        {
            audioClipsDic.Add(audioclip.name, audioclip);
        }
    }

    // Play SFX Sound : name, volume
    public void PlaySFXSound(string name, float volume = 1f)
    {
        if (audioClipsDic.ContainsKey(name) == false)
        {
            Debug.Log(name + " is not Contained audioClipsDic");
            return;
        }
        sfxSource.PlayOneShot(audioClipsDic[name], volume * masterVolumeSFX);
    }

    // Play BGM Sound : volume
    public void PlayBGMSound(string bgmName, float volume = 1f)
    {
        bgmSource.loop = true; // set loop option for continuous playing
        bgmSource.volume = volume * masterVolumeBGM;

        Debug.Log("bgmName = "+bgmName);

        // Play BGM sound according to the bgmName
        if (bgmName == "Main")
        {
            Debug.Log("PlayBGMSound / Main");
            bgmSource.clip = mainBgmAudioClip;
            bgmSource.Play();
        }
        else if (bgmName == "Battle")
        {
            Debug.Log("PlayBGMSound / Battle");
            bgmSource.clip = battleBgmAudioClip;
            bgmSource.Play();
        }
    }
        // Play BGM sound according to the current Scene.
        // if (SceneManager.GetActiveScene().name == "Main")
        // {
        //     Debug.Log("PlayBGMSound / Main");
        //     bgmSource.clip = mainBgmAudioClip;
        //     bgmSource.Play();
        // }
        // else if (SceneManager.GetActiveScene().name == "Battle")
        // {
        //     Debug.Log("PlayBGMSound / Battle");
        //     bgmSource.clip = battleBgmAudioClip;
        //     bgmSource.Play();
        // }
    //}
}