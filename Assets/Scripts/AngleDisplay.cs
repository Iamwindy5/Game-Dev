using UnityEngine;
using TMPro; 

public class AngleDisplay : MonoBehaviour
{
    public Transform target;
    public TextMeshPro angleText;

    void Update()
    {
        if (target == null || angleText == null) return;
        Vector3 targetDir = target.position - transform.position;
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);
        angleText.text = $"Angle: {angle:F0}°";
    }
}