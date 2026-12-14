using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TrackedHelmet : MonoBehaviour
{
    [SerializeField] ARTrackedImage image;
    [SerializeField] Collider helmet;

    void Update()
    {
        bool visible = image.trackingState == TrackingState.Tracking;
        helmet.gameObject.SetActive(visible);

        var pointer = Pointer.current;
        if (!visible || pointer == null || !pointer.press.wasPressedThisFrame)
            return;

        var ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (helmet.Raycast(ray, out _, Mathf.Infinity))
            helmet.transform.Rotate(0f, 45f, 0f);
    }
}
