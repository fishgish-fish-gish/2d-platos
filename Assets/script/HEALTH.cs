
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP = 3;
    public float startHP = 3;

    public float currentHP { get; private set; }
    private Animator anim;

    void Awake()
    {
        currentHP = startHP;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHP = Mathf.Clamp(currentHP - damage, 0, maxHP);
        if (currentHP < 0)
        {

        }
        else
        {
            anim.SetTrigger("death ig");
            GetComponent<geia>().enabled= false;
            GetComponent<PlayerAttack>().enabled = false;
        }
    }

    public void Heal(float amount)
    {
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
    }

    public void IncreaseMaxHealth()
    {
        maxHP += 1;
    }
}
