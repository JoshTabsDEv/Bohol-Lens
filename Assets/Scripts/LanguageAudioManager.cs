using UnityEngine;
using UnityEngine.UI;
using TMPro; // Import this for TMP_Dropdown

public class LanguageAudioManager : MonoBehaviour
{
    [Header("UI Dropdown")]
    public TMP_Dropdown languageDropdown; // TMP version

    [Header("Audio Setup")]
    public AudioSource audioSource;

    [Header("Language Narrations")]
    public AudioClip clipEnglish;
    public AudioClip clipFilipino;
    public AudioClip clipBisaya;

    private void Start()
    {
        
        // Add dropdown listener
        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }


    }

    void OnLanguageChanged(int index)
    {
        PlayNarration(index);
    }

    void PlayNarration(int languageIndex)
    {
        audioSource.Stop();

        switch (languageIndex)
        {
            case 0: // English
                audioSource.clip = clipEnglish;
                break;
            case 1: // Filipino
                audioSource.clip = clipFilipino;
                break;
            case 2: // Bisaya
                audioSource.clip = clipBisaya;
                break;
            default:
                audioSource.clip = null;
                break;
        }

        if (audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
}
