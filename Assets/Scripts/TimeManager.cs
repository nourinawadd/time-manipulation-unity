using System.Collections.Generic;
using UnityEngine;
public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("Recording Settings")]
    [SerializeField] private float recordInterval = 0.02f; // Record every 20ms (50 fps)
    [SerializeField] private float maxRecordTime = 30f; // Max 30 seconds of history

    [Header("Playback Settings")]
    [Tooltip("Snapshots to skip per frame when rewinding (1 = slow, 2 = medium, 3+ = fast)")]
    [SerializeField] private int rewindStepsPerFrame = 1;
    
    [Tooltip("How much faster time runs during fast-forward")]
    [SerializeField] private float fastForwardTimeScale = 2f;

    public enum TimeState
    {
        Normal,
        Paused,
        Rewinding,
        FastForward
    }

    private TimeState currentState = TimeState.Normal;
    private float recordTimer = 0f;
    private int maxSnapshots;
    private List<ITimeRewindable> rewindableObjects = new List<ITimeRewindable>();

    // Public getters
    public TimeState CurrentState => currentState;
    public int RewindStepsPerFrame => rewindStepsPerFrame;
    public float FastForwardTimeScale => fastForwardTimeScale;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            maxSnapshots = Mathf.CeilToInt(maxRecordTime / recordInterval);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        HandleInput();
        UpdateTimeState();
    }

    private void HandleInput()
    {
        #pragma warning disable CS0618
        
        // Space - Pause/Unpause
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }

        // R - Rewind (hold)
        if (Input.GetKey(KeyCode.R))
        {
            SetTimeState(TimeState.Rewinding);
        }
        else if (Input.GetKeyUp(KeyCode.R))
        {
            if (currentState == TimeState.Rewinding)
                SetTimeState(TimeState.Normal);
        }

        // F - Fast Forward (hold)
        if (Input.GetKey(KeyCode.F))
        {
            SetTimeState(TimeState.FastForward);
        }
        else if (Input.GetKeyUp(KeyCode.F))
        {
            if (currentState == TimeState.FastForward)
                SetTimeState(TimeState.Normal);
        }

        // N - Normal speed
        if (Input.GetKeyDown(KeyCode.N))
        {
            SetTimeState(TimeState.Normal);
        }
    }

    private void UpdateTimeState()
    {
        switch (currentState)
        {
            case TimeState.Normal:
                Time.timeScale = 1f;
                recordTimer += Time.unscaledDeltaTime;
                
                if (recordTimer >= recordInterval)
                {
                    RecordSnapshot();
                    recordTimer = 0f;
                }
                break;

            case TimeState.Paused:
                Time.timeScale = 0f;
                break;

            case TimeState.Rewinding:
                Time.timeScale = 0f; // Freeze game time during rewind
                
                // Rewind multiple snapshots per frame for smooth effect
                for (int i = 0; i < rewindStepsPerFrame; i++)
                {
                    PerformRewind();
                }
                break;

            case TimeState.FastForward:
                Time.timeScale = fastForwardTimeScale;
                
                // Record at normal rate, but time is sped up
                recordTimer += Time.unscaledDeltaTime;
                
                if (recordTimer >= recordInterval)
                {
                    RecordSnapshot();
                    recordTimer = 0f;
                }
                break;
        }
    }

    private void RecordSnapshot()
    {
        foreach (var rewindable in rewindableObjects)
        {
            rewindable.RecordSnapshot();
        }
    }

    private void PerformRewind()
    {
        foreach (var rewindable in rewindableObjects)
        {
            rewindable.Rewind();
        }
    }

    public void RegisterRewindable(ITimeRewindable rewindable)
    {
        if (!rewindableObjects.Contains(rewindable))
        {
            rewindableObjects.Add(rewindable);
        }
    }

    public void UnregisterRewindable(ITimeRewindable rewindable)
    {
        rewindableObjects.Remove(rewindable);
    }

    public void TogglePause()
    {
        if (currentState == TimeState.Paused)
            SetTimeState(TimeState.Normal);
        else
            SetTimeState(TimeState.Paused);
    }

    public void SetTimeState(TimeState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        OnTimeStateChanged(newState);
    }

    private void OnTimeStateChanged(TimeState newState)
    {
        // Notify all rewindable objects about state change
        foreach (var rewindable in rewindableObjects)
        {
            rewindable.OnTimeStateChanged(newState);
        }

        Debug.Log($"Time State Changed: {newState}");
    }

    public int GetMaxSnapshots()
    {
        return maxSnapshots;
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 320, 160), "Time Controls");
        
        GUIStyle stateStyle = new GUIStyle(GUI.skin.label);
        stateStyle.fontSize = 16;
        stateStyle.fontStyle = FontStyle.Bold;
        
        switch (currentState)
        {
            case TimeState.Rewinding:
                stateStyle.normal.textColor = Color.cyan;
                break;
            case TimeState.FastForward:
                stateStyle.normal.textColor = Color.yellow;
                break;
            case TimeState.Paused:
                stateStyle.normal.textColor = Color.gray;
                break;
            default:
                stateStyle.normal.textColor = Color.white;
                break;
        }
        
        GUI.Label(new Rect(20, 35, 280, 25), $"STATE: {currentState}", stateStyle);
        
        // Show settings
        string info = "";
        if (currentState == TimeState.Rewinding)
            info = $"Rewinding: {rewindStepsPerFrame} steps/frame";
        else if (currentState == TimeState.FastForward)
            info = $"Time Scale: {fastForwardTimeScale}x";
        else
            info = $"Time Scale: {Time.timeScale}x";
            
        GUI.Label(new Rect(20, 65, 300, 20), info);
        GUI.Label(new Rect(20, 85, 300, 20), "────────────────────");
        GUI.Label(new Rect(20, 105, 280, 20), "SPACE - Pause/Unpause");
        GUI.Label(new Rect(20, 125, 280, 20), "R (Hold) - Rewind");
        GUI.Label(new Rect(20, 145, 280, 20), "F (Hold) - Fast Forward");
    }

    private void OnDestroy()
    {
        // Reset time scale when destroyed
        Time.timeScale = 1f;
    }
}