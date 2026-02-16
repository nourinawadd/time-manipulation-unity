using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 startPosition;
    [SerializeField] private Vector3 endPosition;
    [SerializeField] private float speed = 2f;
    [SerializeField] private bool autoSetup = true;

    private Vector3 targetPosition;
    private bool movingToEnd = true;

    private void Start()
    {
        if (autoSetup)
        {
            startPosition = transform.position;
            endPosition = transform.position + new Vector3(5, 0, 0); // Move 5 units to the right
        }
        
        targetPosition = endPosition;
    }

    private void Update()
    {
        // Don't move during pause or rewind
        if (TimeManager.Instance != null)
        {
            var state = TimeManager.Instance.CurrentState;
            if (state == TimeManager.TimeState.Paused || 
                state == TimeManager.TimeState.Rewinding)
            {
                return;
            }
        }

        // Move towards target
        transform.position = Vector3.MoveTowards(
            transform.position, 
            targetPosition, 
            speed * Time.deltaTime
        );

        // Switch direction when reached
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            if (movingToEnd)
            {
                targetPosition = startPosition;
                movingToEnd = false;
            }
            else
            {
                targetPosition = endPosition;
                movingToEnd = true;
            }
        }
    }

    // Visual debug - shows the path
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(startPosition, endPosition);
        Gizmos.DrawWireSphere(startPosition, 0.3f);
        Gizmos.DrawWireSphere(endPosition, 0.3f);
    }
}