using UnityEngine;
[System.Serializable]
public struct TransformSnapshot
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public float timestamp;

    public TransformSnapshot(Transform transform, float time)
    {
        position = transform.position;
        rotation = transform.rotation;
        scale = transform.localScale;
        timestamp = time;
    }

    public void ApplyTo(Transform transform)
    {
        transform.position = position;
        transform.rotation = rotation;
        transform.localScale = scale;
    }
}

[System.Serializable]
public struct PhysicsSnapshot
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public Vector3 velocity;
    public Vector3 angularVelocity;
    public float timestamp;

    public PhysicsSnapshot(Transform transform, Rigidbody rb, float time)
    {
        position = transform.position;
        rotation = transform.rotation;
        scale = transform.localScale;
        velocity = rb != null ? rb.linearVelocity : Vector3.zero;
        angularVelocity = rb != null ? rb.angularVelocity : Vector3.zero;
        timestamp = time;
    }

    public void ApplyTo(Transform transform, Rigidbody rb)
    {
        transform.position = position;
        transform.rotation = rotation;
        transform.localScale = scale;
        
        // Only set velocity if rigidbody is NOT kinematic
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = velocity;
            rb.angularVelocity = angularVelocity;
        }
    }
}