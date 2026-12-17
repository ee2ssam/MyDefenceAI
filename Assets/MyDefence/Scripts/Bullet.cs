using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 70f;
    [SerializeField, Min(0)] private int damage = 100;
    [SerializeField] private GameObject impactEffectPrefab;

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
            Debug.Log("Hit Target!!!");
            SpawnImpactEffect(target.position);
            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            travelDistance);

        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void SpawnImpactEffect(Vector3 position)
    {
        if (impactEffectPrefab == null)
        {
            Debug.LogError("Bullet impact effect prefab is not assigned.", this);
            return;
        }

        GameObject impactEffect = Instantiate(impactEffectPrefab, position, Quaternion.identity);
        Destroy(impactEffect, 2f);
    }
}
