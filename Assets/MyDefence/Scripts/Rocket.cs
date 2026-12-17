using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 50f;
    [SerializeField, Min(0f)] private float damageRadius = 3.5f;
    [SerializeField, Min(0)] private int damage = 100;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = target.position - transform.position;
        float remainingDistance = direction.magnitude;
        float travelDistance = Mathf.Max(0f, moveSpeed) * Time.deltaTime;

        if (remainingDistance <= travelDistance)
        {
            transform.position = target.position;
            Explode();
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, travelDistance);
        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Explode()
    {
        Debug.Log("Hit Target!!!", this);
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float radius = Mathf.Max(0f, damageRadius);
        float radiusSquared = radius * radius;

        foreach (GameObject enemyObject in enemies)
        {
            if ((enemyObject.transform.position - transform.position).sqrMagnitude <= radiusSquared)
            {
                Enemy enemy = enemyObject.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, damageRadius));
    }
}
