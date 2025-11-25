using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public float bounceForce = 10f;
    public Animator animator;
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HandlePlayerBounce(collision.gameObject);
            animator.SetTrigger("Bounce");

            // Start coroutine to reset the animator state back to Idle
            StartCoroutine(ResetToIdle());
        }
    }

    private void HandlePlayerBounce(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb)
        {
            // Reset Player velocity
            rb.velocity = new Vector2(rb.velocity.x, 0f);

            // Apply bounce force
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        }
    }

    private IEnumerator ResetToIdle()
    {
        yield return new WaitForSeconds(1f); // Wait for 1 second
        animator.SetTrigger("Idle"); // Reset animation to Idle
    }
}
