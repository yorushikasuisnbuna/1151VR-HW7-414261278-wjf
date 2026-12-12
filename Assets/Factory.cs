using UnityEngine;

public class Factory : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;
    public float interval = 0.7f;                    // 產生間隔（秒）
    public float speed = 5f;                         // 掉落速度
    [Range(0f, 1f)] public float goldRate = 0.1f;    // 金幣機率
    [Range(0f, 1f)] public float silverRate = 0.3f;  // 銀幣機率，其餘為銅幣
    public float xRange = 7f;                        // 左右隨機範圍
    public float spawnHeight = 9f;
    float timer = 0f;

    void Update()
    {
        if (Director.Instance != null && !Director.Instance.running) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        float x = Random.Range(-xRange, xRange);   // 由左至右隨機位置
        float r = Random.value;

        GameObject prefab;
        if (r < goldRate) prefab = goldPrefab;
        else if (r < goldRate + silverRate) prefab = silverPrefab;
        else prefab = copperPrefab;

        GameObject go = Instantiate(prefab, new Vector3(x, spawnHeight, 0f), prefab.transform.rotation);
        go.GetComponent<Item>().speed = speed;
    }
}