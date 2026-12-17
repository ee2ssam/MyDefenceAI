using UnityEngine;

public class RocketTower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackRange = 12f;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField, Min(0f)] private float rotationSpeed = 360f;
    [SerializeField, Min(0.01f)] private float fireInterval = 4f;

    private Transform currentTarget;
    private float fireTimer;

    private void Update()
    {
        FindClosestEnemy();
        RotateTurretHead();

        if (currentTarget == null)
        {
            fireTimer = 0f;
            return;
        }

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            Fire();
            fireTimer = 0f;
        }
    }

    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float rangeSquared = Mathf.Max(0f, attackRange) * Mathf.Max(0f, attackRange);
        float closestDistanceSquared = float.PositiveInfinity;
        currentTarget = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceSquared = (enemy.transform.position - transform.position).sqrMagnitude;
            if (distanceSquared <= rangeSquared && distanceSquared < closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                currentTarget = enemy.transform;
            }
        }
    }

    private void RotateTurretHead()
    {
        if (turretHead == null || currentTarget == null)
        {
            return;
        }

        Vector3 direction = currentTarget.position - turretHead.position;
        direction.y = 0f;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        turretHead.rotation = Quaternion.RotateTowards(
            turretHead.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private void Fire()
    {
        if (firePoint == null || rocketPrefab == null)
        {
            Debug.LogError("RocketTower requires a Fire Point and Rocket prefab.", this);
            enabled = false;
            return;
        }

        GameObject rocketObject = Instantiate(rocketPrefab, firePoint.position, firePoint.rotation);
        Rocket rocket = rocketObject.GetComponent<Rocket>();
        if (rocket == null)
        {
            Debug.LogError("The Rocket prefab must have a Rocket component.", rocketObject);
            Destroy(rocketObject);
            return;
        }

        rocket.SetTarget(currentTarget);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, attackRange));
    }
}
