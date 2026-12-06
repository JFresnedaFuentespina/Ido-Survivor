
using UnityEngine;

public class Shoot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform shootPoint;

    [Header("Settings")]
    [SerializeField] private float bulletSpeed = 30f;
    [SerializeField] private float maxDistance = 1000f;
    [SerializeField] private GameObject playerBody;

    private Camera playerCamera;

    void Start()
    {
        playerCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ShootBullet();
        }
    }

    void ShootBullet()
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(maxDistance);
        }

        Vector3 direction = (targetPoint - shootPoint.position).normalized;

        GameObject newBullet = Instantiate(
            bullet,
            shootPoint.position,
            Quaternion.LookRotation(direction)
        );

        // Ignorar colisiones con el jugador
        Collider bulletCollider = newBullet.GetComponent<Collider>();
        Collider[] playerColliders = playerBody.GetComponentsInChildren<Collider>();

        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(bulletCollider, playerCollider);
        }

        Rigidbody rb = newBullet.GetComponent<Rigidbody>();
        rb.linearVelocity = direction * bulletSpeed;
    }
}
