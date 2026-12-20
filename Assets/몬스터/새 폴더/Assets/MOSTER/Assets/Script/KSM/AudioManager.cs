using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioManager : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider sfxSlider;

    public TMP_Text bgmVolumeText;
    public TMP_Text sfxVolumeText;

    public UnityEngine.AudioSource bgmSource;
    public AudioClip bgmClip;
    public AudioClip[] sfxClips;
    public UnityEngine.AudioSource[] sfxSources;

    [Header("문 효과음 볼륨")]
    [Range(0f, 1f)]
    public float doorOpenVolume = 0.3f;

    [Range(0f, 1f)]
    public float doorCloseVolume = 0.3f;

    private void Start()
    {
        // 저장된 볼륨 불러오기
        float savedBGMVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // BGM 슬라이더 연결
        if (bgmSlider != null)
        {
            bgmSlider.value = savedBGMVolume;
            bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        }

        // SFX 슬라이더 연결
        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFXVolume;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        // 저장된 볼륨 적용
        SetBGMVolume(savedBGMVolume);
        SetSFXVolume(savedSFXVolume);

        // 배경음악이 연결된 씬에서만 재생
        if (bgmSource != null && bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.mute = false;

            bgmSource.Play();

            Debug.Log("BGM 재생: " + bgmClip.name);
        }
        else if (bgmClip != null && bgmSource == null)
        {
            Debug.LogError("BGM Source가 연결되지 않았습니다.");
        }

        // BGM Clip이 비어 있으면 재생하지 않음
        // 조사 씬에서는 InvestigationBGM이 별도로 재생
    }

    // 배경음악 재생
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null)
            return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // 효과음 재생
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSources == null)
            return;

        foreach (UnityEngine.AudioSource source in sfxSources)
        {
            if (source != null)
            {
                source.PlayOneShot(clip);
                return;
            }
        }
    }

    // 개별 볼륨으로 효과음 재생
    public void PlaySFX(AudioClip clip, float volume)
    {
        if (clip == null || sfxSources == null)
            return;

        foreach (UnityEngine.AudioSource source in sfxSources)
        {
            if (source != null)
            {
                source.PlayOneShot(clip, volume);
                return;
            }
        }
    }

    // 번호에 따라 효과음 재생
    public void PlaySFXByIndex(int index)
    {
        if (sfxClips == null || index < 0 || index >= sfxClips.Length)
            return;

        // 문 닫기
        if (index == 4)
        {
            PlaySFX(sfxClips[index], doorCloseVolume);
        }
        // 문 열기
        else if (index == 5)
        {
            PlaySFX(sfxClips[index], doorOpenVolume);
        }
        else
        {
            PlaySFX(sfxClips[index]);
        }
    }

    // 버튼 Hover 효과음
    public void PlayHoverSFXByIndex(int index, float volume = 0.3f)
    {
        if (sfxClips == null || index < 0 || index >= sfxClips.Length)
            return;

        if (sfxSources == null)
            return;

        foreach (UnityEngine.AudioSource source in sfxSources)
        {
            if (source != null)
            {
                source.PlayOneShot(sfxClips[index], volume);
                return;
            }
        }
    }

    // 배경음악 볼륨 조절
    public void SetBGMVolume(float volume)
    {
        if (bgmSource != null)
            bgmSource.volume = volume;

        PlayerPrefs.SetFloat("BGMVolume", volume);
        UpdateBGMText(volume);
    }

    // 효과음 볼륨 조절
    public void SetSFXVolume(float volume)
    {
        if (sfxSources != null)
        {
            foreach (UnityEngine.AudioSource source in sfxSources)
            {
                if (source != null)
                    source.volume = volume;
            }
        }

        PlayerPrefs.SetFloat("SFXVolume", volume);
        UpdateSFXText(volume);
    }

    // 배경음악 볼륨 표시
    private void UpdateBGMText(float volume)
    {
        if (bgmVolumeText != null)
            bgmVolumeText.text = Mathf.RoundToInt(volume * 100) + "%";
    }

    // 효과음 볼륨 표시
    private void UpdateSFXText(float volume)
    {
        if (sfxVolumeText != null)
            sfxVolumeText.text = Mathf.RoundToInt(volume * 100) + "%";
    }

    public bool IsSFXPlaying()
    {
        if (sfxSources == null)
            return false;

        foreach (UnityEngine.AudioSource source in sfxSources)
        {
            if (source != null && source.isPlaying)
                return true;
        }

        return false;
    }
}