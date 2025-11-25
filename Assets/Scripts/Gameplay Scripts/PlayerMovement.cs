using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;
    bool isFacingRight = true;
    BoxCollider2D playerCollider;

    [Header ("Movement")]
    public float moveSpeed = 5f;
    float horizontalMovement;

    [Header ("Jumping")]
    public float jumpPower = 10f;
    public int maxJumps = 2;
    int jumpsRemaining;


    [Header ("Ground Check")]
    public Transform groundCheckPos;
    public Vector2 GroundCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask groundLayer; //Checks if player is touching tagged wth ground
    bool isGrounded;
    bool isOnPlatform;

    [Header ("Gravity")]
    public float baseGravity = 2f;
    public float maxFallSpeed = 18f;
    public float fallSpeedMultiplier = 2f;

     [Header ("Wall Check")]
    public Transform wallCheckPos;
    public Vector2 wallCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask wallLayer; //Checks if player is touching tagged wth ground

    [Header ("WallMovement")]
    public float wallSlideSpeed = 2;
    bool isWallSliding;

    //Wall Jumping
    bool isWallJumping;
    float wallJumpDirection;
    float wallJumpTime = 0.5f;
    float wallJumpTimer;
    public Vector2 wallJumpPower = new Vector2(3f, 10f);
    
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Testing Debug");

        playerCollider = GetComponent<BoxCollider2D>();

        // Check if the level is Level2 (buildIndex 2) and set facing direction to left
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            isFacingRight = false;
            FlipInstantly();
        }
    }

    // Update is called once per frame
    void Update()
    {
        groundCheck();
        Gravity();
        processWallSlide();
        ProcessWallJump();

        if (!isWallJumping)
        {
            rb.velocity = new Vector2(horizontalMovement * moveSpeed, rb.velocity.y);
            Flip();
        }

        animator.SetFloat("yVelocity", rb.velocity.y);
        animator.SetFloat("magnitude", rb.velocity.magnitude);
        animator.SetBool("isWallSliding", isWallSliding);
    }

    private void Gravity()
    {
        if(rb.velocity.y < 0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultiplier; //Fall speed is increasing 
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -maxFallSpeed));
        }
        else 
        {
            rb.gravityScale = baseGravity;
        }
    }

    private void processWallSlide()
    {
        if(!isGrounded & WallCheck() & horizontalMovement != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -wallSlideSpeed));
        }
        else 
        {
            isWallSliding = false;
        }
    }

    private void ProcessWallJump()
    {
        if (isWallSliding)
        {
            isWallJumping = false;
            wallJumpDirection = -transform.localScale.x;
            wallJumpTimer = wallJumpTime;

            CancelInvoke(nameof(CancelWallJump));
        }
        else if (wallJumpTimer > 0f)
        {
            wallJumpTimer -= Time.deltaTime;
        }
    }

    private void CancelWallJump()
    {
        isWallJumping = false;
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    private bool WallCheck()
    {
        bool wasTouchingWall = isWallSliding;
        isWallSliding = Physics2D.OverlapBox(wallCheckPos.position, wallCheckSize, 0, wallLayer);

        if (isWallSliding && !wasTouchingWall)
        {
            jumpsRemaining = maxJumps;
        }

        return isWallSliding;
    }
    
    private void groundCheck()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapBox(groundCheckPos.position, GroundCheckSize, 0, groundLayer);

        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private IEnumerator DisablePlayerCollider(float disableTime)
    {
        playerCollider.enabled = false;
        yield return new WaitForSeconds(disableTime);
        playerCollider.enabled = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = false;
        }
    }

    public void Drop(InputAction.CallbackContext context)
    {
        if(context.performed && isGrounded && isOnPlatform && playerCollider.enabled)
        {
            //Coroutine is on platform
            StartCoroutine(DisablePlayerCollider(0.25f));
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Reset jumps when touching a wall or ground
            if (isGrounded || isWallSliding)
            {
                jumpsRemaining = maxJumps;
            }

            // Wall Jump logic
            if (isWallSliding)
            {
                isWallJumping = true;
                rb.velocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
                wallJumpTimer = 0;
                
                // Reset jumps after wall jump (allow one extra jump)
                jumpsRemaining = maxJumps - 1;
                animator.SetTrigger("jump");

                if (transform.localScale.x != wallJumpDirection)
                {
                    isFacingRight = !isFacingRight;
                    Vector3 ls = transform.localScale;
                    ls.x *= -1f;
                    transform.localScale = ls;
                }

                Invoke(nameof(CancelWallJump), wallJumpTime + 0.1f);
            }
            // Normal Jump logic
            else if (jumpsRemaining > 0)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpPower);

                if (jumpsRemaining == 1)
                {
                    animator.SetTrigger("doubleJump");
                }
                else
                {
                    animator.SetTrigger("jump");
                }

                jumpsRemaining--;
            }
        }
    }

    private void Flip()
    {
        if (isFacingRight && horizontalMovement < 0 || !isFacingRight && horizontalMovement > 0)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }

    private void FlipInstantly()
    {
        Vector3 ls = transform.localScale;
        ls.x = Mathf.Abs(ls.x) * -1f; // Ensure the sprite is facing left
        transform.localScale = ls;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, GroundCheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheckPos.position, wallCheckSize);
    }
}
