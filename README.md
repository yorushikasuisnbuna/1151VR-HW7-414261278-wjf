
1151VR 作業七 專案製作說明


腳本架構與分工
Director.cs：遊戲總控（Singleton）。負責啟動時替地面上色、控制 30 秒倒數計時、接收 Player 傳來的得分並更新左上角 Money / Time UI；時間歸零時將 Time.timeScale 設為 0f 暫停遊戲，並在點擊畫面後重新載入場景。
Player.cs：玩家控制。啟動時自動將身體設為藍色、頭部設為膚色；每幀透過射線將滑鼠或觸控位置投影至 z = 0 平面並限制移動範圍；透過 OnTriggerEnter 偵測接住金幣後通知 Director.Instance.AddMoney() 並呼叫 item.Caught()。
Item.cs：掉落物控制（需搭配 Rigidbody）。依 value 數值自動上色（金 1000、銀 100、銅 10），關閉重力並以固定速度向下移動，掉出畫面（y < -8f）或被接住時自動銷毀。
Factory.cs：金幣產生器。每隔 interval 秒在 [-xRange, xRange] 的隨機 X 座標與 spawnHeight 高度生成金幣，依 goldRate（0.1）與 silverRate（0.3）決定幣別，並將掉落速度寫入生成的 Item 物件。

製作流程
步驟 1：建立專案
開啟 Unity Hub → 新增專案 → 選擇 Universal 3D 範本。

步驟 2：建立四支腳本
在 Project 視窗的 Assets 根目錄按右鍵 → Create → MonoBehaviour Script，依序建立並命名為 Director、Player、Item、Factory（檔名須與類別名稱完全一致）。
對腳本按右鍵 → Show in Explorer，使用記事本貼上程式碼並存檔
切回 Unity 等待右下角編譯完成，確認 Console 紅色錯誤數為 0。

步驟 3：佈置場景與角色
地面（Ground）：GameObject → 3D Object → Cube，命名為 Ground（名稱須完全一致以利自動上色），Position (0, -5, 0)、Scale (40, 10, 4)；於 Inspector 點選 Box Collider 右上角 ⋮ → Remove Component 移除碰撞體。
角色身體（Player）：GameObject → 3D Object → Capsule，命名為 Player，Position (0, 1.5, 0)、Scale (1.5, 1.5, 1.5)；勾選 Capsule Collider 的 Is Trigger，並掛上 Player.cs。
角色頭部（Head）：在 Player 上按右鍵 → 3D Object → Sphere，命名為 Head（縮排成為 Player 的子物件），Position (0, 1.3, 0)、Scale (0.9, 0.9, 0.9)；移除 Sphere Collider。
相機（Main Camera）：Position 設為 (0, 3, -14)、Rotation 設為 (0, 0, 0)。

步驟 4：製作三種金幣 Prefab
GameObject → 3D Object → Cylinder，命名為 Gold，Position (0, 0, 0)、Rotation (90, 0, 0)、Scale (1, 0.08, 1)。
點選 Add Component → Rigidbody，掛上 Item.cs 並將 Value 設為 1000。
選取 Gold 按 Ctrl+D 複製兩份，分別改名為 Silver（Value 設 100）與 Copper（Value 設 10）。
在 Project 視窗右鍵 → Create → Folder 建立 Prefabs 資料夾，將 Hierarchy 中的 Gold、Silver、Copper 拖入製成 Prefab，完成後刪除場景中的這三個物件。

步驟 5：設定導演與產生器
Director：GameObject → Create Empty 命名為 Director，掛上 Director.cs，Game Time 維持 30。
Factory：GameObject → Create Empty 命名為 Factory，掛上 Factory.cs，將 Prefabs 資料夾的三個金幣拖入對應欄位，並設定參數：Interval = 0.7、Speed = 5、Gold Rate = 0.1、Silver Rate = 0.3、Spawn Height = 9。
按 Ctrl+S 儲存場景。

步驟 6：測試
按下 Play 進行測試，滑鼠左右移動：角色跟著動，金銀銅幣從上方隨機位置掉落，接到後左上 Money 增加 1000、100 或 10，Time 從 30 倒數，歸零後停止並顯示 Time Up，點一下重新開始。Scene 視窗裡東西是白色，Play 才有顏色。 

<img width="956" height="452" alt="螢幕擷取畫面 2026-12-12 204728" src="https://github.com/user-attachments/assets/610daa48-790e-4cb4-9484-0a621ac394fe" />

Youtube連結: https://youtu.be/g1SzARVBMyE
Github連結: https://github.com/yorushikasuisnbuna/1151VR-HW7-414261278-wjf
