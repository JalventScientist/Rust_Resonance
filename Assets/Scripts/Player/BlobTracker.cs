using TMPro;
using UnityEngine;

public class BlobTracker : MonoBehaviour
{
    public Transform target; // The 3D object
    [SerializeField] RectTransform blobUI; // The UI element (like a rounded panel)
    [SerializeField] Camera mainCam; // The world camera
    [SerializeField] Canvas canvas; // The canvas this UI is on
    [SerializeField] TMP_Text blobText; // Optional text to display information about the target

    InteractionConnect interactionConnect;
    Interactable interactable;

    private void Start()
    {
        interactionConnect = GetComponent<InteractionConnect>();
        mainCam = Camera.main;
    }

    void Update()
    {
        target = interactionConnect.interactable && interactionConnect.interactable.Selected ? interactionConnect.interactable.transform : null;
        interactable = interactionConnect.interactable;
        if (target == null || blobUI == null || mainCam == null || canvas == null) 
        { 
            blobUI.gameObject.SetActive(false);
            return;
        } 
        if(interactable != null && interactable.isInteracting && interactable.RemoveBlobOnHeld) //Disable the blob if the interactable is being held and RemoveBlobOnHeld is true
        {
            blobUI.gameObject.SetActive(false);
            return;
        }

        Renderer rend = target.GetComponentInChildren<Renderer>();
        if (rend == null)
        {
            blobUI.gameObject.SetActive(false);
            return;
        }
        

        blobUI.gameObject.SetActive(true);
        blobText.text = interactable.tooltip; // Update the text with the interactable's tooltip

        // Get 8 corners of the world bounds
        Bounds bounds = rend.bounds;
        Vector3[] worldCorners = new Vector3[8];
        Vector3 c = bounds.center;
        Vector3 e = bounds.extents;

        int i = 0;
        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    worldCorners[i++] = c + Vector3.Scale(e, new Vector3(x, y, z));
                }
            }
        }

        // Convert corners to screen space
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        foreach (var corner in worldCorners)
        {
            Vector3 screenPoint = mainCam.WorldToScreenPoint(corner);

            // If behind camera, skip
            if (screenPoint.z < 0) continue;

            Vector2 screenPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPoint,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCam,
                out screenPos
            );

            min = Vector2.Min(min, screenPos);
            max = Vector2.Max(max, screenPos);
        }

        // Final position and size
        Vector2 center = (min + max) * 0.5f;
        Vector2 size = max - min;

        blobUI.anchoredPosition = center;
        blobUI.sizeDelta = size;
    }
}
