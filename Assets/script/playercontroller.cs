using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playercontroller : MonoBehaviour
{
    public Rigidbody2D rb;
    Rigidbody2D body;
    [SerializeField] float speed = 5.0f;
    public float jumpPower = 3;
    int jumpCut;
    SpriteRenderer sprite;
    BoxCollider2D box;
    float xDir;
    Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        xDir = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(xDir * speed, body.velocity.y);

        if (Input.GetKeyDown(KeyCode.LeftAlt) && jumpCut < 2)
        {
            Jump();
        }

        Walk();
        Turn();

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            Attack();
        }

    }

    void Jump()
    {
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        jumpCut++;
        anim.SetTrigger("IsJump");
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.name)
        {
            case "Ground":
                jumpCut = 0;
                break;
        }
    }

    void Walk()
    {
        anim.SetBool("IsWalk", xDir != 0);
    }
    void Turn()
    {
        if (xDir > 0f)
        {
            sprite.flipX = false;
        }
        else if (xDir < 0f)
        {
            sprite.flipX = true;
        }
    }
    void Attack()
    {
        anim.SetTrigger("IsAttack1");
    }
}
