# 1151VR-HW7-414262272-LCH

作業七：3D 接金幣遊戲 (碰撞偵測與 Prefab / Factory 產生器)

- **學生學號**：414262272
- **學生姓名**：劉承勳

---

## 一、專案截圖

<img width="1280" height="715" alt="image" src="https://github.com/user-attachments/assets/cf540c10-95b3-4ff9-9187-3f6c5df28573" />

<img width="1279" height="800" alt="image" src="https://github.com/user-attachments/assets/ca60d066-a161-4114-b3d8-be6239a6f1f8" />



---

## 二、GitHub 連結

- **GitHub Repository**: https://github.com/Johnson-bro-coder/1151VR-HW7-414262272-LCH

---

## 三、YouTube 演示影片

- **YouTube 演示影片**:https://youtu.be/vCzQ1_ty2FU

---

## 四、說明製作流程和相關操作

### 1. Unity 3D 專案建置與材質資源
- **Unity 版本**：Unity 6 (`6000.3.25f1`) Built-in 3D。
- **核心材質資源 (`Assets/Materials/`)**：
  1. `GoldCoinMat.mat`：高金屬光澤金色材質（金幣 `$1,000`）。
  2. `SilverCoinMat.mat`：高金屬光澤銀色材質（銀幣 `$100`）。
  3. `BronzeCoinMat.mat`：古銅色金屬材質（銅幣 `$10`）。
  4. `PlayerBodyMat.mat` / `PlayerHeadMat.mat` / `PlayerEyeMat.mat` / `PlayerBasketMat.mat`：3D 角色身體、頭部、雙眼與頭頂接幣托盤材質。
  5. `GroundMat.mat`：深藍灰地板材質，提高與金銀銅幣的視覺對比度。

---

### 2. 遊戲場景建構 (`GameScene.unity` & `HW7SceneBuilder.cs`)
- **地板 (`Ground`)**：
  - 3D `Plane` 置於 `(0, 0, 0)`、`Scale = (3, 1, 2)`。
- **相機與燈光 (`Main Camera` & `Directional Light`)**：
  - **Main Camera**：`Position (0, 4.5, -13)`、`Rotation (8, 0, 0)`、`FOV 55`，正對 3D 角色與上方掉落路徑。
  - **Directional Light**：`Rotation (50, -30, 0)`、`Intensity = 1.2`，開啟 `Soft Shadows` 強化立體光影。
- **3D 角色 (`Player`)**：
  - 置於 `(0, 1.0, 0)`，由 `Body (Capsule)`、`Head (Sphere)`、`LeftEye / RightEye (Sphere)` 與頭頂接幣托盤 `CatchBasket (Cylinder)` 組合而成，掛載 `PlayerController`。

---

### 3. 3D 角色控制器 (`PlayerController.cs`)
- **左右移動與邊界限制**：
  - 於 `Update()` 透過 `Input.GetAxisRaw("Horizontal")` 支援鍵盤 `A` / `D` 與左右方向鍵平滑移動，並以 `Mathf.Clamp(pos.x + deltaX, minX, maxX)` 限制角色在 `[-7.5, 7.5]` 範圍內移動，避免跑出畫面。
  - 同時保留 `LButtonDown()` 與 `RButtonDown()` 公開方法，方便後續直接綁定 UI 左右按鈕。
  - 當 `GameDirector.IsGameOver` 為 `true` 時立即鎖定移動操作。
- **接住硬幣事件觸發**：
  - 提供 `event Action<int> OnCoinCaught` 與 `CatchCoin(int value)` 方法，接到掉落物時觸發事件並通知 `GameDirector.AddMoney(value)` 更新金額。

---

### 4. 掉落物 Prefab 與產生器 (`CoinController.cs` & `CoinFactory.cs`)
- **掉落物 Prefab (`Assets/Prefabs/`)**：
  - 三種 3D 硬幣皆以直立壓扁的 `Cylinder` 製作並移除物理 `Collider`（採距離碰撞偵測），掛載 `CoinController`：

| Prefab | 金額 (`value`) | 尺寸 (`diameter`) | 預設生成權重 (`Rate`) |
| :--- | :---: | :---: | :---: |
| `GoldCoin.prefab` | `$1,000` | `1.15` | `10` |
| `SilverCoin.prefab` | `$100` | `0.98` | `30` |
| `BronzeCoin.prefab` | `$10` | `0.82` | `60` |

- **物品掉落與碰撞偵測腳本 (`CoinController.cs`)**：
  - **無 Physics 等速掉落**：於 `Update()` 使用 `transform.Translate(0f, -fallSpeed * Time.deltaTime, 0f, Space.World)` 向下移動，並以 `transform.Rotate` 讓 3D 硬幣自轉。
  - **掉出畫面自動銷毀**：當 `transform.position.y < destroyY`（預設 `-2.0f`）時呼叫 `Destroy(gameObject)` 釋放資源。
  - **距離碰撞判定**：計算硬幣與角色中心距離 `(p1 - p2).magnitude`，當小於 `coinRadius + player.catchRadius` 時呼叫 `player.CatchCoin(value)` 並刪除該硬幣：
    ```csharp
    float distance = (transform.position - player.transform.position).magnitude;
    if (distance < coinRadius + player.catchRadius)
    {
        player.CatchCoin(value);
        Destroy(gameObject);
    }
    ```
- **物件產生器 (`CoinFactory.cs`)**：
  - 透過 Outlet 連接法綁定 `goldCoinPrefab`、`silverCoinPrefab`、`bronzeCoinPrefab`。
  - 支援在 Inspector 即時調整三大參數：
    - **Interval (`spawnInterval`)**：產生間隔（預設 `0.8s`）。
    - **Speed (`fallSpeed`)**：套用至新生成硬幣的下落速度（預設 `5.0`）。
    - **Rate (`goldRate` / `silverRate` / `bronzeRate`)**：三種幣別的隨機權重（正規化計算，預設 `10 / 30 / 60`）。
  - 每次生成於 `X ∈ [-7.0, 7.0]`、`Y = 9.5` 隨機位置實例化掉落物；遊戲結束時自動停止生成。

---

### 5. UI 介面與導演腳本 (`GameDirector.cs`)
- **UI 元素 (`Canvas`，Scale With Screen Size `1920 × 1080`)**：
  - 左上角 `MoneyText`：即時顯示所持金錢數（`Money: $0`）。
  - 右上角 `TimerText`：顯示倒數時間（預設 `Time: 60.0s`）。
  - 畫面中央 `GameOverPanel`（預設隱藏）：時間結束後顯示 `TIME UP!`、最終金額 `FinalMoneyText` 與 `RestartButton`。
- **導演腳本 (`GameDirector.cs`)**：
  - 負責每秒倒數更新 `TimerText`，並在收到 `PlayerController` 通知時透過 `AddMoney(int amount)` 累計並更新 `MoneyText`。
  - 當倒數時間歸零時觸發 `EndGame()`：將 `IsGameOver` 設為 `true`、設定 `Time.timeScale = 0f` 停止遊戲並顯示結算畫面；點擊 `Restart` 按鈕會呼叫 `RestartGame()` 恢復時間並重新載入場景。

---

### 6. 開啟與操作方式
1. 使用 **Unity Hub** 開啟本專案（Unity `6000.3.25f1`）。
2. 如需重新建置場景與 Prefab，點選上方選單 **`HW7 → Rebuild Game Scene`**。
3. 開啟 `Assets/Scenes/GameScene.unity` 並按下 **Play**：
   - **`A` / `D` 或 `←` / `→` 方向鍵**：控制 3D 角色左右移動接取金幣、銀幣與銅幣。
   - **時間結束**：顯示最終金額，點擊 **`Restart`** 按鈕即可重新開始遊戲。
