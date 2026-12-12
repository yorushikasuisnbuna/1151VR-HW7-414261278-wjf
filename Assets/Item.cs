using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Item : MonoBehaviour
{
    public int value = 10;      // 金額：銅 10、銀 100、金 1000
    public float speed = 5f;    // 掉落速度（由 Factory 設定）

    void Start()
    {
        // 依金額自動上色：金、銀、銅
        Renderer r = GetComponent<Renderer>();
        if (value >= 1000) r.material.color = new Color(1f, 0.84f, 0f);
        else if (value >= 100) r.material.color = new Color(0.75f, 0.75f, 0.75f);
        else r.material.color = new Color(0.72f, 0.45f, 0.2f);

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = Vector3.down * speed;   // 從上往下掉
    }

    void Update()
    {
        if (transform.position.y < -8f) Destroy(gameObject);   // 掉出畫面自動刪除
    }

    // 被角色接住時由 Player 呼叫
    public void Caught()
    {
        Destroy(gameObject);
    }
}