using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHP = 5;
    public float startHP = 3;
    public float currentHP { get; private set; } //boiii
    //  no
    void Awake()
    {
        currentHP = startHP;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            TakeDamage(2);
        }
    }

    public void TakeDamage(float damage) //sigma sigma boi sigmai boi like como ce dice como se dice como se dice
    {
        currentHP = Mathf.Clamp(currentHP-damage, 0 ,maxHP);
        if (currentHP > 0)
        {
             //come slap me slap me again
        }
        else
        {
            //oh shiddings????????????????????????????????????????????????????
        }

    }
}
