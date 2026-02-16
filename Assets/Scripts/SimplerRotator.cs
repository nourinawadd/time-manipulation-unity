using UnityEngine;
public class SimpleRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 80, 0);

    private void Update()
    {
        // Don't rotate during pause or rewind
        if (TimeManager.Instance != null)
        {
            var state = TimeManager.Instance.CurrentState;
            if (state == TimeManager.TimeState.Paused || 
                state == TimeManager.TimeState.Rewinding)
            {
                return;
            }
        }

        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}