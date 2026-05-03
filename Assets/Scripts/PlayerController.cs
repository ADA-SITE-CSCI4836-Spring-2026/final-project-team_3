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
    public float mouseSensitivity = 0.1f;
    public Transform cameraTransform;

    [Header("Combat")]
    public float attackRange = 50f;
    public int attackDamage = 1;
    public int maxHealth = 5;
    public LayerMask attackLayer;
    public float fireRate = 0.15f;

    [Header("Gun")]
    public GameObject muzzleFlash;

    private CharacterController cc;
    private Vector3 velocity;
    private float xRotation = 0f;
    private float nextFireTime = 0f;
    private int currentHealth;

    private float smoothMouseX;
    private float smoothMouseY;
    public float smoothTime = 0.05f;
    void Start()
    {
        cc = GetComponent<CharacterController>();
        currentHealth = maxHealth;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        Move();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        smoothMouseX = Mathf.Lerp(smoothMouseX, mouseX, 1f / smoothTime * Time.deltaTime);
        smoothMouseY = Mathf.Lerp(smoothMouseY, mouseY, 1f / smoothTime * Time.deltaTime);

        xRotation -= smoothMouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * smoothMouseX);
    }

    void Move()
    {
        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.D)) x = 1f;
        if (Input.GetKey(KeyCode.A)) x = -1f;
        if (Input.GetKey(KeyCode.W)) z = 1f;
        if (Input.GetKey(KeyCode.S)) z = -1f;

        Vector3 move = transform.right * x + transform.forward * z;

        if (cc.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetKeyDown(KeyCode.Space) && cc.isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        cc.Move((move.normalized * moveSpeed + velocity) * Time.deltaTime);
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            StartCoroutine(ShowMuzzleFlash());

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        Debug.DrawRay(cameraTransform.position, cameraTransform.forward * attackRange, Color.red, 1f);

        if (Physics.Raycast(ray, out RaycastHit hit, attackRange, attackLayer))
        {
            Debug.Log("Hit: " + hit.collider.gameObject.name);
            SpawnImpact(hit.point);
            hit.collider.GetComponent<BossEnemy>()?.TakeDamage(attackDamage);
        }
        else
        {
            Debug.Log("Missed - nothing hit");
        }
    }
    IEnumerator ShowMuzzleFlash()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        muzzleFlash.SetActive(false);
    }

    void SpawnImpact(Vector3 point)
    {
        GameObject impact = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        impact.transform.position = point;
        impact.transform.localScale = Vector3.one * 0.05f;
        Destroy(impact.GetComponent<Collider>());
        Destroy(impact, 0.1f);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
            GameManager.Instance.OnPlayerDied();
    }
}