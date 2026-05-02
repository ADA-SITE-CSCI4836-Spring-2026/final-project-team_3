using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Look")]
    public float mouseSensitivity = 100f;
    public Transform cameraTransform;

    [Header("Combat")]
    public float attackRange = 50f;
    public int attackDamage = 1;
    public float attackCooldown = 0.5f;
    public int maxHealth = 5;
    public LayerMask attackLayer;

    private CharacterController cc;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float attackTimer = 0f;
    private int currentHealth;

    [Header("Gun")]
    public GameObject muzzleFlash;        // small bright sphere at gun tip
    public float fireRate = 0.15f;
    private float nextFireTime = 0f;
    private bool isFiring = false;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        currentHealth = maxHealth;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Look();
        Move();


        // Hold mouse to fire (like Valorant auto)
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }



    void Shoot()
    {
        // Muzzle flash
        if (muzzleFlash != null)
            StartCoroutine(ShowMuzzleFlash());

        // Raycast from center of screen
        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, attackRange, attackLayer))
        {
            // Spawn bullet impact effect at hit point
            SpawnImpact(hit.point, hit.normal);

            hit.collider.GetComponent<Crystal>()?.Destroy();
            hit.collider.GetComponent<BossEnemy>()?.TakeDamage(attackDamage);
        }
    }

    IEnumerator ShowMuzzleFlash()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        muzzleFlash.SetActive(false);
    }

    void SpawnImpact(Vector3 point, Vector3 normal)
    {
        // Simple white flash sphere at hit point
        GameObject impact = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        impact.transform.position = point;
        impact.transform.localScale = Vector3.one * 0.1f;
        Destroy(impact, 0.1f);
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        if (cc.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetKeyDown(KeyCode.Space) && cc.isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        cc.Move((move * moveSpeed + velocity) * Time.deltaTime);
    }

    void Attack()
    {
        attackTimer = attackCooldown;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, attackRange, attackLayer))
        {
            hit.collider.GetComponent<Crystal>()?.Destroy();
            hit.collider.GetComponent<BossEnemy>()?.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"Player HP: {currentHealth}");
        if (currentHealth <= 0)
            GameManager.Instance.OnPlayerDied();
    }
}