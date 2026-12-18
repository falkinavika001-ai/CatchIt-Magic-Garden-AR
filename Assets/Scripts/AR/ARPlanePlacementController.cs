
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlanePlacementController : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;

    [Header("Garden Prefab")]
    [SerializeField] private GameObject gardenPrefab;

    private GameObject placedGarden;
    private bool isPlaced;

    private static readonly List<ARRaycastHit> Hits =
        new List<ARRaycastHit>();

    private void Update()
    {
        if (isPlaced)
            return;

        if (TryGetTouchPosition(out Vector2 position))
        {
            TryPlaceGarden(position);
        }
    }

    private bool TryGetTouchPosition(out Vector2 position)
    {
        position = Vector2.zero;

        // Android touch
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                position = touch.position.ReadValue();
                return true;
            }
        }

        // Mouse for Unity Editor
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            position = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }

    private void TryPlaceGarden(Vector2 screenPosition)
    {
        if (raycastManager == null || gardenPrefab == null)
            return;

        bool hitDetected = raycastManager.Raycast(
            screenPosition,
            Hits,
            TrackableType.PlaneWithinPolygon
        );

        if (!hitDetected)
            return;

        Pose hitPose = Hits[0].pose;

        placedGarden = Instantiate(
            gardenPrefab,
            hitPose.position,
            hitPose.rotation
        );

        isPlaced = true;

        Debug.Log("Magic Garden размещён на поверхности!");
    }

    public void ResetPlacement()
    {
        if (placedGarden != null)
            Destroy(placedGarden);

        placedGarden = null;
        isPlaced = false;
    }

    public bool IsPlaced()
    {
        return isPlaced;
    }
}
