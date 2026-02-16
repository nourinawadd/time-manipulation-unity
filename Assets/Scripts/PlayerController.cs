using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody rb;
    private bool isGrounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Freeze rotation so player doesn't tip over
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void Update()
    {
        HandleMovement();
        HandleJump();
    }

    private void HandleMovement()
    {
        // Don't move during pause
        if (TimeManager.Instance != null)
        {
            var state = TimeManager.Instance.CurrentState;
            if (state == TimeManager.TimeState.Paused)
            {
                return;
            }
        }

        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right arrows
        float vertical = Input.GetAxis("Vertical");     // W/S or Up/Down arrows

        Vector3 movement = new Vector3(horizontal, 0, vertical) * moveSpeed;
        
        // Preserve vertical velocity (for jumping/falling)
        movement.y = rb.linearVelocity.y;
        rb.linearVelocity = movement;

        // Rotate towards movement direction
        if (horizontal != 0 || vertical != 0)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(horizontal, 0, vertical));
        }
    }

    private void HandleJump()
    {
        // Check if grounded
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // Visual debug - shows ground check ray
    private void OnDrawGizmos()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * 1.1f);
    }
}