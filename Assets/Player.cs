using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Player : MonoBehaviour
{
    public float moveSpeed = 15f;   // 移動速度
    public float xLimit = 7f;       // 左右範圍
    float targetX;

    void Start()
    {
        targetX = transform.position.x;

        // 身體藍色、頭膚色（自動上色）
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.material.color = (r.gameObject == gameObject)
                ? new Color(0.2f, 0.5f, 1f)
                : new Color(1f, 0.85f, 0.7f);
    }

    void Update()
    {
        if (Director.Instance != null && !Director.Instance.running) return;

        Vector2 p;
        if (GetPointer(out p))
        {
            // 從滑鼠/手指位置射一條線到 z=0 的平面，取得左右位置
            Ray ray = Camera.main.ScreenPointToRay(p);
            Plane plane = new Plane(Vector3.forward, Vector3.zero);
            float d;
            if (plane.Raycast(ray, out d))
                targetX = Mathf.Clamp(ray.GetPoint(d).x, -xLimit, xLimit);
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, moveSpeed * Time.deltaTime);
        transform.position = pos;
    }

    // 接住金幣的觸發事件
    void OnTriggerEnter(Collider other)
    {
        Item item = other.GetComponent<Item>();
        if (item != null)
        {
            Director.Instance.AddMoney(item.value);   // 通知導演更新金額
            item.Caught();
        }
    }

    bool GetPointer(out Vector2 pos)
    {
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            pos = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }
        if (!Application.isMobilePlatform && Mouse.current != null)
        {
            pos = Mouse.current.position.ReadValue();
            return true;
        }
        pos = Vector2.zero;
        return false;
#else
        pos = Input.mousePosition;
        return Input.GetMouseButton(0) || !Application.isMobilePlatform;
#endif
    }
}