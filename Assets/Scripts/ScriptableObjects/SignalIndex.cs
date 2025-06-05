using System.Collections.Generic;
using UnityEngine;

public enum SignalProcessLevel
{
    _1,
    _2,
    _3
}

public enum TriggerHow
{
    OnDownload,
    OnPlayRaw,
    OnPlayProcessed
}

[CreateAssetMenu(fileName = "SignalIndex", menuName = "ScriptableObjects/Signal Index", order = 1)]
public class SignalIndex : ScriptableObject
{
    [System.Serializable]
    public class NormalSignalData
    {
        public string id;
        public int Strength;
        public Sprite SignalTexture;
        public SignalQualities Quality;
        public SignalQualities Interference;
        public AudioClip SignalAudio;
        public bool OnlyDisplayRaw;
        public float AudioSize = 1f; //Fake value, affects download and process 
        [Header("Linked GameObject for on the signal")]
        public GameObject Appearance;
        public Vector3 AppearanceOffset;
        public Vector3 AppearanceRot;
        public Vector3 AppearanceScale;
    }

    [System.Serializable]
    public class EventSignal : NormalSignalData
    {
        public GameObject EventTrigger;
        public TriggerHow TriggerType;
    }

    public List<NormalSignalData> SignalList = new List<NormalSignalData>();
    public List<EventSignal> EventSignalList = new List<EventSignal>();
    [Tooltip("Similar to Normal event signals, forced by story mode (and must be downloaded)")]
    public List<EventSignal> ForcedEventSignalList = new List<EventSignal>();
}
