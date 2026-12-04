using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float maxHealth;

    private Collider collider;
    private float currentHealth;
    void Start()
    {
        collider = GetComponent<Collider>();
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Damage(float amount)
    {
        if (currentHealth - amount <= 0)
        {
            currentHealth = 0;
        }
        else
        {
            currentHealth -= amount;
        }

        CheckDeath();
    }

    public void CheckDeath()
    {
        if (IsDead())
        {
            Die();
        }
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void Die()
    {
        collider.enabled = false;
        Destroy(gameObject, 3f);
    }
}
