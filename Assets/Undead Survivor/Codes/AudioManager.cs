using UnityEngine;

/// <summary>
/// Singleton managing looping background music, high-pass pause effects, and multi-channel SFX playback.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("# BGM")]
    public AudioClip bgmClip;
    public float bgmVolume;
    AudioSource bgmPlayer;
    AudioHighPassFilter bgmEffect;

    [Header("# SFX")]
    public AudioClip[] sfxClips;
    public float sfxVolume;
    public int channels;
    AudioSource[] sfxPlayer;
    int channelIndex;

    public enum Sfx
    {
        Dead, Hit, LevelUp = 3, Lose, Melee, Range = 7, Select, Win
    }

    void Awake()
    {
        instance = this;
        Init();
    }

    void Init()
    {
        GameObject bgmObject = new GameObject("BGMPlayer");
        bgmObject.transform.parent = transform;
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.clip = bgmClip;
        // 空引用防护：主摄像机或滤波组件可能不存在
        bgmEffect = Camera.main != null ? Camera.main.GetComponent<AudioHighPassFilter>() : null;

        GameObject sfxObject = new GameObject("SFXPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayer = new AudioSource[channels];

        for (int index = 0; index < sfxPlayer.Length; index++)
        {
            sfxPlayer[index] = sfxObject.AddComponent<AudioSource>();
            sfxPlayer[index].playOnAwake = false;
            sfxPlayer[index].bypassListenerEffects = true;
            sfxPlayer[index].volume = sfxVolume;
        }

    }

    /// <summary>Starts or stops the looping background music track.</summary>
    /// <param name="isPlay">True to play BGM; false to stop it.</param>
    public void PlayBgm(bool isPlay)
    {
        if (isPlay)
        {
            bgmPlayer.Play();
        }
        else
        {
            bgmPlayer.Stop();
        }
    }

    /// <summary>Toggles the high-pass filter on the background music during level-up pauses.</summary>
    /// <param name="isPlay">True to enable the filter; false to disable it.</param>
    public void EffectBgm(bool isPlay)
    {
        bgmEffect.enabled = isPlay;
    }

    /// <summary>Plays a sound effect on the next available audio channel.</summary>
    /// <param name="sfx">Sound effect identifier.</param>
    public void PlaySfx(Sfx sfx)
    {
        for (int index = 0; index < sfxPlayer.Length; index++)
        {
            int loopIndex = (channelIndex + index) % sfxPlayer.Length;
            if (sfxPlayer[loopIndex].isPlaying)
            {
                continue;
            }

            int ranIndex = 0;
            if (sfx == Sfx.Hit || sfx == Sfx.Melee)
            {
                ranIndex = Random.Range(0, 2);
            }

            channelIndex = loopIndex;
            sfxPlayer[channelIndex].clip = sfxClips[(int)sfx + ranIndex];
            sfxPlayer[channelIndex].Play();
            break;
        }
    }

    /// <summary>Updates the background music volume.</summary>
    /// <param name="vol">Normalized volume in <c>[0, 1]</c>.</param>
    public void SetBgmVolume(float vol)
    {
        bgmVolume = vol;
        if (bgmPlayer != null)
            bgmPlayer.volume = vol;
    }

    /// <summary>Updates the volume across all sound-effect channels.</summary>
    /// <param name="vol">Normalized volume in <c>[0, 1]</c>.</param>
    public void SetSfxVolume(float vol)
    {
        sfxVolume = vol;
        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            if (sfxPlayer[i] != null)
                sfxPlayer[i].volume = vol;
        }
    }

}
