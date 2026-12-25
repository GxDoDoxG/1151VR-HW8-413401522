using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody), typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float jumpForce = 680f;
    [SerializeField] float walkForce = 30f;
    [SerializeField] float maxWalkSpeed = 3f;
    [SerializeField] float gravityScale = 3f;
    [SerializeField] float fallLimitY = -8f;

    [Header("References")]
    [SerializeField] GroundCheck groundCheck;
    [SerializeField] Transform model;

    [Header("Audio")]
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip landSound;

    static readonly int Walking = Animator.StringToHash("Walking");
    static readonly int Grounded = Animator.StringToHash("Grounded");
    static readonly int VelocityY = Animator.StringToHash("VelocityY");

    Rigidbody rb;
    Animator animator;
    AudioSource audioSource;
    int direction;
    bool jumpRequested;
    bool isGrounded = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        direction = 0;
        if (keyboard.rightArrowKey.isPressed) direction += 1;
        if (keyboard.leftArrowKey.isPressed) direction -= 1;

        // 剛起跳時腳底還碰得到雲，所以往上移動時不算著地
        bool wasGrounded = isGrounded;
        isGrounded = groundCheck.IsTouchingCloud && rb.linearVelocity.y < 0.1f;

        if (isGrounded && !wasGrounded)
            audioSource.PlayOneShot(landSound);

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
            jumpRequested = true;

        // 模型轉向移動方向（稍微偏向鏡頭）
        if (direction != 0)
            model.localRotation = Quaternion.Euler(0f, direction > 0 ? 110f : 250f, 0f);

        animator.SetBool(Walking, direction != 0);
        animator.SetBool(Grounded, isGrounded);
        animator.SetFloat(VelocityY, rb.linearVelocity.y);

        if (transform.position.y < fallLimitY)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void FixedUpdate()
    {
        // Rigidbody 沒有 Gravity Scale，自己補上多出來的重力
        rb.AddForce(Physics.gravity * (gravityScale - 1f), ForceMode.Acceleration);

        if (jumpRequested)
        {
            jumpRequested = false;
            rb.AddForce(Vector3.up * jumpForce);
            audioSource.PlayOneShot(jumpSound);
        }

        // 還沒到速度上限才繼續施力
        if (direction != 0 && rb.linearVelocity.x * direction < maxWalkSpeed)
            rb.AddForce(Vector3.right * direction * walkForce);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
            SceneManager.LoadScene("ClearScene");
    }
}
