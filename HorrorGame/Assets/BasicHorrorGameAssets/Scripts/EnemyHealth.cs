using UnityEngine;
using UnityEngine.UI; // Wajib ada

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    // Ganti Slider menjadi Image agar bisa ditarik Image hijau kamu
    public Image healthBarFill;
    public Animator animator;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        // Menghitung persentase fill (0 sampai 1)
        healthBarFill.fillAmount = (float)currentHealth / maxHealth;
    }

    private void Die()
    {
        if (animator != null) animator.SetBool("Death", true);
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject, 2f);
    }
}