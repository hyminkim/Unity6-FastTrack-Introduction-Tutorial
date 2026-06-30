using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmPlayer;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] audioClips; // 오디오 클립 배열
    // string으로 받아서 사용 + 클립 자체를 인자로 받아서 사용

    private Dictionary<string, AudioClip> soundDict;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        soundDict = new Dictionary<string, AudioClip>();
        bgmPlayer.loop = true;

        foreach(AudioClip clip in audioClips)
            soundDict[clip.name] = clip;
    }

    public void PlaySFX(AudioClip clip) 
    {
        sfxSource.PlayOneShot(clip);
    }
    public void PlaySFX(string clipname) 
    {
        if(soundDict.TryGetValue(clipname, out var clip)) sfxSource.PlayOneShot(clip);
    }

    public void PlayBGM(string clipname)
    {
        if(soundDict.TryGetValue(clipname, out var clip))
            if(bgmPlayer.clip != clip)
            {
                bgmPlayer.clip = clip;
                bgmPlayer.Play();
                Debug.Log("재생");
            }
    }

    public void StopMusic() 
    { 
        bgmPlayer.Stop(); 
    }

}
