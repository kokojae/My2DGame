using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput = Vector2.zero;
    private Rigidbody2D rb = null;
    [SerializeField] private float moveSpeed = 100f;
    [SerializeField] private float jumpForce = 10f;
    private bool isGrounded = true;
    [SerializeField] private Vector2 boxSize = Vector2.one;
    [SerializeField] private float castDistance = 1f;
    [SerializeField] private LayerMask groundLayer;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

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
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.down * castDistance, boxSize);
    }

    void FixedUpdate()
    {
        // Debug.Log("PlayerController FixedUpdate Called");
        rb.linearVelocity = new Vector2(
            moveInput.x * moveSpeed * Time.deltaTime,
            rb.linearVelocity.y
        );
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("PlayerController Update Called");
        isGrounded = Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer);

        animator.SetFloat("Speed", math.abs(rb.linearVelocity.x));
        animator.SetFloat("Lift", rb.linearVelocity.y);
        animator.SetBool("IsJumping", !isGrounded);

        if (moveInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput.x < 0)
        {
            spriteRenderer.flipX = true;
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

    public void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
        Debug.Log("PlayerController OnMove Called: " + moveInput);
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log("PlayerController OnMoveInput Called: " + moveInput);
    }

    public void OnJump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}
