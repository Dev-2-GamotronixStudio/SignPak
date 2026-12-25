using System.Collections;
using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class AlphabetSequenceTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SignDatabaseSO database;
    [SerializeField] private SignPlaybackController playbackController;
    [Header("Sequence Range")]
    [SerializeField] private int startGlossId = 1;
    [SerializeField] private int endGlossId = 26;
    [SerializeField] private int urduStartGlossId = 27;
    [SerializeField] private int urduEndGlossId = 66;
    [Header("Playback Settings")]
    [SerializeField, Min(0)] private float delayBetweenSigns = 0.3f;

    private static readonly string[] AlphabetNames = { "English", "Urdu" };
    // Text box contents for each alphabet.
    private readonly string[] _inputs = { "ABC", "پاکستان" };
    // The buttons of the selected alphabet, read from the database.
    private readonly List<KeyValuePair<int, string>> _buttons = new List<KeyValuePair<int, string>>();
    private int _alphabet;
    private int _currentManualIndex;
    private string _statusText;
    private bool _editingText;
    private Coroutine _sequenceRoutine;

    private int FirstId => _alphabet == 0 ? startGlossId : urduStartGlossId;
    private int LastId => _alphabet == 0 ? endGlossId : urduEndGlossId;

    private void Start()
    {
        if (database != null) database.Initialize();
        SelectAlphabet(0);
        if (playbackController == null)
            _statusText = "Assign the character's SignPlaybackController in the Inspector.";
    }

    private void Update()
    {
        if (_editingText) return;
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.spaceKey.wasPressedThisFrame) PlayAllSequentially();
        if (keyboard.rightArrowKey.wasPressedThisFrame) PlayNext();
        if (keyboard.leftArrowKey.wasPressedThisFrame) PlayPrevious();
        if (keyboard.escapeKey.wasPressedThisFrame) StopTesting();
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Space)) PlayAllSequentially();
        if (Input.GetKeyDown(KeyCode.RightArrow)) PlayNext();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) PlayPrevious();
        if (Input.GetKeyDown(KeyCode.Escape)) StopTesting();
#endif
    }

    public void SelectAlphabet(int alphabet)
    {
        StopTesting();
        _alphabet = alphabet;
        _currentManualIndex = FirstId - 1;
        _statusText = "Choose a letter, or press Space to play them all.";
        _buttons.Clear();
        if (database == null) return;
        foreach (var sign in database.signs)
        {
            if (sign.clip == null || !int.TryParse(sign.glossId, out int id) || id < FirstId || id > LastId) continue;
            string label = sign.textMatch;
            if (label != sign.clip.name)
            {
                // Only "Do Chashmi Hay" is too long for the normal size.
                int nameSize = sign.clip.name.Length > 12 ? 8 : 10;
                label = "<size=18>" + label + "</size>\n<size=" + nameSize + ">" + sign.clip.name + "</size>";
            }
            _buttons.Add(new KeyValuePair<int, string>(id, label));
        }
    }

    private bool CanPlay()
    {
        if (!Application.isPlaying || database == null || playbackController == null ||
            !playbackController.isActiveAndEnabled)
        {
            _statusText = "Enter Play mode and assign an active character and database.";
            return false;
        }
        if (!playbackController.IsReady)
        {
            _statusText = "Character playback setup is invalid. See Console for details.";
            return false;
        }
        return true;
    }

    [ContextMenu("Play All")]
    public void PlayAllSequentially()
    {
        if (!CanPlay()) return;
        StopTesting();
        _sequenceRoutine = StartCoroutine(PlayFullSequenceRoutine());
    }

    private IEnumerator PlayFullSequenceRoutine()
    {
        for (int id = FirstId; id <= LastId; id++)
        {
            if (!database.TryGetClipByGloss(id.ToString(), out var clip)) continue;
            _currentManualIndex = id;
            _statusText = "Playing " + clip.name + " on " + playbackController.TargetAnimator.name;
            playbackController.PlaySignSequence(new List<AnimationClip> { clip });
            while (playbackController.IsPlaying) yield return null;
            if (delayBetweenSigns > 0) yield return new WaitForSeconds(delayBetweenSigns);
        }
        _statusText = "Alphabet sequence completed.";
        _sequenceRoutine = null;
    }

    public void PlayNext()
    {
        int next = _currentManualIndex + 1;
        if (next > LastId || next < FirstId) next = FirstId;
        PlaySingleById(next);
    }

    public void PlayPrevious()
    {
        int previous = _currentManualIndex - 1;
        if (previous < FirstId || previous > LastId) previous = LastId;
        PlaySingleById(previous);
    }

    public void PlaySingleById(int id)
    {
        if (!CanPlay()) return;
        StopTesting();
        if (!database.TryGetClipByGloss(id.ToString(), out var clip))
        {
            _statusText = "No sign for ID " + id;
            return;
        }
        _currentManualIndex = id;
        _statusText = "Playing " + clip.name + " on " + playbackController.TargetAnimator.name;
        playbackController.PlaySignSequence(new List<AnimationClip> { clip });
    }

    public void PlayTypedLetters()
    {
        if (!CanPlay()) return;
        var clips = new List<AnimationClip>();
        string names = "";
        // These two letters have no sign of their own: ئ is signed as Hamza, ؤ as Hamza then Wow.
        string text = _inputs[_alphabet].Replace("ئ", "ء").Replace("ؤ", "ءو");
        foreach (char letter in text)
        {
            if (char.IsWhiteSpace(letter)) continue;
            if (!database.TryGetClipByText(letter.ToString(), out var clip, out _))
            {
                _statusText = "No alphabet clip for: " + letter;
                return;
            }
            clips.Add(clip);
            names += " " + clip.name;
        }
        if (clips.Count == 0) return;
        StopTesting();
        // Letter names, because this GUI draws Urdu words left to right.
        _statusText = "Playing letters:" + names;
        playbackController.PlaySignSequence(clips);
    }

    public void StopTesting()
    {
        if (_sequenceRoutine != null) StopCoroutine(_sequenceRoutine);
        _sequenceRoutine = null;
        if (playbackController != null) playbackController.StopPlayback();
    }

    private void OnDisable() => StopTesting();

    private void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.MiddleLeft };
        var letterStyle = new GUIStyle(GUI.skin.button) { richText = true, padding = new RectOffset(0, 0, 0, 0) };
        int columns = _alphabet == 0 ? 9 : 8;
        float letterWidth = 536f / columns - 4f;
        float letterHeight = _alphabet == 0 ? 28f : 42f;
        int rows = Mathf.CeilToInt(_buttons.Count / (float)columns);
        GUILayout.BeginArea(new Rect(20, 20, 540, 130 + rows * (letterHeight + 4f)), GUI.skin.box);
        GUILayout.Box("PSL Alphabet Tester\n" + _statusText, style);
        int alphabet = GUILayout.Toolbar(_alphabet, AlphabetNames);
        if (alphabet != _alphabet)
        {
            GUI.FocusControl(null);
            SelectAlphabet(alphabet);
            // The number of buttons changed, so draw the new panel on the next event.
            GUIUtility.ExitGUI();
        }
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Previous (Left)")) PlayPrevious();
        if (GUILayout.Button("Play All (Space)")) PlayAllSequentially();
        if (GUILayout.Button("Next (Right)")) PlayNext();
        if (GUILayout.Button("Stop (Esc)")) StopTesting();
        GUILayout.EndHorizontal();
        for (int row = 0; row < rows; row++)
        {
            GUILayout.BeginHorizontal();
            for (int index = row * columns; index < Mathf.Min((row + 1) * columns, _buttons.Count); index++)
            {
                if (GUILayout.Button(_buttons[index].Value, letterStyle,
                        GUILayout.Width(letterWidth), GUILayout.Height(letterHeight)))
                    PlaySingleById(_buttons[index].Key);
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.BeginHorizontal();
        GUI.SetNextControlName("AlphabetInput");
        _inputs[_alphabet] = GUILayout.TextField(_inputs[_alphabet]);
        if (GUILayout.Button("Play Letters", GUILayout.Width(100)))
        {
            GUI.FocusControl(null);
            PlayTypedLetters();
        }
        GUILayout.EndHorizontal();
        _editingText = GUI.GetNameOfFocusedControl() == "AlphabetInput";
        GUILayout.EndArea();
    }
}
