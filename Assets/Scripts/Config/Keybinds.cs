using System.IO;
using UnityEngine;
using System.Collections;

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

    [Header("Other")]
    public KeyCode MenuKey = KeyCode.Escape;
    public KeyCode ZoomKey = KeyCode.B;

    [Header("Signal Navigation")]
    public KeyCode SelectUp = KeyCode.UpArrow;
    public KeyCode SelectDown = KeyCode.DownArrow;
    public KeyCode LockSignal = KeyCode.Return; // the enter key but it apparently it's called `return`

    [Header("Globally Used Bools")]
    public bool UsingAltInteraction;

    private string saveFilePath;

    private void Awake()
    {
        saveFilePath = Path.Combine(Application.persistentDataPath, "keybinds.json");
        if (File.Exists(saveFilePath))
        {
            try
            {
                string json = File.ReadAllText(saveFilePath);
                KeybindsData data = JsonUtility.FromJson<KeybindsData>(json);

                // Check if the loaded data matches the current structure
                if (data != null && IsKeybindsDataValid(data))
                {
                    LoadKeybinds();
                }
                else
                {
                    Debug.LogWarning("Keybinds file is outdated or invalid. Creating a new one.");
                    SaveKeybinds();
                }
            }
            catch
            {
                Debug.LogError("Failed to load keybinds. Creating a new one.");
                SaveKeybinds();
            }
        }
        else
        {
            SaveKeybinds(); // So it can be referenced in future sessions
        }
    }

    private bool IsKeybindsDataValid(KeybindsData data)
    {
        // Check if all required keys are present and valid
        return data != null &&
            data.InteractionKey != KeyCode.None &&
           data.AltInteraction != KeyCode.None &&
           data.PlaceKey != KeyCode.None &&
           data.CrouchKey != KeyCode.None &&
           data.JumpKey != KeyCode.None &&
           data.SprintKey != KeyCode.None &&
           data.MenuKey != KeyCode.None &&
           data.SelectUp != KeyCode.None &&
           data.SelectDown != KeyCode.None;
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
            AltInteraction = AltInteraction,
            PlaceKey = PlaceKey,
            CrouchKey = CrouchKey,
            JumpKey = JumpKey,
            SprintKey = SprintKey,
            MenuKey = MenuKey,
            SelectUp = SelectUp,
            SelectDown = SelectDown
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
        AltInteraction = data.AltInteraction;
        PlaceKey = data.PlaceKey;
        CrouchKey = data.CrouchKey;
        JumpKey = data.JumpKey;
        SprintKey = data.SprintKey;
        MenuKey = data.MenuKey;
        SelectUp = data.SelectUp;
        SelectDown = data.SelectDown;
    }

    [System.Serializable]
    private class KeybindsData
    {
        public KeyCode InteractionKey;
        public KeyCode AltInteraction;
        public KeyCode PlaceKey;
        public KeyCode CrouchKey;
        public KeyCode JumpKey;
        public KeyCode SprintKey;
        public KeyCode MenuKey;
        public KeyCode SelectUp;
        public KeyCode SelectDown;
    }
}
