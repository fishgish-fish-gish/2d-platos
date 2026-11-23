using UnityEngine;
using UnityEngine.UI;
public class healthbar : MonoBehaviour
{
    public Health hp;
    public Image totalHP;
    public Image currentHP;

    public float totalHearts = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalHP.fillAmount = hp.currentHP / totalHearts;
    }

    // Update is called once per frame
    void Update()
    {
        currentHP.fillAmount = hp.currentHP / totalHearts;
    }
}
