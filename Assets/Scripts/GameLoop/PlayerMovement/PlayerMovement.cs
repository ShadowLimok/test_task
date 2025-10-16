using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;

    [Header("Movement stats")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayDistance = 0.6f;

    [Header("Inputs")]
    private float inputX;
    private string jumpKey = "space";
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        if(Input.GetKeyDown(jumpKey))
        {
            if(isGrounded)
            Jump();
        }
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        if(inputX < 0f)
        {
            sprite.flipX = false;
        }
        else if(inputX > 0f)
        {
            sprite.flipX = true;
        }
        isGrounded = IsGrounded();
    }
    private void FixedUpdate()
    {
        Move();
    }
    private bool IsGrounded()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);
        return isGrounded;
    }
    private void Move()
    {
        rb.velocity = new Vector2(inputX * speed, rb.velocity.y);
    }
    private void Jump()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
}
