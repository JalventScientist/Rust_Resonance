using System.IO;
using UnityEngine;

public class Keybinds : MonoBehaviour
{
    [Header("Basic Interaction and Movement")]
    public KeyCode InteractionKey = KeyCode.E;
    public KeyCode AltInteraction = KeyCode.LeftAlt;
    public KeyCode PlaceKey = KeyCode.R; // Key used to put items either in inventory or down

    [Header("Movement")]
    public KeyCode CrouchKey = KeyCode.LeftControl;
    public KeyCode JumpKey = KeyCode.Space;
    public KeyCode SprintKey = KeyCode.LeftShift;

    [Header("Globally Used Bools")]
    public bool UsingAltInteraction;

    private string saveFilePath;

    private void Awake()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "keybinds.json");
        if (File.Exists(saveFilePath))
        {
            LoadKeybinds();
        }
        else
        {
            SaveKeybinds(); //So it can be referenced in future sessions
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(AltInteraction))
            UsingAltInteraction = true;
        else if (Input.GetKeyUp(AltInteraction))
            UsingAltInteraction = false;
    }

    public void SaveKeybinds()
    {
        KeybindsData data = new()
        {
            InteractionKey = InteractionKey,
            SprintKey = SprintKey,
            AltInteraction = AltInteraction,
            PlaceKey = PlaceKey
        };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);

        Debug.Log("Keybinds saved to " + saveFilePath);
    }

    public void LoadKeybinds()
    {
        string json = File.ReadAllText(saveFilePath);
        KeybindsData data = JsonUtility.FromJson<KeybindsData>(json);

        // Apply the loaded keybinds
        InteractionKey = data.InteractionKey;
        SprintKey = data.SprintKey;
        AltInteraction = data.AltInteraction;
        PlaceKey = data.PlaceKey;
    }

    [System.Serializable]
    private class KeybindsData
    {
        public KeyCode InteractionKey;
        public KeyCode SprintKey;
        public KeyCode AltInteraction;
        public KeyCode PlaceKey;
    }
}
