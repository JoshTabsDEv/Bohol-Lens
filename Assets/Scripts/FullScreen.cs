using UnityEngine;

public class FullScreen : MonoBehaviour
{
    [Header("Canvas to Toggle")]
    public Canvas targetCanvas;

    [Header("UI States")]
    public GameObject FirstState;
    public GameObject FullScreenState;

    public void ToggleCanvas()
    {
        if (targetCanvas != null)
        {
            bool isNowEnabled = !targetCanvas.enabled;
            targetCanvas.enabled = isNowEnabled;

            
            FirstState.SetActive(!isNowEnabled);
            FullScreenState.SetActive(isNowEnabled);
        }
    }
}
