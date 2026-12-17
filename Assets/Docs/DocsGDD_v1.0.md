# 《時序衝刺：超頻跑酷》（Dino Adventure / 暫名）遊戲設計文件 (Game Design Document v1.0)

* **文件版本**：`v1.0`（正式整合版，以 `Docs/GDD_draft.md` v1.1 與 `Docs/GDD_review.md` 審查意見為基礎整合）
* **來源依據**：`Docs/GDD_draft.md`、`Docs/GDD_review.md` 及本對話已確認之修正規範
* **開發引擎與語言**：Unity 6 / C#
* **遊戲類型**：2D Endless Runner（2D 無盡跑酷）
* **目標平台**：Windows / WebGL
* **團隊規模與開發週期**：1 人 / 4 週
* **文件狀態**：正式版 v1.0（未確定事項標示 `TBD`，尚未執行之測試案例標示 `Not Run`）

---

## 1 文件資訊與版本

### 1.1 文件資訊總表

| 欄位 | 內容 |
| :--- | :--- |
| **專案名稱** | 《時序衝刺：超頻跑酷》（Dino Adventure / 暫名） |
| **文件編號與版本** | `GDD-DINO-V1.0`（`v1.0`） |
| **整合基礎** | `Docs/GDD_draft.md`（草稿 v1.1）+ `Docs/GDD_review.md`（獨立審查報告） |
| **引擎與語言** | Unity 6 / C#（僅使用 Unity 6 2D 核心內建模組、Input System、TextMeshPro、UGUI 與 Test Framework） |
| **目標平台** | Windows Standalone / WebGL |
| **開發人力與時程** | 1 人 / 4 週（MVP 優先） |
| **狀態標記規範** | 未確定或尚待實機驗證之設計／參數標示 **`TBD`**；尚未實際執行之測試案例標示 **`Not Run`** |

### 1.2 版本演進說明

| 版本 | 日期 | 說明 | 對應檔案 |
| :--- | :--- | :--- | :--- |
| 草稿 v1.0 | 2026-12-17 前 | 初始 1～10 章設計草稿 | `Docs/GDD_draft.md`（保留不覆蓋） |
| 審查報告 | 2026-12-17 | 針對 v1.0 進行獨立審查，提出 `C-01`～`C-03`、`M-01`～`M-07`、`m-01`～`m-04` 修正建議 | `Docs/GDD_review.md`（保留不覆蓋） |
| 草稿 v1.1 | 2026-12-17 | 整合審查修正之草稿基準（物理跳躍 `gravityScale = 4.5`、視野有效距離 `13.89 units`、階段解鎖與公式同步） | `Docs/GDD_draft.md` |
| **正式版 v1.0** | **2026-12-17** | 依第 1～22 章完整架構重新編排與交叉核對，拆出五份交接子文件（`GameRules.md`、`FeatureSpec.md`、`TechnicalDesign.md`、`TestPlan.md`、`CHANGELOG.md`） | `Docs/GDD_v1.0.md` |

---

## 2 遊戲概念

### 2.1 核心概念與架構

| 設計維度 | 規劃內容 |
| :--- | :--- |
| **核心概念 (Core Concept)** | \*\*《時序衝刺：超頻跑酷》\*\*結合「經典雙鍵跑酷」與「風險回報能量過載」的 2D 無盡跑酷遊戲。玩家在不斷加速的關卡中閃避障礙，透過「擦身閃避（Near-Miss）」累積能量，集滿後手動觸發短暫無敵衝刺與 2 倍分數倍率，考驗反應極限與貪分決策。 |
| **三項核心特色 (3 Key Features)** | 1\. **雙鍵直覺操作（跳躍 + 滑行／下墜）**：支援鍵盤與滑鼠操作（2 組預設鍵位切換），零學習門檻，契合 WebGL 網頁即時遊玩。<br>2. **擦身過載系統（Near-Miss Overdrive）**：貼近障礙物邊緣閃避成功可增加超頻能量；集滿後手動開啟「超頻模式」，短暫無視障礙並獲得 2 倍分數。<br>3. **動態速度與節奏階段制（Dynamic Pace Tiers）**：基礎移動速度隨時間線性成長至上限，障礙物類型依時間階段解鎖，並穿插「安全緩衝帶」調節節奏張力。 |
| **設計目標 (Design Goals)** | 1\. **10 秒內上手**：畫面內以極簡圖示與 1 行擦身／超頻引導提示操作，無長篇教學。<br>2. **零延遲回饋**：透過物理跳躍／滑行手感、粒子特效與音效提供明確回饋。<br>3. **雙平台順暢運行**：目標 60 FPS 穩定運行，WebGL 打包容量控制在輕量級（$\le 30\ \text{MB}$ `[TBD]`）。 |
| **與同類遊戲差異 (Differentiation)** | 傳統 2D Endless Runner 多為被動閃避撐時間；本設計加入\*\*「擦身充能」與「主動釋放超頻」\*\*，讓玩家在穩健保命與貼臉衝 2X 高分之間做主動決策。 |

### 2.2 MVP 範疇與明確不做功能 (Scope)

| 類別 | 包含項目 | 設計考量 |
| :--- | :--- | :--- |
| **MVP 必做功能** | • 單一主角（跑步、跳躍、滑行、死亡 4 組基本動畫狀態）<br>• 2 組預設操作按鍵配置切換（純本地 `PlayerPrefs` 儲存）<br>• 3 種基礎障礙物（地面矮障 `Obs_Low`、高空懸掛障 `Obs_High`、連續組合障 `Obs_Combo_A`）<br>• 無限地形與多層視差背景捲動（`ParallaxBackground`）<br>• 擦身感應判定與手動超頻無敵／2X 計分狀態<br>• 分數計算、本地 Top 3 街機式高分榜（含預設基準紀錄，純本地 `PlayerPrefs`）<br>• 基礎音效（跳躍、滑行、擦身、超頻啟動、超頻擊碎、死亡撞擊）與 BGM（暫停降音 `0.25` 倍）<br>• 五大 UI 面板（`Panel_MainMenu`、`Panel_Ready`、`Panel_HUD`、`Panel_Paused`、`Panel_GameOver`） | 構成完整 Core Loop 的最小集合，適合 1 人 4 週內完成並可立即驗證。 |
| **明確不做的功能 (Out of Scope)** | • **線上排行榜 / 帳號系統 / 後端伺服器**<br>• **多角色數值差異與商店／抽卡系統**<br>• **複雜劇情過場、對話框、多關卡主題切換與 Boss 戰**<br>• **行動裝置虛擬搖桿 UI** | 避免聯網維護與內容膨脹導致 4 週時程失控。 |

---

## 3 目標玩家

| 玩家類型 | 特徵與遊玩情境 | 核心訴求 |
| :--- | :--- | :--- |
| **1. 碎片時間休閒玩家** | 在網頁或桌面隨時開一局（單局目標約 1～3 分鐘），追求打破個人最高分紀錄。 | 隨開即玩、操作直覺、單局節奏緊湊、重開門檻低。 |
| **2. 街機動作與反應挑戰者** | 熟悉《Chrome 小恐龍》或同類橫向跑酷，喜歡速度攀升與極限操作博弈。 | 追求高速閃避、擦身風險回報、超頻 2X 爆發與超越榜單紀錄。 |

---

## 4 MDA

### 4.1 Mechanics（機制層）

1. **操作機制 (Controls)**：支援跳躍（`Jump`）、滑行／空中速降（`Slide`）、能量滿格時手動觸發超頻（`Overdrive`）、暫停（`ESC`）與 2 組預設鍵位切換（`Preset1` / `Preset2`）。
2. **碰撞與感應機制 (Collision & Sensor)**：主角核心碰撞箱（`BoxCollider2D`）與障礙物本體（`Obstacle` Trigger）重疊時，非超頻狀態立即觸發死亡；通過外圍 `NearMissSensor`（`NearMiss` Trigger）且未撞擊本體並離開時，判定擦身成功。
3. **獎勵與超頻機制 (Rewards & Overdrive)**：擦身成功增加超頻能量（上限 `100%`）；能量達 `100%` 且由玩家手動觸發後，進入短暫無敵狀態（無視致命碰撞、撞障改為擊碎回池、不可再累積擦身能量）並啟用 `2X` 分數倍率；超頻結束瞬間清除半徑 `overdriveClearRadius` 內重疊障礙。
4. **計分與榜單機制 (Scoring & Leaderboard)**：依前進距離 $\Delta d = v(t) \times \Delta t$ 累加分數，超頻期間乘以 `2.0` 倍；結算後依本地 `PlayerPrefs` 維護前 3 名高分紀錄。
5. **難度與緩衝機制 (Difficulty & Safe Buffer)**：基礎速度依公式線性成長至上限，障礙類型依時間解鎖，生成間隔依公式縮短並受安全淨空與防連擊限制約束，每累計 `bufferTriggerCount` 組後插入 `safeBufferDuration` 無障礙緩衝帶。
6. **核心規則 (Core Rules)**：單局制（無血量條、無復活接關）；`GameRules`（SO）唯讀，`GameSessionState` 每局重置。

### 4.2 MDA 三欄對應表（預期體驗均標示 `[假設]`）

| Mechanics（機制） | Dynamics（玩家行為與策略） | Aesthetics（預期體驗 `[假設]`） |
| :--- | :--- | :--- |
| 雙鍵操作 + 3 類障礙（矮障、高障、組合障） | 在移動中辨識高低與節奏，切換提前起跳或壓秒起跳／滑行。 | **`[假設]` 感官刺激與心流（Sensation & Flow）**：零延遲操作與節奏變化帶來專注與沉浸。 |
| `NearMissSensor` + 能量累積 | 在安全路線與貼近障礙邊緣之間抉擇，主動刷取能量。 | **`[假設]` 緊張刺激與冒險快感（Tension & Thrill）**：極限閃避帶來高張力與刺激感。 |
| 手動觸發超頻（無敵 + `2X` 倍率） | 扣住滿格能量，挑選高密度區或高速段開啟以最大化生存與得分。 | **`[假設]` 掌控感與爆發爽快感（Power & Mastery）**：從被動閃避轉為主動衝高分與清障。 |
| 線性加速 + 階段解鎖 + 安全緩衝帶 | 高速段全力專注，進入緩衝帶時短暫喘息、調整呼吸與準備下一波。 | **`[假設]` 節奏張力（Pacing & Challenge）**：有張有弛，降低單純加速造成的疲勞。 |
| 單局制 + 本地 Top 3 榜單 | 單局時間短、死因明確，傾向快速重開挑戰更高分或超越榜單標竿。 | **`[假設]` 自我挑戰與競爭欲（Challenge & Self-Competition）**：激發「再一局就能破紀錄」的重玩意願。 |

### 4.3 挫折風險與驗證指標

* **風險 1 — 判定框與視覺不符**：若致命碰撞箱大於視覺輪廓，會造成「沒碰到卻死」的挫敗；以 Scene Gizmos 逐幀檢視並控制碰撞箱大小（`TC-MN-01`）。
* **風險 2 — 連續障礙無解間距**：高速下若間距不足或高空障後緊接地面障且無緩衝，會產生必死局；以 `GR-05` 邊緣淨空公式、高接矮緩衝與 `180 s` 自動跑測（`TC-PM-10`）防堵。
* **風險 3 — 超頻結束瞬間暴斃**：超頻倒數歸零時若仍與障礙重疊，需於結束當下清除重疊障礙（`GR-06`、`TC-PM-08`）。
* **可觀察驗證指標**：單局平均擦身次數、超頻能量滿格至觸發延遲秒數、超頻結束 `0.5 s` 內死亡佔比、結算到點擊 Retry 的反應時間與連續遊玩局數（`TC-MN-05`）。

---

## 5 Flow 難度

> **聲明**：本章所有數值與公式參數均為**待驗證初始值（Unverified Initial Parameters / `[待測試]` 或 `TBD`）**，需透過實機試玩驗證與微調。

### 5.1 速度曲線與視野預判分析

* **視角與有效預判距離**：`Main Camera` 正交大小為 `5`（16:9 畫面寬度約 `17.78 units`，可視 $X \in [-8.89, +8.89]$），主角錨定於 `playerAnchorX = -5.0`，故畫面右緣至主角的有效水平預判距離為：

  $$
  D_{\text{view}} = 8.89 - (-5.0) = 13.89\ \text{units}
  $$
* **線性加速公式**：

  $$
  v(t) = \min\big(\text{maxSpeed},\ \text{initialSpeed} + \text{acceleration} \times t\big)
  $$

  初始基準：`initialSpeed = 5.0 units/s`、`acceleration = 0.05 units/s²`、`maxSpeed = 10.0 units/s`（於 $t = 100\ \text{s}$ 達上限 `10.0 units/s`）。
* **生成間隔曲線公式**：設速度進度比例 $u = \text{clamp01}\!\left(\frac{v(t) - \text{initialSpeed}}{\text{maxSpeed} - \text{initialSpeed}}\right)$，則生成間隔為：

  $$
  I(t) = \text{baseSpawnInterval} - (\text{baseSpawnInterval} - \text{minSpawnInterval}) \times (1.625u - 0.625u^2)
  $$

  初始基準：`baseSpawnInterval = 2.20 s`、`minSpawnInterval = 1.20 s`。

| 經過時間 $t$ | 速度進度 $u$ | 當前速度 $v(t)$ | 有效視野通過時間 ($13.89 / v(t)$) | 生成間隔 $I(t)$ | 障礙中心距 $D_{\text{center}} = v(t) \times I(t)$ | 階段與 Flow 定位（`[假設]`） |
| :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| `0 s` | `0.0` | `5.00 units/s` | `2.78 s` | `2.20 s` | `11.00 units` | 暖身期：僅 `Obs_Low`，建立操作與擦身手感 |
| `20 s` | `0.2` | `6.00 units/s` | `2.32 s` | `1.90 s` | `11.40 units` | 進入期（`t >= 20 s`）：解鎖 `Obs_High` |
| `40 s` | `0.4` | `7.00 units/s` | `1.98 s` | `1.65 s` | `11.55 units` | 成長期（`t >= 40 s`）：解鎖 `Obs_Combo_A` |
| `60 s` | `0.6` | `8.00 units/s` | `1.74 s` | `1.45 s` | `11.60 units` | 高專注期：節奏加快，超頻時機影響生存與得分 |
| `80 s` | `0.8` | `9.00 units/s` | `1.54 s` | `1.30 s` | `11.70 units` | 高壓挑戰期：接近速度上限，考驗連續反應 |
| `>= 100 s` | `1.0` | `10.00 units/s` | `1.39 s` | `1.20 s` | `12.00 units` | 極限考驗期：速度鎖定上限，考驗組合應對與擦身博弈 |

### 5.2 可玩性限制與安全緩衝帶

1. **物理跳躍與安全邊緣淨空**：在 `gravityScale = 4.5`、`jumpForce = 14.0`、Unity 預設 $g = 9.81\ \text{m/s}^2$、下落重力倍率 `fallGravityMultiplier = 1.4` 下，完整起跳與落地滯空時間約 `0.585 s`（最高點約 `2.22 units`），小於安全動作時間基準 `minSafeActionTime = 0.90 s`（含反應與動作裕度）。相鄰障礙**邊緣淨空距離**（扣除前後障礙各自半寬）須滿足：

   $$
   D_{\text{safe}}(v) = v(t) \times \text{minSafeActionTime} + W_{\text{player}}
   $$

   於最高速 `10.0 units/s` 且 $W_{\text{player}} = 1.0\ \text{unit}$ 時，$D_{\text{safe}}(10.0) = 10.0 \times 0.90 + 1.0 = 10.0\ \text{units}$。
2. **互斥與連擊限制**：
   * `Obs_High` 後方若緊接 `Obs_Low`，邊緣淨空須額外增加 $0.3 \times v(t)\ \text{units}$（`v = 10.0` 時額外 `+3.0 units`，即至少 `13.0 units`）。
   * 禁止連續出現超過 3 個同類型單體障礙（最多連 3）；禁止連續出現 2 個 `Obs_Combo_A`（生成 `Obs_Combo_A` 後下一組必為單體障礙或觸發緩衝帶）。
3. **安全緩衝帶 (Safe Buffer Zone)**：每次 `ObstacleSpawner` 生成計為 `1` 組（`Obs_Combo_A` 亦計為 `1` 組）；每累計 `bufferTriggerCount`（初始 `8` 組）後，強制插入 `safeBufferDuration`（初始 `2.50 s`）無障礙區間。

---

## 6 SDT

> **方法論聲明**：Autonomy、Competence 與 Relatedness 屬於主觀心理狀態；可觀察行為指標僅為間接參考（Proxy），須搭配 5 點李克特量表自陳題目交叉檢驗。

| 心理需求 | 專案定位 | 對應設計功能 | 間接行為指標（Proxy） | 主觀驗證方向 | 實作難度 |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **Autonomy（自主性）** | 核心驅動之一 | • 手動觸發超頻時機<br>• 穩健閃避 vs. 貼臉擦身選擇<br>• 2 組預設鍵位切換 | 能量滿格至觸發超頻延遲、擦身嘗試頻率變化 | 自主決策感與操作順手度自陳題目 | ★☆☆☆☆ |
| **Competence（勝任感）** | 最核心驅動力 | • 擦身成功與超頻擊碎即時回饋<br>• 結算分數、存活時間、擦身次數與 `NEW RECORD!` 標章 | 跨局存活時間／分數成長、結算後快速重開率 | 節奏掌控感與回饋成就感自陳題目 | ★★☆☆☆ |
| **Relatedness（關聯性）** | 受限維度（單機離線） | • 同機本地 Top 3 街機榜單（純本地 `PlayerPrefs`）<br>• 預設基準榜單紀錄 | 同機輪流挑戰次數、超越基準紀錄比例 | 榜單標竿激勵感與同機分享意願自陳題目 | ★★☆☆☆ |

---

## 7 核心循環

### 7.1 核心循環流程圖

```mermaid
flowchart TD
    Start(["啟動遊戲 / 載入 MainScene"]) --> LoadPrefs["讀取本地 PlayerPrefs (Top 3 與按鍵 Preset)"]
    LoadPrefs --> MainMenu["MainMenu 主選單"]

    MainMenu -->|"切換 Preset 1 / 2"| SavePreset["更新 Preset 並寫入 PlayerPrefs"]
    SavePreset --> MainMenu
    MainMenu -->|"點擊 Exit (僅 Windows)"| QuitApp(["結束程式"])
    MainMenu -->|"點擊 Start"| InitReady["進入 Ready：重置 GameSessionState / 回收障礙池 / 主角定位"]

    InitReady --> ReadyState["Ready 準備起跑"]
    ReadyState -->|"按下 Space (僅開始，不跳躍)"| PlayingLoop["Playing 單局進行中<br/>累計 elapsedTime / 推進 v(t) / 生成障礙與緩衝帶 / 累加分數"]

    PlayingLoop --> PauseInput{"是否按下 ESC?"}
    PauseInput -->|"是"| PausedState["Paused 暫停 (Time.timeScale = 0, BGM x0.25)"]
    PausedState -->|"按下 ESC 或點擊 Resume"| PlayingLoop
    PausedState -->|"點擊 Menu"| MainMenu

    PauseInput -->|"否"| ActionInput{"偵測玩家輸入"}
    ActionInput -->|"Jump"| DoJump["執行跳躍 / 短跳截斷 / 可變重力"]
    ActionInput -->|"Slide"| DoSlide["執行滑行縮放 / 空中速降"]
    ActionInput -->|"Overdrive (能量 100%)"| DoOverdrive["啟動超頻：無敵 + 2X 倍率 + 倒數"]
    ActionInput -->|"無有效輸入"| TickWorld

    DoJump --> TickWorld["更新物理、超頻倒數與世界捲動"]
    DoSlide --> TickWorld
    DoOverdrive --> TickWorld

    TickWorld --> OverdriveEnd{"超頻倒數是否剛歸零?"}
    OverdriveEnd -->|"是"| ClearNear["清除 overdriveClearRadius 內重疊障礙並結束超頻"]
    OverdriveEnd -->|"否"| CheckHit
    ClearNear --> CheckHit

    CheckHit{"碰撞與感應判定"}
    CheckHit -->|"無接觸"| PlayingLoop
    CheckHit -->|"通過 NearMissSensor 且未撞擊"| OnNearMiss["nearMissCount + 1 / 增加超頻能量 (上限 100%)"]
    OnNearMiss --> PlayingLoop

    CheckHit -->|"觸及 Obstacle 本體"| IsInvincible{"是否處於超頻無敵?"}
    IsInvincible -->|"是"| SmashObs["擊碎障礙並回收 / 維持 2X 計分"]
    SmashObs --> PlayingLoop

    IsInvincible -->|"否"| OnDeath["進入 GameOver：停止捲動與生成 / 結算數據"]
    OnDeath --> RankEval["比對本地 Top 3：上榜先以預設縮寫寫入；超越第 1 名顯示 NEW RECORD!"]
    RankEval --> GameOverState["GameOver 結算面板 (過 restartInputDelay 後可重玩)"]

    GameOverState -->|"點擊 Retry"| InitReady
    GameOverState -->|"點擊 Menu"| MainMenu
```

---

## 8 狀態機

### 8.1 五大狀態機圖

```mermaid
stateDiagram-v2
    [*] --> MainMenu : 啟動 / 載入 MainScene

    state MainMenu {
        [*] --> MenuIdle
        MenuIdle --> MenuIdle : 切換按鍵預設 (Preset 1 / 2)
    }

    MainMenu --> Ready : 點擊 Start
    MainMenu --> [*] : 點擊 Exit (僅 Windows)

    Ready --> Playing : 按下 Space (僅開始，不跳躍)

    Playing --> Paused : 按下 ESC
    Playing --> GameOver : 非超頻狀態觸及 Obstacle 本體

    Paused --> Playing : 按下 ESC 或點擊 Resume
    Paused --> MainMenu : 點擊 Menu (先還原 Time.timeScale = 1 與 BGM 音量)

    GameOver --> Ready : 點擊 Retry (須過 restartInputDelay)
    GameOver --> MainMenu : 點擊 Menu
```

### 8.2 狀態行為與轉移規範

| 狀態 | 進入 (`OnEnter`) | 允許輸入 | 啟用系統 | 停止系統 | 離開 (`OnExit`) 與轉移 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`MainMenu`** | `Time.timeScale = 1`、回收障礙、顯示 `Panel_MainMenu`、載入本地榜單與 Preset | Start、切換 Preset、Exit（僅 Windows） | `MainMenuUI`、本地榜單與 Preset 儲存 | 局內計時、角色物理、生成、計分 | Start $\rightarrow$ `Ready`；Exit $\rightarrow$ 結束（Windows） |
| **`Ready`** | 重置 `GameSessionState`、清空障礙池、主角置於 `(playerAnchorX, groundTopY)`、僅啟用 `System` Action Map、顯示 `Panel_Ready` | 僅 `[Space]` 開始（不傳遞給 `Jump`） | `ReadyUI` 提示、主角待機/跑步動畫 | 局內計時、世界捲動、`Gameplay` 動作、`ESC` 暫停、生成、計分 | Space $\rightarrow$ `Playing`（下一幀啟用 `Gameplay` Map） |
| **`Playing`** | `Time.timeScale = 1`、BGM 音量 `1.0`、顯示 `Panel_HUD`、啟用 `Gameplay` 與 `Pause` | Jump、Slide、Overdrive（能量 `100%`）、`ESC` | `elapsedTime`、$v(t)$ 捲動、物理/碰撞/擦身/超頻、生成與緩衝帶、計分 | 選單/結算操作、Preset 切換 | `ESC` $\rightarrow$ `Paused`；非超頻撞障 $\rightarrow$ `GameOver` |
| **`Paused`** | `Time.timeScale = 0`、疊加顯示 `Panel_Paused`（保留 `Panel_HUD` 凍結顯示）、BGM 音量降為 `0.25` 倍 | `ESC` 或 Resume、Menu | `PausedUI` 互動、`Panel_HUD` 靜態疊加 | `elapsedTime`、超頻倒數、物理、捲動、生成、計分 | `ESC`/Resume $\rightarrow$ 還原 `timeScale=1` 與 BGM 音量 $\rightarrow$ `Playing`；Menu $\rightarrow$ 還原 `timeScale=1` 與 BGM 音量、回收障礙、關 `Panel_Paused` 與 `Panel_HUD` $\rightarrow$ `MainMenu` |
| **`GameOver`** | `Time.timeScale = 1`、停捲動與生成、結算分數/存活時間/擦身數與 Top 3（超越第 1 名顯示 `NEW RECORD!`）、啟動 `restartInputDelay`、顯示 `Panel_GameOver` | 過 `restartInputDelay` 後：輸入 3 字元縮寫、Retry、Menu | `GameOverUI`、`LocalLeaderboard` 讀寫、`restartInputDelay` 計時 | 局內計時、速度推進、捲動、生成、角色動作、`ESC`、計分 | Retry（過延遲）$\rightarrow$ `Ready`；Menu $\rightarrow$ `MainMenu` |

---

## 9 遊戲規則及參數

> **編號對齊說明**：原 `GDD_draft.md` 第 6 章定義了 `GR-01`～`GR-09`（共 9 條核心規則）；本節完整保留 `GR-01`～`GR-09` ID，並對應擴充拆分為 **`R001`–`R014`**（供 `Docs/GameRules.md` 索引使用），兩者數值與條件嚴格一致。

### 9.1 規則對照表（`GR-01`～`GR-09` 與 `R001`–`R014`）

| 新規則 ID | 原 GDD 規則 ID | 規則名稱 | 觸發與核心條件 | 關鍵參數與單位 |
| :--- | :---: | :--- | :--- | :--- |
| **`R001`** | `GR-01` | 玩家水平錨定與世界捲動 | 處於 `Playing` 依 $v(t)$ 向 $-X$ 捲動；`Ready`/`Paused`/`GameOver` 捲動速度為 `0`。 | `playerAnchorX = -5.0` `units` `[待測試]` |
| **`R002`** | `GR-02` | 動態線性加速曲線 | `Playing` 下 $v(t) = \min(\text{maxSpeed},\ \text{initialSpeed} + \text{acceleration} \times t)$；`Paused` 凍結 $t$，`Ready` 重置。 | `initialSpeed = 5.0` `units/s`、`acceleration = 0.05` `units/s²`、`maxSpeed = 10.0` `units/s` `[待測試]` |
| **`R003`** | `GR-03` | 跳躍、短跳截斷與可變重力 | `Playing` 接地或 `coyoteTime` 內起跳；放開跳躍鍵乘以 `jumpCutMultiplier`；下落套用 `fallGravityMultiplier`；`Ready` 按 `Space` 不跳躍；滑行中不可直接跳躍。 | `jumpForce = 14.0` `units/s` `[待測試]`、`jumpCutMultiplier = 0.5` `[TBD]`、`coyoteTime = 0.08` `s` `[TBD]`、`gravityScale = 4.5` `[待測試]`、`fallGravityMultiplier = 1.4` `[TBD]` |
| **`R004`** | `GR-04` | 滑行碰撞縮放與空中速降 | 接地滑行縮減碰撞箱高度（`1.8 → 0.9 units`，底邊對齊）；頭頂 `Obstacle` Trigger 無阻擋才起身；空中按滑行以 `-fastFallSpeed` 速降並銜接滑行。 | `fastFallSpeed = 20.0` `units/s` `[待測試]`、`slideColliderHeightRatio = 0.5` `[待測試]` |
| **`R005`** | `GR-05` | 障礙時間階段解鎖與間隔公式 | `t < 20s` 僅 `Obs_Low`；`t >= 20s` 解鎖 `Obs_High`；`t >= 40s` 解鎖 `Obs_Combo_A`；間隔依 $I(t)$ 公式計算（介於 `baseSpawnInterval` 與 `minSpawnInterval`）。 | `baseSpawnInterval = 2.20` `s`、`minSpawnInterval = 1.20` `s`、`highObstacleUnlockTime = 20.0` `s`、`comboObstacleUnlockTime = 40.0` `s` `[待測試]` |
| **`R006`** | `GR-05` | 防死局邊緣淨空與連擊禁制 | 扣除前後半寬後邊緣淨空須 $\ge D_{\text{safe}}(v) = v(t) \times \text{minSafeActionTime} + W_{\text{player}}$；高接矮額外加 $0.3 \times v(t)$ 淨空；禁連 4 同類單體與連 2 `Obs_Combo_A`。 | `minSafeActionTime = 0.90` `s` `[待測試]`、`lowObstacleWidth = 1.0`、`highObstacleWidth = 1.4`、`comboObstacleWidth = 12.5` `units` `[固定]` |
| **`R007`** | `GR-05` | 安全緩衝帶強制插入 | 每次生成計為 `1` 組（`Obs_Combo_A` 亦計 `1` 組）；每累計 `bufferTriggerCount` 組後插入 `safeBufferDuration` 無障礙區間。 | `bufferTriggerCount = 8` `組`、`safeBufferDuration = 2.50` `s` `[待測試]` |
| **`R008`** | `GR-06` | 致命碰撞與單次擦身感應 | 非超頻觸及 `Obstacle` 本體即死亡；通過 `NearMissSensor` 且未撞擊並離開時 `nearMissCount + 1` 且加能量（單一障礙僅計一次，超頻中不加能量）。 | `nearMissEnergyGain = 25.0` `%` `[待測試]`、`maxOverdriveEnergy = 100.0` `%` `[固定]` |
| **`R009`** | `GR-06` | 超頻無敵狀態與結束清障 | 能量 `100%` 手動觸發後無敵持續 `overdriveDuration`（撞障擊碎回池、維持 `2X` 計分）；結束瞬間清除 `overdriveClearRadius` 內重疊障礙（不額外給分）。 | `overdriveDuration = 5.0` `s` `[待測試]`、`overdriveClearRadius = 2.5` `units` `[TBD]` |
| **`R010`** | `GR-07` | 距離計分與超頻 2X 倍率 | `Playing` 每幀依 $\Delta d = v(t) \times \Delta t$ 累加 $\Delta\text{Score} = \Delta d \times \text{baseScorePerUnit} \times M$（常態 $M=1$，超頻 $M=\text{overdriveScoreMultiplier}$）；`Paused`/`GameOver` 停計。 | `baseScorePerUnit = 10.0` `分/unit` `[待測試]`、`overdriveScoreMultiplier = 2.0` `[固定]` |
| **`R011`** | `GR-08` | 暫停降音與時間凍結 | `Playing` 按 `ESC` 進 `Paused`，`Time.timeScale = 0` 且 `bgmSource.volume` 調為 `pausedBgmVolumeRatio` 倍；恢復／回主選單時還原 `1.0`。 | `pausedBgmVolumeRatio = 0.25` `[固定]` |
| **`R012`** | `GR-08` | 結算重玩防誤觸與平台退出 | `GameOver` 須過 `restartInputDelay` 才可觸發 Retry；Exit 按鈕僅 Windows 顯示並結束程式，WebGL 隱藏。 | `restartInputDelay = 0.3` `s` `[TBD]` |
| **`R013`** | `GR-09` | 本地 Top 3 街機榜單與預設基準 | 純本地 `PlayerPrefs` 降冪保留前 3 名；無紀錄時預載 `DEV - 5000`、`SYS - 3000`、`BOT - 1500`；超越第 1 名顯示 `NEW RECORD!`。 | `defaultDevName = "DEV"` `[固定]`、`defaultDevScore = 5000` `分` `[待測試]` |
| **`R014`** | `GR-09` | 三字元縮寫正規化與即時寫入 | 進入前 3 名先以預設 `"AAA"` 寫入，開放輸入 3 個英數大寫字元即時覆寫更新（無效／空白正規化為 `"AAA"`）。 | 3 字元英數大寫（純本地 `PlayerPrefs`） |

### 9.2 `GameRules`（ScriptableObject）唯讀參數清單（共 31 欄位）

所有欄位皆存放於 `Assets/_Project/Configs/DefaultGameRules.asset`，執行期僅供唯讀，每局動態狀態存於 `GameSessionState`：

* **速度與錨點（4 欄）**：`playerAnchorX = -5.0`、`initialSpeed = 5.0`、`acceleration = 0.05`、`maxSpeed = 10.0`。
* **跳躍、重力與滑行（7 欄）**：`jumpForce = 14.0`、`jumpCutMultiplier = 0.5 [TBD]`、`coyoteTime = 0.08 [TBD]`、`gravityScale = 4.5`、`fallGravityMultiplier = 1.4 [TBD]`、`fastFallSpeed = 20.0`、`slideColliderHeightRatio = 0.5`。
* **生成與緩衝帶（10 欄）**：`baseSpawnInterval = 2.20`、`minSpawnInterval = 1.20`、`minSafeActionTime = 0.90`、`bufferTriggerCount = 8`、`safeBufferDuration = 2.50`、`highObstacleUnlockTime = 20.0`、`comboObstacleUnlockTime = 40.0`、`lowObstacleWidth = 1.0`、`highObstacleWidth = 1.4`、`comboObstacleWidth = 12.5`。
* **擦身與超頻（4 欄）**：`nearMissEnergyGain = 25.0`、`maxOverdriveEnergy = 100.0`、`overdriveDuration = 5.0`、`overdriveClearRadius = 2.5 [TBD]`。
* **計分、重開、音效與榜單（6 欄）**：`baseScorePerUnit = 10.0`、`overdriveScoreMultiplier = 2.0`、`restartInputDelay = 0.3 [TBD]`、`pausedBgmVolumeRatio = 0.25`、`defaultDevName = "DEV"`、`defaultDevScore = 5000`。

---

## 10 角色／障礙

### 10.1 主角規格 (`Player.prefab`)

* **位置與地面基準**：X 軸鎖定於 `playerAnchorX = -5.0`，地面基準頂緣位於 `groundTopY = -3.0`。
* **碰撞體尺寸**：`BoxCollider2D`（`IsTrigger = false`，Pivot 對齊腳底）：
  * 站立：`1.0 x 1.8 units`，`offset = (0, 0.9)`。
  * 滑行（`slideColliderHeightRatio = 0.5`）：`1.0 x 0.9 units`，`offset = (0, 0.45)`（底邊貼齊地面）。
* **動畫狀態（4 組基本狀態）**：`Run`、`Jump`、`Slide`、`Dead`（由 `Player_AC.controller` 透過 `IsGrounded`、`IsSliding`、`IsOverdrive`、`Die` 控制）。

### 10.2 三類障礙物規格

| 障礙代號 | 類型 | 尺寸與高度設定 | 感應框 (`NearMissSensor`) | 應對方式與解鎖時機 |
| :--- | :--- | :--- | :--- | :--- |
| **`Obs_Low`** | 地面矮障 | 本體 `1.0 x 1.4 units`（`IsTrigger = true`，Layer `Obstacle`），置於 `lowObstacleY = -2.3`（底邊貼地 `groundTopY = -3.0`） | 外圍 `2.2 x 2.2 units`（`IsTrigger = true`，Layer `NearMiss`） | 跳躍閃避或貼近擦身；`t = 0 s` 起可用 |
| **`Obs_High`** | 高空懸掛障 | 本體 `1.4 x 1.6 units`（`IsTrigger = true`，Layer `Obstacle`），底緣離地 `1.2 units`（中心 `highObstacleY = -1.0`） | 外圍 `2.6 x 2.2 units`（底緣延伸至離地 `0.85 units`，Layer `NearMiss`） | 滑行通過（站立 `1.8` 必撞）；`t >= 20.0 s` 解鎖 |
| **`Obs_Combo_A`** | 連續組合障 | 總寬 `12.5 units`（含兩組 `Obs_Low` 以 `10.5 units` 邊緣淨空排列，中心距 `11.5 units`） | 各節點各自配備 `NearMissSensor` | 連續節奏跳躍閃避；`t >= 40.0 s` 解鎖（不可連 2） |

---

## 11 計分與獎勵

1. **距離計分**：於 `Playing` 每幀計算位移 $\Delta d = v(t) \times \Delta t$，得分增量為：

   $$
   \Delta\text{Score} = \Delta d \times \text{baseScorePerUnit} \times M
   $$

   常態 $M = 1.0$；超頻啟動期間 $M = \text{overdriveScoreMultiplier} = 2.0$。內部以浮點累加，HUD 與結算以整數呈現。
2. **擦身獎勵**：單一障礙觸發一次擦身時，`nearMissCount + 1`，超頻能量增加 `nearMissEnergyGain`（初始 `25.0%`，上限 `100.0%`）；超頻進行中不累積擦身能量。
3. **超頻獎勵**：能量達 `100.0%` 後由玩家手動按鍵啟動，持續 `overdriveDuration`（初始 `5.0 s`），期間無敵（撞障改為擊碎回池、不死亡）並享 `2X` 分數倍率；倒數歸零時清除半徑 `overdriveClearRadius` 內重疊障礙。
4. **本地排行榜獎勵**：單局結束依本地 `PlayerPrefs` Top 3 結算，超越第 1 名顯示 `NEW RECORD!` 標章，進入前 3 名可輸入 3 字元大寫英數縮寫即時存檔。

---

## 12 UI/UX

### 12.1 五大介面面板 (`MainCanvas`)

| 面板名稱 | 對應狀態 | 介面內容與互動規範 |
| :--- | :--- | :--- |
| **`Panel_MainMenu`** | `MainMenu` | 顯示遊戲標題、Start 按鈕、鍵位 Preset 1 / 2 切換控制、本地 Top 3 榜單；Exit 按鈕僅於 Windows 顯示，WebGL 平台隱藏。 |
| **`Panel_Ready`** | `Ready` | 顯示操作按鍵圖示、「按 SPACE 起跑」閃爍提示與 1 行極簡擦身／超頻引導（如 `貼近障礙充能 → 滿格按 [Shift/E] 超頻 2X`）。 |
| **`Panel_HUD`** | `Playing`（並於 `Paused` 保留靜態疊加顯示） | 顯示即時整數分數、超頻能量條百分比與滿格提示、超頻啟動時之 `2X` 倍率與剩餘秒數。 |
| **`Panel_Paused`** | `Paused`（疊加於 `Panel_HUD` 上方） | 顯示暫停提示、Resume 按鈕與 Menu 按鈕（`Time.timeScale = 0`）。 |
| **`Panel_GameOver`** | `GameOver` | 顯示本局分數、存活時間與擦身次數；超越第 1 名顯示 `NEW RECORD!`；進前 3 名提供 3 字元大寫英數輸入即時覆寫；過 `restartInputDelay` 後啟用 Retry 與 Menu 按鈕。 |

### 12.2 預設按鍵配置 (`Preset1` / `Preset2`)

* **Preset 1（`Keyboard`）**：跳躍 `W / UpArrow / Space`、滑行／速降 `S / DownArrow`、超頻 `Shift / E`、暫停 `ESC`。
* **Preset 2（`Keyboard&Mouse`）**：跳躍 `Mouse Left / Space`、滑行／速降 `Mouse Right`、超頻 `E / Shift`、暫停 `ESC`。

---

## 13 美術及音效

1. **美術風格與素材（`TBD`）**：
   * 美術風格（賽博龐克／霓虹幾何、像素復古或扁平剪影）與素材來源（免費商用素材或自製／AI 靜態圖）尚待最終確認（標示 `TBD`）。
   * `GroundChunk.prefab` 僅作純視覺捲動（無碰撞體）；`ParallaxBackground` 依遠、中、近層級倍率隨 $v(t)$ 捲動。
2. **音效與配樂**：
   * 集中由 `AudioManager` 播放 BGM 與 6 類 SFX：跳躍、滑行、擦身、超頻啟動、超頻擊碎（`smashClip`）、死亡撞擊（`deathClip`）。
   * 進入 `Paused` 時 `bgmSource.volume` 乘以 `pausedBgmVolumeRatio`（`0.25` 倍），恢復或返回主選單時還原為 `1.0` 倍；不暫停 `AudioListener`。

---

## 14 Scene/Hierarchy/Prefab

### 14.1 場景與 Hierarchy

* **唯一核心場景**：`Assets/_Project/Scenes/MainScene.unity`。
* **Hierarchy 結構**：
  * `--- MANAGERS ---`：`GameManager`、`InputReader`、`ObjectPooler`、`AudioManager`
  * `--- CAMERAS & LIGHTS ---`：`Main Camera`（Orthographic Size `5`）
  * `--- WORLD ---`：`Player`、`GroundSystem`（靜態地面碰撞線，`groundTopY = -3.0`）、`ParallaxBackground`、`ObstacleSpawner`
  * `--- UI ---`：`EventSystem`（掛載 `InputSystemUIInputModule`）、`MainCanvas`（`1920x1080`，含五大 Panel）

### 14.2 Prefab 與物理 Layer 矩陣

* **Prefab 清單**：`Player.prefab`、`GroundChunk.prefab`、`Obs_Low.prefab`、`Obs_High.prefab`、`Obs_Combo_A.prefab`（均置於 `Assets/_Project/Prefabs/`）。
* **Tags 與 Layers**：
  * Tags：`MainCamera`、`Player`、`Ground`、`Obstacle`、`NearMissSensor`
  * Layers：`0: Default`、`5: UI`、`6: Player`、`7: Ground`、`8: Obstacle`、`9: NearMiss`
* **2D 碰撞矩陣**：`Player` 與 `Ground` 為實體碰撞（`IsTrigger = false`）；`Player` 與 `Obstacle`、`NearMiss` 為 Trigger（`IsTrigger = true`）；其餘互不碰撞。

---

## 15 Script/ScriptableObject

### 15.1 ScriptableObject 與執行期狀態

* `GameRules.cs`（`Assets/_Project/Scripts/Core/GameRules.cs`）：唯讀配置資產 `DefaultGameRules.asset`。
* `GameSessionState.cs`（`Assets/_Project/Scripts/Core/GameSessionState.cs`）：單局動態狀態容器，包含 `elapsedTime`、`currentSpeed`、`score`、`overdriveEnergy`、`overdriveTimer`、`isOverdriveActive`、`nearMissCount`，以及測試遙測欄位 `overdriveReadyTimestamp`、`overdriveHoldDuration`、`lastOverdriveEndTimestamp`、`timeSinceOverdriveEnd`。

### 15.2 腳本模組一覽

* **Core**：`GameState.cs`、`GameRules.cs`、`GameSessionState.cs`、`GameManager.cs`
* **Input**：`InputReader.cs`（封裝 `GameControls.inputactions`，嚴禁呼叫舊版 `Input` API）
* **Player**：`PlayerController.cs`、`PlayerCollision.cs`
* **Level**：`ObjectPooler.cs`、`ObstacleSpawner.cs`、`ObstacleMover.cs`、`ParallaxScroller.cs`
* **Audio**：`AudioManager.cs`
* **UI**：`UIManager.cs`、`MainMenuUI.cs`、`ReadyUI.cs`、`HudUI.cs`、`PausedUI.cs`、`GameOverUI.cs`、`LocalLeaderboard.cs`
* **Test（選配／QA）**：`AntiDeadlockAutoRunner.cs`、`PlaytestTelemetryLogger.cs`

---

## 16 Feature ID 規格

全專案共 20 個 Feature ID（均為 `Must`，僅 `TEST-01` 為 `Should`），與 `Docs/FeatureSpec.md` 完全一致：

| Feature ID | 名稱 | 關聯規則 (`R001`–`R014` / `GR-01`–`GR-09`) | 主要腳本 | 優先級 |
| :--- | :--- | :--- | :--- | :---: |
| `DATA-01` | 唯讀遊戲規則配置 (`GameRules` SO) | `R001`–`R014` (`GR-01`～`GR-09`) | `GameRules.cs` | `Must` |
| `DATA-02` | 單局執行期狀態容器 (`GameSessionState`) | `R001`、`R002`、`R008`–`R011` (`GR-01`、`GR-02`、`GR-06`–`GR-08`) | `GameSessionState.cs` | `Must` |
| `DATA-03` | 本地 Top 3 街機榜單與預設基準 | `R013`、`R014` (`GR-09`) | `LocalLeaderboard.cs` | `Must` |
| `CORE-01` | 新版輸入封裝與雙鍵位預設切換 | `R003`、`R004`、`R009`、`R011`、`R012` (`GR-03`、`GR-04`、`GR-06`、`GR-08`) | `InputReader.cs` | `Must` |
| `CORE-02` | 五大遊戲狀態機與防誤觸轉移 | `R003`、`R011`、`R012` (`GR-03`、`GR-08`) | `GameManager.cs`、`GameState.cs` | `Must` |
| `CORE-03` | 局內經過時間與動態線性速度曲線 | `R001`、`R002` (`GR-01`、`GR-02`) | `GameManager.cs`、`GameSessionState.cs` | `Must` |
| `PLAYER-01` | 主角 X 軸錨定與地面接地偵測 | `R001`、`R003` (`GR-01`、`GR-03`) | `PlayerController.cs` | `Must` |
| `PLAYER-02` | 土狼時間跳躍與可變重力控制 | `R003` (`GR-03`) | `PlayerController.cs` | `Must` |
| `PLAYER-03` | 滑行碰撞縮放與空中速降 | `R003`、`R004` (`GR-03`、`GR-04`) | `PlayerController.cs` | `Must` |
| `PLAYER-04` | 致命碰撞與單次擦身感應判定 | `R008` (`GR-06`) | `PlayerCollision.cs` | `Must` |
| `PLAYER-05` | 手動超頻無敵狀態與結束清障 | `R009` (`GR-06`) | `PlayerCollision.cs`、`GameManager.cs` | `Must` |
| `SPAWN-01` | 障礙物與地板物件池管理 | `R005`–`R007`、`R012` (`GR-05`、`GR-08`) | `ObjectPooler.cs` | `Must` |
| `SPAWN-02` | 障礙／地板左移與多層視差捲動 | `R001`、`R002` (`GR-01`、`GR-02`) | `ObstacleMover.cs`、`ParallaxScroller.cs` | `Must` |
| `SPAWN-03` | 防死局障礙生成與安全緩衝帶 | `R005`–`R007` (`GR-05`) | `ObstacleSpawner.cs` | `Must` |
| `SCORE-01` | 移動距離計分與超頻 2X 倍率 | `R010` (`GR-07`) | `GameManager.cs`、`GameSessionState.cs` | `Must` |
| `UI-01` | 五大面板切換、按鍵切換 UI 與 WebGL 退出隱藏 | `R011`–`R014` (`GR-08`、`GR-09`) | `UIManager.cs`、`MainMenuUI.cs`、`ReadyUI.cs`、`PausedUI.cs` | `Must` |
| `UI-02` | 遊玩中 HUD 即時數據與超頻提示 | `R008`–`R010` (`GR-06`、`GR-07`) | `HudUI.cs` | `Must` |
| `UI-03` | 結算數據面板、3 字元輸入與防誤觸重玩 | `R012`–`R014` (`GR-08`、`GR-09`) | `GameOverUI.cs` | `Must` |
| `AUDIO-01` | BGM 與跳躍／滑行／擦身／超頻／撞擊 SFX | `R008`、`R009`、`R011` (`GR-06`、`GR-08`) | `AudioManager.cs` | `Must` |
| `TEST-01` | Gizmos 判定框檢視與防死局自動跑測工具 | `R005`–`R009` (`GR-05`、`GR-06`) | `PlayerController.cs`、`PlayerCollision.cs`、`ObstacleSpawner.cs`、`AntiDeadlockAutoRunner.cs`、`PlaytestTelemetryLogger.cs` | `Should` |

---

## 17 任務依賴

依賴關係採單向無環圖（DAG），分為 6 個階段（Phase 1 至 Phase 6），禁止任何雙向或循環依賴：

```mermaid
flowchart LR
    P1["Phase 1: DATA-01, DATA-02"] --> P2["Phase 2: CORE-01, CORE-02, CORE-03"]
    P2 --> P3["Phase 3: PLAYER-01..05"]
    P2 --> P4["Phase 4: SPAWN-01..03, SCORE-01, DATA-03"]
    P3 --> P4
    P3 --> P5["Phase 5: UI-01..03, AUDIO-01"]
    P4 --> P5
    P4 --> P6["Phase 6: TEST-01"]
```

---

## 18 Must/Should/Could

* **Must（19 項）**：`DATA-01`、`DATA-02`、`DATA-03`、`CORE-01`、`CORE-02`、`CORE-03`、`PLAYER-01`、`PLAYER-02`、`PLAYER-03`、`PLAYER-04`、`PLAYER-05`、`SPAWN-01`、`SPAWN-02`、`SPAWN-03`、`SCORE-01`、`UI-01`、`UI-02`、`UI-03`、`AUDIO-01`。
* **Should（1 項）**：`TEST-01`。
* **Could（0 項）**：4 週單人 MVP 不納入額外擴充功能。

---

## 19 測試與驗收

測試分 EditMode（`TC-EM-01`～`TC-EM-07`）、PlayMode（`TC-PM-01`～`TC-PM-12`）與人工測試（`TC-MN-01`～`TC-MN-05`），共 24 項測試案例；**所有尚未實際執行之案例均標示為 `Not Run`**，詳細前置條件、步驟與預期結果見 `Docs/TestPlan.md`。

---

## 20 四週時程

| 週次 | 重點任務 | 對應模組 / 階段 |
| :---: | :--- | :--- |
| **第 1 週** | 建立專案結構、`GameRules` SO、`GameSessionState`、`InputReader`、五大狀態機、主角錨定／跳躍／滑行物理、靜態地面與 `ObjectPooler`／視差捲動。 | Phase 1～Phase 4（`DATA-01..02`、`CORE-01..03`、`PLAYER-01..03`、`SPAWN-01..02`） |
| **第 2 週** | 完成防死局生成器與安全緩衝帶、致命碰撞與單次擦身感應、手動超頻無敵／清障、距離與 `2X` 計分、本地 Top 3 榜單。 | Phase 3～Phase 4（`PLAYER-04..05`、`SPAWN-03`、`SCORE-01`、`DATA-03`） |
| **第 3 週** | 串接五大 UI 面板、HUD 即時顯示、結算與 3 字元存檔、防誤觸重玩、WebGL 退出按鈕隱藏、`AudioManager`（BGM/SFX 與暫停降音）。 | Phase 5（`UI-01..03`、`AUDIO-01`） |
| **第 4 週** | 執行 EditMode／PlayMode／人工測試與 `180 s` 防死局跑測、修正缺陷、替換／整理美術音效素材、完成 Windows 與 WebGL 雙平台建置與容量／FPS 驗證。 | Phase 6（`TEST-01`、`TC-EM/PM/MN` 與雙平台建置） |

---

## 21 限制與 TBD

### 21.1 專案限制

1. **單人 4 週與離線單機限制**：無後端、無線上排行榜、無多角色商店或行動裝置虛擬搖桿。
2. **純本地儲存限制**：排行榜與按鍵 Preset 僅存於本機 `PlayerPrefs`（WebGL 依瀏覽器本機儲存機制）。
3. **輸入系統單一規範**：僅使用 Unity Input System，禁用舊版 `Input` API。

### 21.2 待確認事項 (`TBD`) 清單

* **美術風格與素材來源（`TBD`）**：尚未定案採用賽博龐克、像素復古或扁平剪影，以及免費商用素材或自製／AI 靜態圖。
* **遊戲正式名稱（`TBD`）**：暫定《時序衝刺：超頻跑酷》，待後續確認是否調整中英文名稱。
* **WebGL 打包容量上限與實測表現（`TBD`）**：目標 $\le 30\ \text{MB}$ 與近 60 FPS，待第 4 週實際 WebGL 建置後驗證。
* **部分手感與數值微調參數（`TBD`）**：`jumpCutMultiplier = 0.5 [TBD]`、`coyoteTime = 0.08 [TBD]`、`fallGravityMultiplier = 1.4 [TBD]`、`overdriveClearRadius = 2.5 [TBD]`、`restartInputDelay = 0.3 [TBD]`，需經 Playtest 實測確認。

---

## 22 參考資料

* `Docs/GDD_draft.md`（遊戲設計文件草稿 v1.1）
* `Docs/GDD_review.md`（第十一章 GDD 獨立審查報告）
* Csikszentmihalyi, M. — *Flow: The Psychology of Optimal Experience*（心流理論）
* Deci, E. L., & Ryan, R. M. — *Self-Determination Theory*（自我決定理論：Autonomy / Competence / Relatedness）
* Hunicke, R., LeBlanc, M., & Zubek, R. — *MDA: A Formal Approach to Game Design and Game Research*
* Unity 6 官方文件（Input System、2D Physics、ScriptableObject、UGUI / TextMeshPro、Unity Test Framework）