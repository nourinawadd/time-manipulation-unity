using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class RewindablePhysicsObject : MonoBehaviour, ITimeRewindable
{
    [Header("Visual Feedback")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color rewindColor = Color.cyan;
    [SerializeField] private Color fastForwardColor = Color.yellow;
    [SerializeField] private Color pausedColor = Color.grey;

    private LinkedList<PhysicsSnapshot> snapshots = new LinkedList<PhysicsSnapshot>();
    private Rigidbody rb;
    private Renderer objectRenderer;
    private Material materialInstance;
    private int maxSnapshots;
    private bool wasKinematic;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        wasKinematic = rb.isKinematic;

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
        var snapshot = new PhysicsSnapshot(transform, rb, Time.time);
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
                // Apply the snapshot (position/rotation applied directly)
                snapshots.Last.Value.ApplyTo(transform, rb);
            }
        }
    }

    public void FastForward()
    {
        // For fast forward, just record
        RecordSnapshot();
    }

    public void OnTimeStateChanged(TimeManager.TimeState newState)
    {
        UpdateVisuals(newState);
        
        // Handle physics state - make kinematic during rewind and pause
        switch (newState)
        {
            case TimeManager.TimeState.Normal:
                rb.isKinematic = wasKinematic;
                break;
            case TimeManager.TimeState.Paused:
                rb.isKinematic = true;
                break;
            case TimeManager.TimeState.Rewinding:
                rb.isKinematic = true;
                // Clear velocities when starting rewind
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                break;
            case TimeManager.TimeState.FastForward:
                rb.isKinematic = wasKinematic;
                break;
        }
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

    // Debug visualization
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