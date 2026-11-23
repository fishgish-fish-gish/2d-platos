using UnityEngine;

public class bala : MonoBehaviour
{
    private Collider2D coll;
    private Animator anim;

    public float speed;
    public float direction;
    public bool hit;  // ????????????????????????????????????????????????????????????????????????
    private float lifetime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float movement = speed * direction * Time.deltaTime;
        transform.Translate(movement, 0, 0);

        lifetime += Time.deltaTime;
        if (lifetime > 2)
        {
            gameObject.SetActive(false);//i love skibidi travis playes feet mmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm 676767676767676767676576767
        }
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        coll.enabled = false; //deactivat to 67monster
        hit = true;
    }
    public void SetDirection(float dir)
    {
        lifetime = 0;
        direction = dir;
        hit = false;
        gameObject.SetActive(true);
        //coll.enabled = true;

        float directione = transform.localScale.x;
        if (Mathf.Sign(directione) != dir)
        {
            directione = -directione;
        }



        transform.localScale = new Vector3(directione,
            transform.localScale.y,transform.localScale.z);
    }
}
