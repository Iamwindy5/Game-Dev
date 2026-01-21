using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public bool useNormalize = true; 

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(h, 0, v);

        if (useNormalize && direction.magnitude > 1)
        {
            direction.Normalize();
        }

        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnDrawGizmos()
    { 
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * 2);

        if (Application.isPlaying)
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 inputDir = new Vector3(h, 0, v);

            if (inputDir.magnitude > 0.1f)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawRay(transform.position, inputDir * 2);
            }
        }
    }
}