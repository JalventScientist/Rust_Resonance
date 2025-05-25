using UnityEngine;
using DG.Tweening;

public class CameraZoomer : MonoBehaviour
{
    Keybinds keybinds;
    Camera thething;
    [SerializeField] Vector2 ZoomRange = new Vector2(40, 80);

    private void Start()
    {
        keybinds = FindFirstObjectByType<Keybinds>();
        thething = GetComponent<Camera>();
    }

    private void Update()
    {
        if (Input.GetKey(keybinds.ZoomKey))
        {
            if (DOTween.IsTweening(thething))
            {
                thething.DOKill();
            }
            thething.DOFieldOfView(ZoomRange.x, 0.5f);
        }
        else if (!Input.GetKey(keybinds.ZoomKey))
        {
            if (DOTween.IsTweening(thething))
            {
                thething.DOKill();
            }
            thething.DOFieldOfView(ZoomRange.y, 0.5f);
        }
    }
}
