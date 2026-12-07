
using UnityEngine;
using UnityEngine.UI;

public class healthbar : MonoBehaviour
{
    public Health hp;
    public Image totalHP;
    public Image currentHP;

    public float totalHearts = 10;

    private void Start()
    {
        totalHP.fillAmount = hp.maxHP / totalHearts;
    }
    void Update()
    {
        currentHP.fillAmount = hp.currentHP / totalHearts;
    }
}
