using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class CharacterMovement : MonoBehaviour
{
    Rigidbody rb;
    Animator animator;

    public Camera playerCamera;

    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float rotationSpeed = 10f;

    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    private bool isGrounded;

    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;


    public float score = 0f;
    public Text scoreText;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void FixedUpdate()
    {
        GroundCheck();
        Move();
        Rotate();
        Jump();
        BetterJump();
        UpdateAnimator();
    }

    // Cek tanah pake raycast
    void GroundCheck()
    {
        float rayLength = 0.3f;
        Vector3 origin = transform.position + Vector3.up * 0.05f;

        isGrounded = Physics.Raycast(origin, Vector3.down, rayLength, groundLayer);

    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        forward.y = 0;
        right.y = 0;

        Vector3 moveDirection = (forward * moveZ + right * moveX).normalized;

        Vector3 targetVelocity = moveDirection * moveSpeed;
        Vector3 velocityChange = targetVelocity - new Vector3(rb.velocity.x, 0, rb.velocity.z);

        rb.AddForce(velocityChange, ForceMode.VelocityChange);
    }

    void Rotate()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * moveZ + right * moveX).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            ));
        }
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Reset vertical velocity biar lompat konsisten
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);

            // Add jump force
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

            animator.SetTrigger("jumpTrigger");
        }
    }
    void BetterJump()
    {
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector3.up * Physics.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }


    void UpdateAnimator()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        bool isMoving = moveX != 0 || moveZ != 0;
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isGrounded", isGrounded);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Point"))
        {
            Destroy(other.gameObject);
            AddScore();
        }
    }

    void AddScore()
    {
        score++;

        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (score == 15)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

}