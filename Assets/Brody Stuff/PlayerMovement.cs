using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jump = 12f;
    [SerializeField] private float wallJump = 8f;
    [SerializeField] private float wallJumpLock = 0.2f;
    [SerializeField] private float bounce = 28;
    private bool grounded;
    private bool walled;
    private int wallSide; //-1 right, 1 left
    private int groundSide; //-1 above 1 below
    private float wallJumpTimer;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        // Countdown timer for wall jump lock
        if (wallJumpTimer > 0)
        {
            wallJumpTimer -= Time.deltaTime;
        }

        // timer for horizontal control
        if (wallJumpTimer <= 0)
        {
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);
        }
        // flip the little guy
        if (horizontalInput > 0.01f)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else if (horizontalInput < 0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKey(KeyCode.Space) && grounded)
        {
            if (groundSide == 1)
            {
                body.velocity = new Vector2(body.velocity.x, jump);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space) && walled && !grounded)
        {
            // Jump off wall
            body.velocity = new Vector2(wallSide * wallJump, jump);
            wallJumpTimer = wallJumpLock;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = true;
            if (collision.transform.position.y > transform.position.y)
                groundSide = -1;  // ground is above
            else
                groundSide = 1; // ground is below
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            walled = true;

            // Decide which side the wall is on by comparing positions
            if (collision.transform.position.x > transform.position.x)
                wallSide = -1;  // Wall is to the right
            else
                wallSide = 1; // Wall is to the left
        }
        else if (collision.gameObject.CompareTag("Bouncy"))
        {
            if (collision.transform.position.y < transform.position.y)
            {
                body.velocity = new Vector2(body.velocity.x, bounce);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = false;
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            walled = false;
        }
    }
}
