using UnityEngine;

public class TurretController : MonoBehaviour
{
    [Header("Target & Rotation")]
    [SerializeField] private Transform target;           // Kéo Player vào đây
    [SerializeField] private Transform turretHead;       // Kéo TurretHead
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Shooting")]
    [SerializeField] private Transform firePoint;        // Kéo Barrel
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireRate = 1.2f;
    [SerializeField] private float range = 12f;

    private float nextFireTime;
    private PlayerHealthUnityEvent playerHealth;  // Thêm để check Player chết

    private void Awake()
    {
        playerHealth = target?.GetComponent<PlayerHealthUnityEvent>();
    }

    private void Update()
    {
        if (target == null || turretHead == null || playerHealth == null) return;

        // Ngừng xoay + bắn nếu Player chết
        if (playerHealth.IsDead)
        {
            return;
        }

        // Xoay mượt nhìn Player
        Vector3 direction = (target.position - turretHead.position).normalized;
        direction.y = 0;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        turretHead.rotation = Quaternion.RotateTowards(
            turretHead.rotation, lookRotation, rotationSpeed * Time.deltaTime);

        // Bắn nếu trong tầm và hết cooldown
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= range && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null) return;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Debug.Log("Turret bắn Player!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}