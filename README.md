# 1151VR-HW7-412262620-高梓皓

Unity 3D 小遊戲：**接錢幣**。控制 3D 角色在畫面下方左右移動，接住從天上掉下來的金幣（1000 元）、銀幣（100 元）和銅幣（10 元），60 秒內看誰存的錢最多。

- GitHub：https://github.com/Sakuya0417/1151VR-HW7-412262620--
- YouTube（操作示範影片）：https://youtu.be/qXaHDUeFX2M

## 1. 專案截圖

| 遊戲中 | 結算畫面 |
|---|---|
| ![gameplay](Screenshots/gameplay.png) | ![gameover](Screenshots/gameover.png) |

（截圖存放在專案根目錄的 `Screenshots/` 資料夾；遊戲執行中按 **F9** 即可截圖，由 `ScreenshotTool.cs` 負責。）

## 2. 操作方式

| 操作 | 說明 |
|---|---|
| 移動滑鼠 / 觸控 | 角色會跟著游標的水平位置左右移動 |
| ← → 或 A D 鍵 | 用鍵盤左右移動角色 |
| 接到 🥇 金幣 | +1000 元 |
| 接到 🥈 銀幣 | +100 元 |
| 接到 🥉 銅幣 | +10 元 |
| 時間到（60 秒） | 遊戲停止，顯示最後的金額與各種錢幣接到的數量 |
| 點擊 / 按 R | 重新開始 |

## 3. 製作流程

### 3.1 建立專案與場景
1. Unity Hub → New project → **3D（URP）** 模板，Editor 版本 6000.6.4f1，專案名稱 `1151VR-HW7-412262620`。
2. 場景 `Assets/Scenes/Main.unity`：
   - **相機**：位置 (0, 4.5, −13)，看向 (0, 4, 0)，FOV 50。採側視構圖：角色站在畫面下方，錢幣從畫面上方掉下來。
   - **Directional Light**：旋轉 (35, −25, 0)，Shadow Type 設為 Soft Shadows，錢幣與角色都會在地面與背景牆上投影。
   - **地面**：一塊寬 60 的長方體，頂面在 y = 0；**背景牆**：放在角色後方，用來承接陰影。
3. 為了能重複建立場景，寫了編輯器工具 `HW7SceneBuilder.cs`，選單 **HW7 → Build Scene** 即可一鍵建立 Tag、材質、Prefab、角色、地面、UI 與 Director。

### 3.2 建立 3D 角色
- 角色以 Unity 內建的 Primitive 組合而成：鞋子與兩條腿（Sphere / Cylinder）、身體（Capsule）加腰帶、紅圍巾與紅背包、頭（Sphere）加頭髮、眼睛、腮紅、鼻子與微笑，兩隻手臂（Cylinder）舉成 V 字並在末端加上小手（Sphere），像在準備接錢。
- 根物件 `Player` 掛：
  - **Rigidbody（Is Kinematic）**：由程式控制移動，不受物理力影響；
  - **BoxCollider（Is Trigger）**：包住整個身體與張開的雙臂，錢幣碰到身體就算接住；
  - `PlayerController.cs`。

### 3.3 角色控制器 `PlayerController.cs`
- 滑鼠 / 觸控：把螢幕座標轉成射線，與 z = 0 的平面求交點，取交點的 x 當作目標位置。
- 鍵盤：← → 或 A D 直接移動目標位置；滑鼠沒有移動時不會蓋掉鍵盤輸入。
- 目標位置以 `Mathf.Clamp(minX, maxX)` 限制在畫面範圍（−9 ~ +9）內，並用 `MoveTowards` 平滑追上。
- 移動時身體依速度微微傾斜，看起來比較生動。
- `OnTriggerEnter` 偵測到 `CoinItem`，發出靜態事件 `Caught(CoinItem)` 並 `Destroy` 該錢幣。

### 3.4 掉落物（金幣、銀幣、銅幣）
- 每種錢幣都是一個圓柱壓扁成的硬幣（Cylinder 轉 90 度，正面朝向相機），並用不同材質區分：金色、銀色、銅色（面額越大直徑越大）。
- Prefab 根物件掛：**Rigidbody**（`useGravity = false`，由腳本控制下落速度）、**SphereCollider（Is Trigger）**、`CoinItem.cs`。
- 設定 Tag：`Gold`、`Silver`、`Copper`；`CoinItem.value` 記錄面額：金幣 1000、銀幣 100、銅幣 10。
- `CoinItem.cs`：每幀往下移動 `speed × Time.deltaTime`，並繞垂直軸旋轉；`y < killY` 時自動 `Destroy`。

### 3.5 Prefab 與產生器 `CoinFactory.cs`
- 金幣、銀幣、銅幣各自存成 Prefab（`Assets/Prefabs/`）。
- 每隔 `interval` 秒生成一枚錢幣：x 座標在 −8 ~ +8 之間隨機，所以會從畫面由左到右隨機掉落；高度固定在畫面上緣之外（10.5）。
- 以 `Random.value` 決定種類：`< goldRate` 為金幣、`< goldRate + silverRate` 為銀幣，其餘為銅幣。
- 可在 Inspector 調整的參數：

| 參數 | 預設值 | 說明 |
|---|---|---|
| Interval | 0.6 秒 | 產生間隔 |
| Speed | 5 單位/秒 | 掉落速度（每枚另外隨機 ×0.9～1.2） |
| Gold Rate | 10% | 金幣出現機率 |
| Silver Rate | 30% | 銀幣出現機率；銅幣機率 = 1 − 金幣 − 銀幣 = 60% |

### 3.6 UI 與導演 `GameDirector.cs`
- Canvas（Screen Space – Overlay，Scale With Screen Size 1920×1080）包含 `Money`（左上，所持金錢）、`Time`（右上，倒數計時）、`GameOver`（置中）三個 Text。
- Director 負責：
  - 倒數 60 秒並更新 UI；
  - 訂閱 `PlayerController.Caught` 事件，把錢幣面額加到所持金錢；
  - 接到錢幣時播放「叮」聲（`SoundFx.cs` 以程式合成，面額越大音越高越亮，不需音檔）；
  - 時間到：停止 Factory、清除場上所有錢幣、顯示結算（總金額與金、銀、銅各接到幾枚），等待重新開始。

### 3.7 物件清除機制
場上的錢幣會在以下三種情況被清除（`Destroy`），避免物件一直累積：
1. **被角色接住**：`OnTriggerEnter` 發出 `Caught` 事件通知 Director 加錢，再立刻銷毀。
2. **掉出畫面**：`CoinItem` 每幀檢查高度，低於 `killY`（−1.5，已在地面下方、看不到）就自動銷毀。沒接到的錢幣會沉入地面被遮住，看起來像掉進地裡。
3. **遊戲結束**：Director 呼叫 `CoinItem.ClearAll()`，一次清除場上所有錢幣（靠 `Active` 清單記錄目前存在的物件）。

## 4. 專案結構

```
Assets/
 ├─ Editor/HW7SceneBuilder.cs   # 一鍵建立場景（選單 HW7 → Build Scene）
 ├─ Scenes/Main.unity
 ├─ Prefabs/GoldCoin.prefab, SilverCoin.prefab, CopperCoin.prefab
 ├─ Materials/
 └─ Scripts/
     ├─ PlayerController.cs
     ├─ CoinItem.cs
     ├─ CoinFactory.cs
     ├─ GameDirector.cs
     ├─ SoundFx.cs
     ├─ ScreenshotTool.cs
     └─ PointerInput.cs
```
