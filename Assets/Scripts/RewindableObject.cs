using System.Collections.Generic;
using UnityEngine;
public class RewindableObject : MonoBehaviour, ITimeRewindable
{
    [Header("Visual Feedback")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color rewindColor = Color.cyan;
    [SerializeField] private Color fastForwardColor = Color.yellow;
    [SerializeField] private Color pausedColor = Color.grey;

    private LinkedList<TransformSnapshot> snapshots = new LinkedList<TransformSnapshot>();
    private Renderer objectRenderer;
    private Material materialInstance;
    private int maxSnapshots;

    private void Start()
    {
        // Register with TimeManager
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.RegisterRewindable(this);
            maxSnapshots = TimeManager.Instance.GetMaxSnapshots();
        }

        // Setup visual feedback
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            materialInstance = objectRenderer.material;
        }
    }

    private void OnDestroy()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.UnregisterRewindable(this);
        }

        if (materialInstance != null)
        {
            Destroy(materialInstance);
        }
    }

    public void RecordSnapshot()
    {
        var snapshot = new TransformSnapshot(transform, Time.time);
        snapshots.AddLast(snapshot);

        // Limit snapshot history
        while (snapshots.Count > maxSnapshots)
        {
            snapshots.RemoveFirst();
        }
    }

    public void Rewind()
    {
        if (snapshots.Count > 1)
        {
            // Remove current snapshot and apply previous one
            snapshots.RemoveLast();
            
            if (snapshots.Last != null)
            {
                snapshots.Last.Value.ApplyTo(transform);
            }
        }
    }

    public void FastForward()
    {
        // For fast forward, we just record more frequently
        RecordSnapshot();
    }

    public void OnTimeStateChanged(TimeManager.TimeState newState)
    {
        UpdateVisuals(newState);
    }

    private void UpdateVisuals(TimeManager.TimeState state)
    {
        Color targetColor = normalColor;

        switch (state)
        {
            case TimeManager.TimeState.Normal:
                targetColor = normalColor;
                break;
            case TimeManager.TimeState.Rewinding:
                targetColor = rewindColor;
                break;
            case TimeManager.TimeState.FastForward:
                targetColor = fastForwardColor;
                break;
            case TimeManager.TimeState.Paused:
                targetColor = pausedColor;
                break;
        }

        if (materialInstance != null)
        {
            materialInstance.color = targetColor;
        }
    }

    // Debug visualization - shows the path in Scene view
    private void OnDrawGizmos()
    {
        if (snapshots.Count > 1)
        {
            Gizmos.color = Color.cyan;
            var node = snapshots.First;
            while (node != null && node.Next != null)
            {
                Gizmos.DrawLine(node.Value.position, node.Next.Value.position);
                node = node.Next;
            }
        }
    }
}