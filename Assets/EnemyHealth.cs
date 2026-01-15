using UnityEngine;
using UnityEngine.UI; // Needed for UI

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    int currentHealth;

    public Image healthBar; // The Green Bar

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Update the Green Bar
        if (healthBar != null)
        {
            // We divide by maxHealth to get a number between 0 and 1
            healthBar.fillAmount = (float)currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Tell the GameManager who died (use the object's name)
        GameManager.instance.EndGame(gameObject.name);

        // Instead of Destroying (which breaks the camera/errors), just turn off the sprite
        gameObject.SetActive(false);
    }
}