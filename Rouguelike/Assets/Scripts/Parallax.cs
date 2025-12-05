using UnityEngine;

public class Parallax: MonoBehaviour
{
    public Transform cameraTransform;

    [Header("Parallax Eje X")]
    [Range(0f, 1f)]
    public float parallaxX = 0.5f;   // Qué tanto se mueve en X

    [Header("Parallax Eje Y")]
    [Range(0f, 1f)]
    public float parallaxY = 0.5f;   // Qué tanto se mueve en Y

    private Vector3 lastCamPos;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        lastCamPos = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 camMovement = cameraTransform.position - lastCamPos;

        // Movimiento independiente por eje
        float moveX = camMovement.x * parallaxX;
        float moveY = camMovement.y * parallaxY;

        transform.position += new Vector3(moveX, moveY, 0);

        lastCamPos = cameraTransform.position;
    }
}
