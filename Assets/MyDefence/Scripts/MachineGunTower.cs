using UnityEngine;

public class MachineGunTower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackRange = 7f;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField, Min(0f)] private float rotationSpeed = 360f;
    [SerializeField, Min(0.01f)] private float fireInterval = 1f;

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

    private void Fire()
    {
        if (firePoint == null || bulletPrefab == null)
        {
            Debug.LogError("MachineGunTower requires a Fire Point and Bullet prefab.", this);
            enabled = false;
            return;
        }

        GameObject bulletObject = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet == null)
        {
            Debug.LogError("The Bullet prefab must have a Bullet component.", bulletObject);
            Destroy(bulletObject);
            return;
        }

        bullet.SetTarget(currentTarget);
    }

    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float range = Mathf.Max(0f, attackRange);
        float rangeSquared = range * range;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, attackRange));
    }
}
