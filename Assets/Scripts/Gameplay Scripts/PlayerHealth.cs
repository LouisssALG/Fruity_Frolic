using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] GameObject gameOverPanel;
    public int maxHealth = 3;
    private int currentHealth;
    public HeartUI heartUI;
    private SpriteRenderer spriteRenderer;
    
    private bool isInvulnerable = false; // Cooldown to prevent multiple hits
    public float invulnerabilityDuration = 0.5f; // Time between taking damage

    void Start()
    {
        currentHealth = maxHealth;
        heartUI.SetMaxHearts(maxHealth);

        spriteRenderer = GetComponent<SpriteRenderer>();
        gameOverPanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (isInvulnerable) return; // Prevent multiple hits in a short period

        Trap trap = collision.GetComponent<Trap>();
        if (trap && trap.damage > 0)
        {
            TakeDamage(trap.damage);
        }
    } 

    private void TakeDamage(int damage)
    {
        currentHealth -= damage;
        heartUI.updateHearts(currentHealth);

        //FlashRed
        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            //player dead -- call game over, animation, etc.
            StartCoroutine(GameOverScreen());
        }

        StartCoroutine(DamageCooldown()); // Start cooldown to prevent double hits
    }

    private IEnumerator DamageCooldown()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
    }
    
    private IEnumerator GameOverScreen()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResetHealth()
{
    currentHealth = maxHealth;
    heartUI.SetMaxHearts(maxHealth);
    isInvulnerable = false;
}

}
