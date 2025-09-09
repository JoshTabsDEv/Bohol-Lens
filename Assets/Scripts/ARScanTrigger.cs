using UnityEngine;
using UnityEngine.UI;
using Vuforia;

public class ARScanTrigger : MonoBehaviour
{
    [Header("3D Content to Show")]
    public GameObject contentToShow;

    [Header("Scan Button")]
    public GameObject scanButton;
    public GameObject LanguageDropdown;

    public AudioSource audioSource;

    private ObserverBehaviour observer;

    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer != null)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        if (contentToShow != null)
            contentToShow.SetActive(false);

        if (scanButton != null)
            scanButton.SetActive(false);

        if (LanguageDropdown != null)
            LanguageDropdown.SetActive(false);
    }

    void OnDestroy()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            if (scanButton != null)
                scanButton.SetActive(true);
        }
        else
        {
            if (scanButton != null)
                scanButton.SetActive(false);

            if (contentToShow != null)
                contentToShow.SetActive(false);

            if (LanguageDropdown != null)
                LanguageDropdown.SetActive(false);
        }
    }

    // Call this from the "Scan" button's OnClick()
    public void ShowContent()
    {
        audioSource.Play();
        
        if (contentToShow != null)
            contentToShow.SetActive(true);
            Debug.Log(contentToShow.name);

        if (LanguageDropdown != null)
            LanguageDropdown.SetActive(true);

        if (scanButton != null)
            scanButton.SetActive(false);
    }
}
