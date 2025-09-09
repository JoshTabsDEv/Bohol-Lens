using UnityEngine;
using Vuforia;

public class GroundPlacementController : MonoBehaviour
{
    public GameObject objectToPlace;
    public PlaneFinderBehaviour planeFinder;

    private bool placementEnabled = false;

    void Start()
    {
        if (planeFinder != null)
            planeFinder.OnInteractiveHitTest.AddListener(OnInteractiveHitTest);

        if (objectToPlace != null)
            objectToPlace.SetActive(false);
    }

    // Called when user presses the "Move" button
    public void EnablePlacement()
    {
        placementEnabled = true;

        if (objectToPlace != null)
            objectToPlace.SetActive(false);

        Debug.Log("Placement enabled. Tap on ground to move the object.");
    }

    private void OnInteractiveHitTest(HitTestResult result)
    {
        if (!placementEnabled || objectToPlace == null) return;

        objectToPlace.SetActive(true);

        // Set object at hit point
        objectToPlace.transform.SetPositionAndRotation(result.Position, result.Rotation);

        // Keep scale consistent
        objectToPlace.transform.localScale = Vector3.one * 0.2f; // adjust as needed

        // Placement done, disable until Move pressed again
        placementEnabled = false;

        Debug.Log("Object placed at: " + result.Position);
    }
}
