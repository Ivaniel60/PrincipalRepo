using UnityEngine;

public class FollowCursor : MonoBehaviour
{
    public Transform player;          // referencia al jugador
    public float radius = 1.2f;       // distancia alrededor del jugador
    public float spriteRotationOffset = 45f;

    void Update()
    {
        // 1. Obtener posición del mouse en el mundo
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // 2. Calcular la dirección del jugador hacia el mouse
        Vector2 direction = (mousePos - player.position);
        direction.Normalize();

        // 3. Posición de la espada = jugador + dirección * radio
        transform.position = player.position + (Vector3)direction * radius;

        // 4. Rotar la espada para que apunte hacia el mouse
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - spriteRotationOffset);
    }
}
