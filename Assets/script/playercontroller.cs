using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    [SerializeField] float speed = 5.0f;
    [SerializeField] float jumpSpeed = 3.0f;
    [SerializeField] LayerMask jumpGround;
    [SerializeField] GameObject fireBallPrefab;
    [Header("Multiple Jump")]
    [SerializeField] int extraJumps = 1;
    [SerializeField] int jumpCount = 0;
    [Header("Wall Jump Power")]
    [SerializeField] float wallJumpX = 1500f;
    [SerializeField] float wallJumpY = 600f;
    Rigidbody2D body;
    SpriteRenderer sprite;
    Animator anim;
    BoxCollider2D box;
    float xDir, jumpCollDown;
    // Start is called before the first frame update
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        box = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        xDir = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(xDir * speed, body.velocity.y);
        //점프
        if (Input.GetKeyDown(KeyCode.LeftAlt))
        {
            Jump();
        } else if(Input.GetKeyUp(KeyCode.LeftAlt) && body.velocity.y > 0)
        {
            body.velocity = new Vector2(body.velocity.x, body.velocity.y / 2f);
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            Attack();
        }
        if (OnWall() && !IsGrounded())
            body.gravityScale = 0f;
        if (jumpCollDown > 0.2f)
            body.gravityScale = 1f;
        jumpCollDown += Time.deltaTime;
        anim.SetBool("IsGround", IsGrounded());
        //플레이어 방향 바꾸기
        Turn();
        //스탠딩/걷기 전환
        Walk();
    }

    //bool CanAttack()
    //{
    //    return xDir == 0 && IsGrounded() && !OnWall();
    //}

    void Attack()
    {
        anim.SetTrigger("IsAttack");
    }

    void Jump()
    {
        if (IsGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
            anim.SetTrigger("IsJump");
            jumpCount = extraJumps;
        } 
        else if (OnWall())
        {
            jumpCollDown = 0f;
            float dir = 1f;
            if (!sprite.flipX)
                dir = -1f;
                body.AddForce(new Vector2(wallJumpX * dir, wallJumpY));
        } 
        else if (jumpCount > 0)
        {
            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
            anim.SetTrigger("IsJump");
            jumpCount--;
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

    bool IsGrounded()
    {
        return Physics2D.BoxCast(box.bounds.center, box.bounds.size, 0f, Vector2.down, 0.1f, jumpGround);
    }

    bool OnWall()
    {
        bool left = Physics2D.BoxCast(box.bounds.center, box.bounds.size, 0f, Vector2.left, 0.1f, jumpGround);
        bool right = Physics2D.BoxCast(box.bounds.center, box.bounds.size, 0f, Vector2.right, 0.1f, jumpGround);
        return left || right;
    }
}

    