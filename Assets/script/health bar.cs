
using UnityEngine;
using UnityEngine.UI;

public class healthbar : MonoBehaviour
{
    public Health hp;
    public Image totalHP;
    public Image currentHP;

    public float totalHearts = 10;

    void Update()
    {
        totalHP.fillAmount = hp.maxHP / totalHearts;
        currentHP.fillAmount = hp.currentHP / totalHearts;
    }
}
