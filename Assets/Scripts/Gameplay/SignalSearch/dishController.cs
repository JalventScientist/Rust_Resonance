using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System.Collections.Generic;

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

    [Header("Interaction Listeners")]
    [SerializeField] UnityEvent OnExit;

    [SerializeField]
    [Tooltip("The game uses the player camera to get a proper view of the screen")]
    Transform PlayerCamera;
    [SerializeField] Transform TargetCamPos;
    Transform Plr;
    [SerializeField] Transform SignalRoot;

    Vector3 OGPos;
    Quaternion OGRot;

    List<SignalAnim> SelectedSignals = new List<SignalAnim>(); //Signals that have been scanned

    //Signal List
    int SignalIndex = 0;

    //Dish angles

    Vector2 maxAzimuth = new Vector2(0,360);
    Vector2 maxElevation = new Vector2(-90, 90);

    Vector2 PlrInput;

    Vector2 AzEl = new Vector2(0, 0); //Azimuth, Elevation

    bool Debounce = false;
    public bool Active = false;
    bool ListControllable = false;
    bool ListDebounce = false;
    

    bool Scanning = false;

    //Upgradable
    [Header("Upgradable")]
    public float azimuthSpeed = 1.0f;
    public float elevationSpeed = 1.0f;
    public float ScanSpeed = 1.0f;

    

    private void Start()
    {
        PlayerCamera = GameObject.Find("CameraHolder").transform;
        keybinds = FindFirstObjectByType<Keybinds>();
        scanTransform = ScanEffect.transform;
        Plr = GameObject.FindWithTag("Player").transform;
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
            PlayerCamera.DOMove(TargetCamPos.position, 0.3f);
            PlayerCamera.DORotate(TargetCamPos.rotation.eulerAngles, 0.3f);
            if (Input.GetKeyDown(keybinds.MenuKey))
            {
                TriggerActivity(false);
                OnExit.Invoke();   
            }
            if (Input.GetKeyDown(keybinds.JumpKey) && !Scanning && !Debounce)
            {
                Debounce = true;
                StartCoroutine(Scan());
            } else if (Input.GetKeyUp(keybinds.JumpKey))
            {
                Debounce = false;
            }


            if(SelectedSignals.Count > 1 && !Scanning)
            {
                ListInput();
            }

        }
        AzEl.x = Mathf.Clamp(AzEl.x, maxAzimuth.x, maxAzimuth.y);
        AzEl.y = Mathf.Clamp(AzEl.y, maxElevation.x, maxElevation.y);
        azimuthText.text = AzEl.x.ToString("F2") + "°";
        elevationText.text = AzEl.y.ToString("F2") + "°";

        spaceViewer.localRotation = Quaternion.Euler(AzEl.y / 1.2f, AzEl.x, 0);
        SignalIndex = Mathf.Clamp(SignalIndex, 0, SignalRoot.childCount - 1); //Clamp the signal index to the amount of signals in the list
    }

    void ListInput()
    {
        if(Input.GetKeyDown(KeyCode.DownArrow) && !ListDebounce)
        {
            ListDebounce = true;
            SelectSignal(false);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) && !ListDebounce)
        {
            ListDebounce = true;
            SelectSignal(true);
        }
        if (Input.GetKeyUp(KeyCode.DownArrow) && Input.GetKeyUp(KeyCode.UpArrow))
        {
            ListDebounce = false;
        }
    }

    void ConfirmSignal()
    {

    }

    void SelectSignal(bool Direction) //true = up, false = down
    {

    }

    public void TriggerActivity(bool Toggle)
    {
        if (Toggle)
        {
            Active = true;
            PlayerCamera.parent = null;
            OGRot = PlayerCamera.localRotation;
            OGPos = PlayerCamera.localPosition;
            PlayerCamera.gameObject.GetComponent<CursorLocker>().SetOrientation(Orientation.Locked);

        } else
        {
            Active = false;
            PlayerCamera.parent = Plr;
            PlayerCamera.localRotation = OGRot;
            PlayerCamera.localPosition = OGPos;
            
            PlayerCamera.gameObject.GetComponent<CursorLocker>().SetOrientation(Orientation.Locked);


        }
    }

    void CreateSignalIndicator()
    {
        Vector2 AzMargin = new Vector2(AzEl.x - 10, AzEl.x + 10);
        Vector2 ElMargin = new Vector2(AzEl.y - 10, AzEl.y + 10);
        foreach (Transform root in SignalRoot)
        {
            SignalAnim signal = root.GetChild(0).GetComponent<SignalAnim>();
            if (signal != null &&
                signal.AzElData.x >= AzMargin.x && signal.AzElData.x <= AzMargin.y && //Match Azimuth
                signal.AzElData.y >= ElMargin.x && signal.AzElData.y <= ElMargin.y) //Match Elevation
            {
                SelectedSignals.Add(signal);
                signal.DisplaySignal();
            }
        }
        SetupListControl();
    }

    void SetupListControl()
    {
        SignalIndex = 0;
        foreach (SignalAnim signal in SelectedSignals)
        {
            signal.ConsiderSelect(false);
        }
        SelectedSignals[SignalIndex].ConsiderSelect(true);
    }

    IEnumerator Scan()
    {
        Scanning = true;
        ScanEffect.SetActive(true);
        scanTransform.DOLocalMoveY(0.37f, 1.2f * ScanSpeed).SetEase(Ease.Linear);
        yield return new WaitForSeconds(1.2f * ScanSpeed);
        scanTransform.DOLocalMoveY(-0.37f, 1.2f * ScanSpeed).SetEase(Ease.Linear);
        yield return new WaitForSeconds(1.2f * ScanSpeed + .3f); //to account for trail delay
        CreateSignalIndicator();
        Scanning = false;
        yield return null;
    }
}
