using UnityEngine;

public class PlayerAttack : MonoBehaviour
{

    private geia pm;
    private Animator anim;
    public float attackCooldown; // kathe pote tha rixnw
    private float cooldownTimer; // timer gia ton xrono metaksy twn piou piou
    public Transform fp;   // to allo einai to allo
    public GameObject[] fbs; //auto einai auti fbs apo tis balles mou
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        pm = GetComponent<geia>();
    }

    // Update is called once per frame
    void Update()
    {   //Input.GetMouseButton(0) gia left mouse button (LMB)
        if (Input.GetKeyDown(KeyCode.E) && pm.CanAttack() && cooldownTimer > attackCooldown)
        {
            anim.SetTrigger("attack");
            cooldownTimer = 0;
            GameObject fb = fbs[FindFireball()];
            fb.transform.position = fp.position;
            fb.GetComponent<bala>().SetDirection(Mathf.Sign(transform.localScale.x));
        }
        cooldownTimer += Time.deltaTime;
    }

    private int FindFireball()
    {
        for (int i = 0; i < fbs.Length; i++)
        {
            if (!fbs[i].activeInHierarchy)
            {
                return i;
            }
        }
        return 0;
    }
}
