using UnityEngine;

public class LifecycleLogger : MonoBehaviour
{
    void Awake() => Debug.Log($"[{gameObject.name}] 1. Awake: Khởi tạo");
    void OnEnable() => Debug.Log($"[{gameObject.name}] 2. OnEnable: Kích hoạt");
    void Start() => Debug.Log($"[{gameObject.name}] 3. Start: Bắt đầu");

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("--- Bấm I: Đang tạo Object mới ---");
            Instantiate(gameObject, transform.position + Vector3.up * 2, Quaternion.identity);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            Debug.Log("--- Bấm X: Đang hủy Object ---");
            Destroy(gameObject);
        }
    }

    void OnDisable() => Debug.Log($"[{gameObject.name}] 4. OnDisable: Vô hiệu hóa");
    void OnDestroy() => Debug.Log($"[{gameObject.name}] 5. OnDestroy: Bị hủy hoàn toàn");
}