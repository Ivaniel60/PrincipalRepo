using UnityEngine;

public class Dagger : MonoBehaviour
{
    public Transform sword;
    public Transform pointer;
    public Transform player;

    public float followSpeed = 12f;
    public float attackDuration = 0.15f;
    public float radius = 1.5f;
    public float spriteRotationOffset = -45f;

    private bool isAttacking = false;
    private bool nextComboQueued = false;

    private Vector3 attackStart;
    private Vector3 attackEnd;
    private Vector3 currentOffset;

    private Animator anim;

    public float comboResetTime = 0.8f;
    private float lastAttackTime = 0f;
    private int comboStep = 0;

    void Start()
    {
        anim = GetComponent<Animator>();
        currentOffset = (sword.position - player.position).normalized * radius;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryCombo();
        }

        if (!isAttacking)
        {
            FollowPlayer();
            ApplyIdleFloat();
        }

        // Reset combo por tiempo
        if (comboStep != 0 && Time.time - lastAttackTime > comboResetTime)
        {
            comboStep = 0;
            nextComboQueued = false;
        }
    }

    void ApplyIdleFloat()
    {
        float floatSpeed = 2f;
        float floatAmount = 0.002f;

        float floatOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;
        currentOffset += new Vector3(0, floatOffset, 0);
    }


    // =====================================
    //            COMBO INPUT
    // =====================================

    void TryCombo()
    {
        lastAttackTime = Time.time;

        // Si NO estamos atacando → iniciar ataque inmediato
        if (!isAttacking)
        {
            comboStep++;
            if (comboStep > 4) comboStep = 1;

            StartAttack();
        }
        else
        {
            // Si estamos atacando → cola el siguiente combo
            nextComboQueued = true;
        }
    }

    // =====================================
    //             ATAQUE
    // =====================================

    void StartAttack()
    {
        isAttacking = true;
        nextComboQueued = false;

        attackStart = sword.position;
        attackEnd = pointer.position;

        // Animación exacta del combo
        if (comboStep == 1) anim.Play("Slash1", 0, 0);
        else if (comboStep == 2) anim.Play("Slash2", 0, 0);
        else if (comboStep == 3) anim.Play("Slash3", 0, 0);
        else if (comboStep == 4) anim.Play("Slash4", 0, 0);

        // Movimiento del arma
        StopAllCoroutines();
        StartCoroutine(AttackMovement());
    }

    System.Collections.IEnumerator AttackMovement()
    {
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / attackDuration;
            sword.position = Vector3.Lerp(attackStart, attackEnd, t);

            RotateTowardMouse();
            yield return null;
        }

        // Actualiza offset cuando termina el movimiento
        Vector3 dir = (sword.position - player.position).normalized;
        currentOffset = dir * radius;
    }

    // =====================================
    //      EVENTO DE ANIMACIÓN AQUÍ
    // =====================================
    // Este método lo llama Unity cuando la animación termina.
    // (Lo pones desde Animation Event)
    public void OnAttackAnimationEnd()
    {
        isAttacking = false;

        // Si el jugador clickeó mientras atacaba → avanzar al siguiente combo
        if (nextComboQueued)
        {
            nextComboQueued = false;

            comboStep++;
            if (comboStep > 4) comboStep = 1;

            StartAttack();
        }
    }

    // =====================================
    // SEGUIR AL JUGADOR
    // =====================================

    void FollowPlayer()
    {
        Vector3 targetPos = player.position + currentOffset;
        sword.position = Vector3.MoveTowards(sword.position, targetPos, followSpeed * Time.deltaTime);

    }

    void RotateTowardMouse()
    {
        Vector3 cursor = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        cursor.z = 0;

        Vector3 dir = cursor - sword.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        sword.rotation = Quaternion.Euler(0, 0, angle - spriteRotationOffset);
    }
}
