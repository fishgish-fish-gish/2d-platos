
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class geia : MonoBehaviour
{
    private Rigidbody2D body;
    private Animator anim;

    [SerializeField] private float speed = 10;
    [SerializeField] private float jumpForce = 10;
    [SerializeField] private float flySpeed = 8;

    public bool onGround = true;
    public float horizontalmovement;

    private bool canFly = true;
    private bool isFlying = false;
    private bool isDead = false;

    private float originalGravity;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        originalGravity = body.gravityScale;
    }

    void Update()
    {
        if (isDead) return;

        horizontalmovement = Input.GetAxis("Horizontal");

        // Normal movement
        if (!isFlying)
        {
            body.linearVelocity = new Vector2(
                horizontalmovement * speed,
                body.linearVelocity.y
            );
        }

        // Flip character
        if (horizontalmovement > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (horizontalmovement < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // Normal jump
        if (Input.GetKeyDown(KeyCode.Space) && onGround && !isFlying)
        {
            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                jumpForce
            );

            onGround = false;
            anim.SetTrigger("jump");
        }

        // Start flying
        if (Input.GetKeyDown(KeyCode.F) && canFly && !isFlying)
        {
            StartCoroutine(Fly());
        }

        anim.SetBool("Run", horizontalmovement != 0);
        anim.SetBool("grounded", onGround);
    }

    IEnumerator Fly()
    {
        isFlying = true;
        canFly = false;
        onGround = false;

        body.gravityScale = 0;
        anim.Play("jump");

        float timer = 0f;

        while (timer < 5f)
        {
            float verticalMovement = Input.GetKey(KeyCode.S)
                ? -flySpeed
                : flySpeed;

            body.linearVelocity = new Vector2(
                horizontalmovement * speed,
                verticalMovement
            );

            timer += Time.deltaTime;
            yield return null;
        }

        isFlying = false;
        body.gravityScale = originalGravity;

        yield return new WaitForSeconds(3f);

        canFly = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            onGround = true;
        }
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Trap") && !isDead)
        {
            isDead = true;
            StopAllCoroutines();

            body.linearVelocity = Vector2.zero;
            body.gravityScale = 0;

            anim.SetTrigger("death ig");

            Invoke(nameof(RestartScene), 1.5f);
        }
    }

    void RestartScene()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public bool CanAttack()
    {
        return onGround && horizontalmovement == 0;
    }
}
