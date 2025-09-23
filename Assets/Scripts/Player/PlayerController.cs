using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector2 moveInput = Vector2.zero;
    public Rigidbody2D rb = null;
    public float moveSpeed = 100f;
    [SerializeField] private float jumpForce = 10f;
    private bool isGrounded = true;
    [SerializeField] private Vector2 boxSize = Vector2.one;
    [SerializeField] private float castDistance = 1f;
    [SerializeField] private LayerMask groundLayer;
    public Animator animator = null;
    private SpriteRenderer spriteRenderer = null;
    private PlayerStateMachine stateMachine = null;

    void Awake()
    {
        // Debug.Log("PlayerController Awake Called");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Debug.Log("PlayerController Start Called");
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        stateMachine = new PlayerStateMachine(this);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.down * castDistance, boxSize);
    }

    void FixedUpdate()
    {
        // Debug.Log("PlayerController FixedUpdate Called");

        if (stateMachine != null)
            stateMachine.FixedUpdate(Time.deltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log("PlayerController Update Called");
        isGrounded = Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer);

        if (stateMachine != null)
        {
            if (rb.linearVelocity.y > 0.1f)
            {
                stateMachine.ChangeState(PlayerState.JUMP);
            }
            else if (rb.linearVelocity.y < -0.1f)
            {
                stateMachine.ChangeState(PlayerState.FALL);
            }

            if (isGrounded)
            {
                if (Mathf.Abs(moveInput.x) > 0.1f)
                {
                    stateMachine.ChangeState(PlayerState.MOVE);
                }
                else
                {
                    stateMachine.ChangeState(PlayerState.IDLE);
                }
            }

            stateMachine.Update(Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        // Debug.Log("PlayerController LateUpdate Called");
    }

    void OnDestroy()
    {
        // Debug.Log("PlayerController OnDestroy Called");
    }

    void Move()
    {
        if (spriteRenderer != null)
        {
            if (moveInput.x > 0)
            {
                spriteRenderer.flipX = false;
            }
            else if (moveInput.x < 0)
            {
                spriteRenderer.flipX = true;
            }
        }
    }

    public void OnMove(InputValue inputValue)
    {
        // Debug.Log("PlayerController OnMove Called: " + moveInput);

        moveInput = inputValue.Get<Vector2>();

        Move();
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        // Debug.Log("PlayerController OnMoveInput Called: " + moveInput);

        moveInput = context.ReadValue<Vector2>();

        Move();
    }

    void Jump()
    {
        if (rb != null)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    public void OnJump()
    {
        if (isGrounded)
        {
            Jump();
        }
    }

    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            Jump();
        }
    }
}
