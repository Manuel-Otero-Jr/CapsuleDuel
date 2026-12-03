
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AttackProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;

    private Rigidbody rb;

    private Fighter target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Fighter attacker, Fighter defender)
    {
        target = defender;

        Vector3 direction =
            (defender.transform.position
            - transform.position).normalized;

        Collider projectileCollider =
            GetComponent<Collider>();

        Collider[] attackerColliders =
            attacker.GetComponentsInChildren<Collider>();

        foreach (Collider attackerCollider
                 in attackerColliders)
        {
            Physics.IgnoreCollision(
                projectileCollider,
                attackerCollider);
        }

        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Fighter hitFighter =
            collision.gameObject
                .GetComponentInParent<Fighter>();

        if (hitFighter == target)
        {
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}