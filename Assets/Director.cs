using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Director : MonoBehaviour
{
    public static Director Instance;
    public float gameTime = 60f;               // 遊戲時間（秒）
    [HideInInspector] public bool running = true;
    int money = 0;
    float timeLeft;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        timeLeft = gameTime;
    }

    void Start()
    {
        // 地面自動上綠色
        GameObject g = GameObject.Find("Ground");
        if (g != null) g.GetComponent<Renderer>().material.color = new Color(0.3f, 0.7f, 0.3f);
    }

    void Update()
    {
        if (!running)
        {
            if (PressedThisFrame())
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            running = false;
            Time.timeScale = 0f;               // 時間到，停止遊戲
        }
    }

    public void AddMoney(int amount)           // 接收角色的通知
    {
        if (!running) return;
        money += amount;
    }

    bool PressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    void OnGUI()                               // 更新 UI
    {
        Rect safe = Screen.safeArea;
        float margin = Screen.height * 0.05f;
        float left = safe.x + margin;
        float top = (Screen.height - safe.yMax) + margin;
        float width = safe.width - margin * 2f;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Mathf.RoundToInt(Screen.height / 20f);
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(left, top, width, Screen.height / 8f),
                  "Money: " + money + "    Time: " + Mathf.CeilToInt(timeLeft), style);
        if (!running)
            GUI.Label(new Rect(left, Screen.height / 2f, width, Screen.height / 8f),
                      "Time Up!  Money: " + money + "  (Tap to restart)", style);
    }
}