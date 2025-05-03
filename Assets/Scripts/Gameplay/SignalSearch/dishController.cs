using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class dishController : MonoBehaviour
{
    Keybinds keybinds;

    //Objects & Components
    [Header("Main UI")]
    [SerializeField] TMP_Text azimuthText;
    [SerializeField] TMP_Text elevationText;

    [Header("Scanning Objects")]
    [SerializeField] Transform spaceViewer;
    [SerializeField] GameObject ScanEffect;
    Transform scanTransform;



    //Dish angles
    
    Vector2 maxAzimuth = new Vector2(0,360);
    Vector2 maxElevation = new Vector2(-90, 90);

    Vector2 PlrInput;

    Vector2 AzEl = new Vector2(0, 0); //Azimuth, Elevation

    public bool Active = false;

    bool Scanning = false;

    //Upgradable
    [Header("Upgradable")]
    public float azimuthSpeed = 1.0f;
    public float elevationSpeed = 1.0f;

    private void Start()
    {
        keybinds = FindFirstObjectByType<Keybinds>();
        scanTransform = ScanEffect.transform;
    }

    private void Update()
    {
        if (Active)
        {
            if(Scanning)
                PlrInput = Vector2.zero;
            else
                PlrInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            AzEl.x += PlrInput.x * azimuthSpeed * Time.deltaTime;
            AzEl.y += -PlrInput.y * elevationSpeed * Time.deltaTime;
        }
        AzEl.x = Mathf.Clamp(AzEl.x, maxAzimuth.x, maxAzimuth.y);
        AzEl.y = Mathf.Clamp(AzEl.y, maxElevation.x, maxElevation.y);
        azimuthText.text = AzEl.x.ToString("F2") + "°";
        elevationText.text = AzEl.y.ToString("F2") + "°";

        spaceViewer.localRotation = Quaternion.Euler(AzEl.y / 1.2f, AzEl.x, 0);
    }

    IEnumerator Scan()
    {
        Scanning = true;

        Scanning = false;
        yield return null;
    }
}
