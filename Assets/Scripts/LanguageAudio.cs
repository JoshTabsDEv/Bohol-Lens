using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LanguageAudioMuteToggle : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Mute Button")]
    public Button muteButton;

    [Header("UI Labels (Optional)")]
    public TMP_Text muteButtonTMPText;   
    public Text muteButtonText;          

    [Header("UI Icon States (Optional)")]
    public GameObject muteStateIcon;     
    public GameObject unmuteStateIcon;   

    private bool isMuted;

    void Start()
    {
        muteButton.gameObject.SetActive(true);
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource not assigned.");
            return;
        }

        if (muteButton != null)
        {
            muteButton.onClick.AddListener(ToggleMute);
            Debug.LogWarning("ButtonClicked");
        }
        UpdateMuteUI();
    }

    public void ToggleMute()
    {
        if (audioSource == null) return;

        isMuted = !isMuted;
        audioSource.mute = isMuted;

        UpdateMuteUI();
    }

    private void UpdateMuteUI()
    {


        // Toggle icons if assigned
        if (muteStateIcon != null)
            muteStateIcon.SetActive(!isMuted);

        if (unmuteStateIcon != null)
            unmuteStateIcon.SetActive(isMuted);
    }
}
