using UnityEngine;
using System.Collections;
public class TurretController : MonoBehaviour
{
    public Transform target;
    public float rotationSpeed = 5f;
    public bool smoothRotation = true;

    public float attackRange = 3f;   
    public float fireRate = 1f;      
    private float nextFireTime = 0f;

    public Transform muzzlePoint;     
    public LineRenderer bulletTracer; 

    void Update()
    {
        if (target == null) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        if (smoothRotation)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
        else
        {
            transform.LookAt(transform.position + direction);
        }

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= attackRange && Time.time >= nextFireTime)
        {
            ShootTarget();
            nextFireTime = Time.time + fireRate;
        }
    }

    void ShootTarget()
    {
        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            Debug.Log("Piu Piu!");
            playerHealth.TakeDamage(10);
        }

        if (bulletTracer != null && muzzlePoint != null)
        {
            StartCoroutine(RenderBulletEffect());
        }
    }

    IEnumerator RenderBulletEffect()
    {
        bulletTracer.enabled = true;
        bulletTracer.SetPosition(0, muzzlePoint.position);
        bulletTracer.SetPosition(1, target.position);     

        yield return new WaitForSeconds(0.5f);

        bulletTracer.enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}