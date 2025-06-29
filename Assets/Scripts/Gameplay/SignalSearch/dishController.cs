using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System.Collections.Generic;
using UnityEngine.UI;

public class dishController : MonoBehaviour
{
    Keybinds keybinds;
    SignalIndex signalIndex; //Signal Index to get the signals from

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
    [SerializeField] Transform ResultList;

    Vector3 OGPos;
    Quaternion OGRot;

    List<SignalAnim> SelectedSignals = new List<SignalAnim>(); //Signals that have been scanned

    //Signal List
    int SignalIndex = 0;

    //Dish angles

    Vector2 maxAzimuth = new Vector2(0, 360);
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

    public int pullStrength = 5; //Any signal with a strength lower than this won't be pulled by the scanner


    [Header("Errors")]
    [SerializeField] TMP_Text ErrorText; //Text to display errors
    [SerializeField] Image ErrorImage;

    [SerializeField] DownloadSteak SignalDownloader;

    IEnumerator availableCoroutine;

    private void Start()
    {
        PlayerCamera = GameObject.Find("CameraHolder").transform;
        keybinds = FindFirstObjectByType<Keybinds>();
        scanTransform = ScanEffect.transform;
        Plr = GameObject.FindWithTag("Player").transform;
        ScanEffect.SetActive(false);
        availableCoroutine = DisplayError("SIGNAL DOWNLOAD BUSY");
        signalIndex = Resources.Load<SignalIndex>("SignalIndex");
    }

    private void Update()
    {
        if (Active)
        {
            if (Scanning)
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
            }
            else if (Input.GetKeyUp(keybinds.JumpKey))
            {
                Debounce = false;
            }


            if (SelectedSignals.Count > 0 && !Scanning)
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
        //print(ListDebounce);
        if(SelectedSignals.Count > 1)
        {
            if (Input.GetKeyDown(keybinds.SelectDown) && !ListDebounce)
            {
                ListDebounce = true;
                SelectSignal(false);
            }
            if (Input.GetKeyDown(keybinds.SelectUp) && !ListDebounce)
            {
                ListDebounce = true;
                SelectSignal(true);
            }
        }
        if (Input.GetKeyDown(keybinds.LockSignal) && !ListDebounce)
        {
            ListDebounce = true;
            ConfirmSignal();
        }
        if (Input.GetKeyUp(keybinds.SelectDown) || Input.GetKeyUp(keybinds.SelectUp) || Input.GetKeyUp(keybinds.LockSignal) && ListDebounce)
        {
            ListDebounce = false;
        }



    }

    void ConfirmSignal()
    {
        if (SignalDownloader.NewDownloadAvailable)
        {
            SelectedSignals[SignalIndex].LockedIn = true;
            var Signal = default(object);
            var EventSignal = default(object);
            string[] signalIdentifier = SelectedSignals[SignalIndex].SignalID.Split('_');
            if (signalIdentifier[0].ToLower() == "e") // Normal Signal
            {
                EventSignal = signalIndex.EventSignalList.Find(signal => signal.id == SelectedSignals[SignalIndex].SignalID);
            }
            else
            {
                Signal = signalIndex.SignalList.Find(signal => signal.id == SelectedSignals[SignalIndex].SignalID);
            }
            if(Signal != null)
            {
                SignalDownloader.SetSignal((SignalIndex.NormalSignalData)Signal);
            } else if (EventSignal != null)
            {
                SignalDownloader.SetSignal((SignalIndex.EventSignal)EventSignal);
            }
            Destroy(SelectedSignals[SignalIndex].gameObject);
            SelectedSignals.RemoveAt(SignalIndex); //Remove the signal from the list
            if(SelectedSignals.Count+1 > 1) //Check if there is still more than a single signal including compensation for the just removed
            {
                SignalIndex = 0;
                SelectedSignals[SignalIndex].ConsiderSelect(true); //Select the first signal in the list
            }
        }
        else
        {
            StopCoroutine(availableCoroutine);
            availableCoroutine = DisplayError("SIGNAL DOWNLOAD BUSY");
            StartCoroutine(availableCoroutine);
        }
    }

    void SelectSignal(bool Direction) //true = up, false = down
    {
        SelectedSignals[SignalIndex].ConsiderSelect(false); //Unselect the current signal
        SignalIndex = Direction ? SignalIndex + 1 : SignalIndex - 1;
        if (SignalIndex >= SelectedSignals.Count)
            SignalIndex = 0;
        else if (SignalIndex < 0)
            SignalIndex = SelectedSignals.Count - 1;
        SelectedSignals[SignalIndex].ConsiderSelect(true); //Select the new signal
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

        }
        else
        {
            Active = false;
            PlayerCamera.parent = Plr;
            PlayerCamera.localRotation = OGRot;
            PlayerCamera.localPosition = OGPos;

            PlayerCamera.gameObject.GetComponent<CursorLocker>().SetOrientation(Orientation.Locked);


        }
    }

    void ClearSignalIndex()
    {
        foreach (SignalAnim signal in SelectedSignals)
        {
            signal.DisplaySignal(false);
        }
        foreach(Transform WipedSignal in ResultList)
        {
            Destroy(WipedSignal.gameObject); //Get rid of all the signals indicating either a removed signal or one that's being downloaded
        }
        SelectedSignals.Clear();
    }
    void CreateSignalIndicator()
    {
        ClearSignalIndex();
        Vector2 AzMargin = new Vector2(AzEl.x - 10, AzEl.x + 10);
        Vector2 ElMargin = new Vector2(AzEl.y - 10, AzEl.y + 10);
        Vector2 ExtraAz;
        bool ExtraAzSet = false;
        bool OverFlowFront = false;
        float dif;
        if (AzEl.x - 10 < 0)
        {
            dif = Mathf.Abs(AzEl.x - 10);
            ExtraAz = new Vector2(360 - dif, 360);
            ExtraAzSet = true;
            OverFlowFront = false;
        }
        else if (AzEl.x + 10 > 360)
        {
            dif = Mathf.Abs(AzEl.x + 10 - 360);
            ExtraAz = new Vector2(0, dif);
            ExtraAzSet = true;
            OverFlowFront = true;
        }
        else
        {
            ExtraAz = new Vector2(0, 0); //No extra azimuth margin needed
        }
        foreach (Transform root in SignalRoot)
        {

            SignalAnim signal = root.GetChild(0).GetComponent<SignalAnim>();
            if ((signal != null && signal.AzElData.x >= AzMargin.x && signal.AzElData.x <= AzMargin.y && signal.AzElData.y >= ElMargin.x && signal.AzElData.y <= ElMargin.y))
            {
                SelectedSignals.Add(signal);
                signal.DisplaySignal();
            }
            else if ((ExtraAzSet && OverFlowFront) && signal.AzElData.x >= ExtraAz.x && signal.AzElData.x <= ExtraAz.y && (signal.AzElData.y >= ElMargin.x && signal.AzElData.y <= ElMargin.y))// Azimuth goes above 360
            {
                SelectedSignals.Add(signal);
                signal.DisplaySignal();
            }
            else if ((ExtraAzSet && OverFlowFront == false) && signal.AzElData.x >= ExtraAz.x && signal.AzElData.x <= ExtraAz.y && (signal.AzElData.y >= ElMargin.x && signal.AzElData.y <= ElMargin.y))//Azimuth goes below 0
            {
                SelectedSignals.Add(signal);
                signal.DisplaySignal();
            }
        }
        if (SelectedSignals.Count > 0)
        {
            SetupListControl();
        }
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
        yield return new WaitForSeconds(1.2f * ScanSpeed + .3f);
        ScanEffect.GetComponent<TrailRenderer>().Clear();
        scanTransform.DOLocalMoveY(-0.37f, 1.2f * ScanSpeed).SetEase(Ease.Linear);
        yield return new WaitForSeconds(1.2f * ScanSpeed + .3f); //to account for trail delay
        ScanEffect.SetActive(false);
        CreateSignalIndicator();
        Scanning = false;
        yield return null;
    }

    IEnumerator DisplayError(string message)
    {
        print("Called");
        WaitForSeconds wait = new WaitForSeconds(0.75f);
        ErrorText.text = message;
        for (int i = 0; i < 2; i++)
        {
            ErrorImage.gameObject.SetActive(true);
            yield return wait;
            ErrorImage.gameObject.SetActive(false);
            yield return wait;
        }
        yield return null;
    }
}
