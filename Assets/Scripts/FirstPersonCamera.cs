using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerBody;
    [SerializeField] private Rigidbody playerRb;

    [Header("Hand IK")]
    [SerializeField] private Transform rightHandTarget; // Arrastra aquí RightHandTarget
    [SerializeField] private float handPitchFactor = 0.8f; // 1 = sigue exactamente la cámara, 0.8 = un poco más sutil
    [SerializeField] private float handSmoothSpeed = 15f;

    [Header("Settings")]
    [SerializeField] private float sensitivity = 100f;

    private float xRotation = 0f;
    private float mouseX;
    private Vector3 handInitialOffset;
    private Quaternion handInitialRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (rightHandTarget != null)
        {
            // Guardamos la posición y rotación inicial de la mano respecto a la cámara (CameraTarget)
            handInitialOffset = transform.InverseTransformPoint(rightHandTarget.position);
            handInitialRotation = Quaternion.Inverse(transform.rotation) * rightHandTarget.rotation;
        }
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

    void LateUpdate()
    {
        UpdateHandIK();
    }

    void UpdateHandIK()
    {
        if (rightHandTarget == null) return;

        // Calculamos la rotación limitada para que el brazo no se rompa al mirar a 85 grados
        float clampedHandPitch = Mathf.Clamp(xRotation * handPitchFactor, -55f, 65f);
        Quaternion pivotRotation = playerBody.rotation * Quaternion.Euler(clampedHandPitch, 0f, 0f);

        // Calculamos dónde debe estar la mano manteniendo su distancia respecto a los ojos
        Vector3 targetPos = transform.position + (pivotRotation * handInitialOffset);
        Quaternion targetRot = pivotRotation * handInitialRotation;

        // Aplicamos el movimiento suavizado
        float t = 1f - Mathf.Exp(-handSmoothSpeed * Time.deltaTime);
        rightHandTarget.position = Vector3.Lerp(rightHandTarget.position, targetPos, t);
        rightHandTarget.rotation = Quaternion.Slerp(rightHandTarget.rotation, targetRot, t);
    }

    void FixedUpdate()
    {
        // Rotación horizontal del personaje
        Quaternion rotation = Quaternion.Euler(0f, mouseX, 0f);
        playerRb.MoveRotation(playerRb.rotation * rotation);

        mouseX = 0f;
    }
}
