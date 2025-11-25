using UnityEngine;
using System;
using TMPro;

public class Move : MonoBehaviour
{
    public float moveSpeed = 5f;
    public TMP_Text scoreText;
    private int score = 0;
    private bool isGrounded = true;

    public TMP_Text messageText;

    private Animator animator;
    private Rigidbody2D rb;
    private bool gameLocked;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        messageText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (gameLocked) return;
        Jump();
        float horizontal = Input.GetAxis("Horizontal");
        if (horizontal > 0.01f)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        else if (horizontal < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        Vector3 movement = new Vector3(horizontal, 0f, 0f);
        transform.position += movement * Time.deltaTime * moveSpeed;
        animator.SetFloat("MoveValue", Math.Abs(horizontal));


    }

    private void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(new
            Vector2(0f, 7f), ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetBool("IsJumping", true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("IsJumping", false);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Coin")
        {
            score++;
            scoreText.text = "Score: " + score;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Finish"))
        {
            if (HasAllCoins())
            {
                ShowMessage("Level Complete!");
                gameLocked = true;
            }
            else
            {
                ShowMessage("Collect 10 coins first!");
            }
        }
    }

    public bool HasAllCoins()
    {
        return score >= 10;
    }
    
    private void ShowMessage(string msg)
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(msg));
    }

    private System.Collections.IEnumerator ShowMessageRoutine(string msg)
    {
        messageText.text = msg;
        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        messageText.gameObject.SetActive(false);
    }

}