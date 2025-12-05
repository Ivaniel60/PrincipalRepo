using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;

    [Header("Roll")]
    public float rollForce = 10f;
    public float rollDuration = 0.25f;
    public float rollCooldown = 0.7f;  // ← Tiempo antes de volver a rodar

    private Rigidbody2D rb;
    private Animator anim;

    public Transform player;
    public Transform shadow;
    
    private Vector2 input;

    private bool isRolling = false;
    private bool canRoll = true;      // ← Controla el cooldown

    private float lastX = 0f;
    private float lastY = -1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {


        if (!isRolling)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");
            input.Normalize();
        }

        bool isMoving = input.sqrMagnitude > 0.01f;

        if (!isRolling && isMoving)
        {
            lastX = input.x;
            lastY = input.y;
        }

        if (!isRolling)
        {
            if (isMoving)
            {
                anim.SetFloat("Horizontal", input.x);
                anim.SetFloat("Vertical", input.y);
            }
            else
            {
                anim.SetFloat("Horizontal", lastX);
                anim.SetFloat("Vertical", lastY);
            }

            anim.SetBool("IsMoving", isMoving);
        }

        // ACTIVAR ROLL (si no está rodando + cooldown)
        if (canRoll && !isRolling && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(DoRoll());
        }

        // Controla la Sombra del Jugador
        if (player.GetComponent<PlayerController>().isRolling)
        {
            shadow.localScale = Vector2.Lerp(shadow.localScale,
                    new Vector2(0.13f, 0.08f), 10 * Time.deltaTime);
        }
        else
        {
            shadow.localScale = Vector2.Lerp(shadow.localScale,
                    new Vector2(0.16f, 0.1f), 10 * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (!isRolling)
        {
            rb.velocity = input * speed;
        }
    }

    IEnumerator DoRoll()
    {
        isRolling = true;
        canRoll = false;   // ← empieza cooldown

        anim.SetFloat("RollX", lastX);
        anim.SetFloat("RollY", lastY);
        anim.SetBool("IsRolling", true);

        rb.velocity = new Vector2(lastX, lastY) * rollForce;

        yield return new WaitForSeconds(rollDuration);

        anim.SetBool("IsRolling", false);
        isRolling = false;

        // Esperar cooldown
        yield return new WaitForSeconds(rollCooldown);

        canRoll = true;    // ← ahora sí puede rodar otra vez
    }

}
