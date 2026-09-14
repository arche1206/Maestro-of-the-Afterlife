using UnityEngine;
using System.Collections;

public class DrumAttack : MonoBehaviour
{
    public GameObject attackEffect;
    public MonoBehaviour movementScript;

    public float attackCooldown = 3f;
    public float firstAttackDelay = 0.5f;
    public float secondAttackDelay = 0.2f;

    public float firstAttackScale = 1f;
    public float secondAttackScale = 2f;

    public float effectDuration = 0.15f;

    private bool attacking;

    void Start()
    {
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);

            if (!attacking)
            {
                StartCoroutine(Attack());
            }
        }
    }

    IEnumerator Attack()
    {
        attacking = true;

        if (movementScript != null)
        {
            movementScript.enabled = false;
        }

        yield return new WaitForSeconds(firstAttackDelay);

        SpawnAttack(firstAttackScale);

        yield return new WaitForSeconds(secondAttackDelay);

        SpawnAttack(secondAttackScale);

        if (movementScript != null)
        {
            movementScript.enabled = true;
        }

        attacking = false;
    }

    void SpawnAttack(float scale)
    {
        if (attackEffect == null)
        {
            return;
        }

        GameObject effect = Instantiate(
            attackEffect,
            transform.position,
            Quaternion.identity
        );

        effect.transform.localScale *= scale;

        Destroy(effect, effectDuration);
    }
}