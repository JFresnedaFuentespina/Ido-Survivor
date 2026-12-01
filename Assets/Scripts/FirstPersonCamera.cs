
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerBody;
    [SerializeField] private Rigidbody playerRb;

    [Header("Settings")]
    [SerializeField] private float sensitivity = 100f;

    private float xRotation = 0f;
    private float mouseX;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Rotación vertical de la cámara
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void FixedUpdate()
    {
        // Rotación horizontal del personaje
        Quaternion rotation = Quaternion.Euler(0f, mouseX, 0f);

        playerRb.MoveRotation(playerRb.rotation * rotation);

        mouseX = 0f;
    }
}
