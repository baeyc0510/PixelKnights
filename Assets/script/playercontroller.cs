using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    [SerializeField] float speed = 5.0f;
    public Rigidbody2D body;
    SpriteRenderer sprite;
    Animator anim;
    BoxCollider2D box;
    float xDir, jumpCollDown;
    public float jumpPower = 7f;
    int jumpCut;

    void Start()
    {
        if (!body) body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        box = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt) && jumpCut < 2)
        {
            anim.SetTrigger("IsJump");
            body.velocity = Vector2.zero;
            body.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
            jumpCut++;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.name)
        {
            case "imsiqkfvks":
                jumpCut = 0;
                break;
        }
    }
    // Update is called once per frame
    void Update()
    {
        xDir = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(xDir * speed, body.velocity.y);

        if (Input.GetKeyDown(KeyCode.LeftControl))
            {
            Attack();
        }
        Turn();
        Walk();
    }

    void Attack()
    {
        anim.SetTrigger("IsAttack");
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


}
