using UnityEngine;
using System.Collections;

public interface IDamageable
{
    void TakeDamage(int damage);
}

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float _speed = 5f;
    [SerializeField] float _rotationSpeed = 5f;

    [Header("Dash")]
    [SerializeField] float dashForce = 8f;
    [SerializeField] float dashDuration = 0.6f;
    [SerializeField] float dashCooldown = 1f;

    [Header("Jump")]
    [SerializeField] float JumpForce;

    [Header("Combat")]
    [SerializeField] Animator animator;
    [SerializeField] WeaponDamage weapon;
    [SerializeField] float comboResetTime = 0.8f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip attack1Clip;
    [SerializeField] private AudioClip attack2Clip;
    [SerializeField] private AudioClip attack3Clip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip jumpClip;

    private Rigidbody rb;
    private Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

    float horizontal;
    float vertical;

    bool isDashing = false;
    bool canDash = true;
    bool isGrounded;

    Vector3 dashDirection;

    int comboStep = 0;
    float comboTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator.SetTrigger("start");
    }

    void Update()
    {
        // Input
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && canDash)
        {
            StartCoroutine(Dash());
        }

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.F) && isGrounded)
        {
            Jump();
        }

        HandleComboTimer();
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.MovePosition(rb.position + dashDirection * dashForce * Time.fixedDeltaTime);
        }
        else
        {
            Movement();
        }
    }

    void Movement()
    {
        Vector3 movement = new Vector3(horizontal, 0, vertical);

        // Movement
        if (movement != Vector3.zero)
        {
            Vector3 movePosition = rb.position + movement.normalized * _speed * Time.fixedDeltaTime;
            rb.MovePosition(movePosition);
            animator.SetBool("Running", true);
        }
        else
        {
            animator.SetBool("Running", false);
        }

        // Mouse rotation
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 lookDir = hitPoint - transform.position;
            lookDir.y = 0f;

            if (lookDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDir);
                rb.MoveRotation(Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    _rotationSpeed * Time.fixedDeltaTime
                ));
            }
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        animator.SetBool("isDashing", true);

        AudioManager.Instance.PlaySFX(dashClip);

        dashDirection = new Vector3(horizontal, 0, vertical).normalized;
        if (dashDirection == Vector3.zero)
            dashDirection = transform.forward;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        animator.SetBool("isDashing", false);

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void Jump()
    {
        isGrounded = false;
        animator.SetBool("IsGrounded", false);

        rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        AudioManager.Instance.PlaySFX(jumpClip);
    }

    void Attack()
    {
        comboTimer = 0f;
        comboStep++;

        if (comboStep == 1)
        {
            animator.SetTrigger("Attack1");
            AudioManager.Instance.PlaySFX(attack1Clip);
        }
        else if (comboStep == 2)
        {
            animator.SetTrigger("Attack2");
            AudioManager.Instance.PlaySFX(attack2Clip);
        }
        else if (comboStep >= 3)
        {
            animator.SetTrigger("Attack3");
            AudioManager.Instance.PlaySFX(attack3Clip);
            comboStep = 0;
        }
    }

    void HandleComboTimer()
    {
        if (comboStep > 0)
        {
            comboTimer += Time.deltaTime;
            if (comboTimer > comboResetTime)
                ResetCombo();
        }
    }

    void ResetCombo()
    {
        comboStep = 0;
        comboTimer = 0f;
    }

    // Animation Events
    public void EnableWeaponDamage()
    {
        weapon.EnableDamage();
    }

    public void DisableWeaponDamage()
    {
        weapon.DisableDamage();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("IsGrounded", true);
        }
    }
}