using UnityEngine;

public class Food : MonoBehaviour
{
    public float healAmount = 2f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();

            if (playerHealth != null)
            {
                if (playerHealth.currentHP < playerHealth.maxHP)
                {
                    playerHealth.Heal(healAmount);
                    Destroy(gameObject);
                }
            }
        }
    }
}