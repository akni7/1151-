# 遊戲設計文件草稿 (Game Design Document Draft)

- **專案名稱**：《時序衝刺：超頻跑酷》（暫名）
- **開發引擎與語言**：Unity 6 / C#
- **遊戲類型**：2D Endless Runner（2D 無盡跑酷）
- **目標平台**：Windows / WebGL
- **團隊規模與開發週期**：1 人 / 4 週
- **文件狀態**：草稿 v0.9（已整合第一章：遊戲概念與目標玩家、第二章：MDA 框架分析、第三章：心流理論與難度曲線設計、第四章：SDT 玩家動機分析、第五章：核心遊戲循環、第六章：遊戲規則與參數規格、第七章：遊戲狀態機規格、第八章：Unity 6 系統技術架構設計、第九章：功能拆解與規格矩陣）

---

## 第一章：遊戲概念與目標玩家 (Game Concept & Target Audience)

### 1.1 遊戲概念與架構總表

| 設計維度 | 規劃內容 |
| :--- | :--- |
| **核心概念 (Core Concept)** | **《時序衝刺：超頻跑酷》（暫名）** — 結合「經典雙鍵跑酷」與「風險回報能量過載」的 2D 無盡跑酷遊戲。玩家在不斷加速的關卡中閃避障礙，透過「擦身閃避（Near-Miss）」累積能量，主動觸發短暫無敵衝刺以換取高分倍率，考驗反應極限與貪分決策。 |
| **目標玩家 (Target Audience)** | 1. **碎片時間休閒玩家**：喜歡在網頁或桌面隨時開一局（單局 1～3 分鐘）、追求打破個人最高分紀錄。<br>2. **街機動作與反應挑戰者**：熱愛《Chrome 小恐龍》、《Geometry Dash》或《Canabalt》，享受節奏越來越快、腎上腺素飆升的爽快感。 |
| **三項核心特色 (3 Key Features)** | 1. **雙鍵直覺操作（跳躍 + 滑行/下墜）**：僅需兩個按鍵（支援鍵盤與滑鼠點擊），零學習門檻，完美契合 WebGL 網頁即時遊玩。<br>2. **擦身過載系統（Near-Miss Overdrive）**：貼近障礙物邊緣閃避成功可額外獲得能量；集滿後手動開啟「超頻模式」，短暫無視障礙並獲得 2 倍分數，創造「要穩健閃避還是貼臉賺能量」的刺激博弈。<br>3. **動態速度與節奏階段制（Dynamic Pace Tiers）**：基礎移動速度隨時間平滑線性加速至上限，同時依據距離階段升級障礙物組合複雜度，並穿插短暫的「安全緩衝帶」讓玩家喘息，避免單純線性加速帶來的視覺疲勞。 |
| **設計目標 (Design Goals)** | 1. **10 秒內上手**：進入遊戲無需長篇教學，畫面內用極簡圖示提示按鍵即可開跑。<br>2. **零延遲打擊感**：透過畫面微震動（Camera Shake）、粒子特效與音效回饋，讓跳躍落地與擦身判定具備紮實手感。<br>3. **順暢的雙平台體驗**：確保在 60 FPS 下穩定運行，且 WebGL 打包容量控制在輕量級（30MB 以內），載入迅速。 |
| **4 週可行性評估 (Feasibility)** | **高度可行（風險可控）**：<br>• **第 1 週**：核心移動、跳躍/滑行手感調校、無限捲動背景與物件池（Object Pooling）生成機制。<br>• **第 2 週**：擦身判定、超頻無敵狀態、計分與難度曲線公式。<br>• **第 3 週**：UI 介面（主選單、結算、本地 Top 3 最高分儲存）、音效與基礎粒子特效。<br>• **第 4 週**：美術資源替換、WebGL 輸出與解析度適配測試、Bug 修正。 |
| **與同類遊戲差異 (Differentiation)** | 傳統 2D Endless Runner（如小恐龍）多半是「被動反應、撐越久越好」，後期容易陷入機械式操作；本設計加入**「擦身風險回報」與「主動釋放超頻」**，賦予玩家主動控制節奏與爆發得分的策略空間。 |

---

### 1.2 範疇界定：MVP 與明確不做的功能 (Scope)

| 類別 | 包含項目 | 設計考量 |
| :--- | :--- | :--- |
| **MVP 必做功能** | • 單一主角（含跑步、跳躍、滑行、死亡 4 組基本狀態）<br>• 2 組預設操作按鍵配置切換（純本地儲存）<br>• 3 種基礎障礙物（地面矮障、高空懸掛障、連續組合障）<br>• 無限地形與背景視差捲動（Parallax Scrolling）<br>• 擦身判定與超頻衝刺狀態<br>• 分數計算、本地 Top 3 街機式高分榜（含內建 `DEV` 開發者基準分，`PlayerPrefs` 儲存）<br>• 基礎音效（跳躍、擦身、超頻、撞擊）與 BGM<br>• 開始畫面（`MainMenu`）、準備起跑待機（`Ready`）、暫停面板（`Paused`）、遊戲中 HUD、Game Over 結算面板（含擦身次數、存活時間與 `NEW RECORD!` 標章） | 構成完整核心循環（Core Loop）的最小集合，第 2 週結束前即可跑通完整一局。 |
| **明確不做的功能 (Out of Scope)** | • **線上排行榜 / 帳號系統**（省去後端伺服器與資安維護成本）<br>• **多角色與商店抽卡系統**（大幅減少動畫幀數與 UI 頁面工作量）<br>• **複雜劇情過場與對話框**<br>• **多關卡主題切換與 Boss 戰**<br>• **行動裝置虛擬搖桿 UI**（專注於 Windows 與網頁鍵鼠體驗） | 這些屬於商業化擴充內容，若在 4 週內加入極高機率導致專案爛尾。 |

---

### 1.3 待決事項清單 (Action Items — 待後續確認)

1. **美術風格與題材設定**：
  - A. 賽博龐克 / 霓虹幾何風
  - B. 像素復古風（Pixel Art）
  - C. 扁平剪影風（類似《Alto's Adventure》）
2. **操作按鍵配置預設細節**：
  - 已確認採雙鍵操作並支援 2 組預設鍵位切換（Preset 1：`W / 上 / Space` 跳躍、`S / 下` 滑行、`Shift / E` 開啟超頻；Preset 2：`滑鼠左鍵 / Space` 跳躍、`滑鼠右鍵` 滑行、`E / Shift` 開啟超頻），待實機手感測試後定案預設順序。
3. **美術素材來源策略**：
  - A. 全採用 Unity Asset Store / itch.io 免費商用素材
  - B. 自行繪製簡單幾何 / AI 生成靜態圖
4. **遊戲正式名稱**：沿用《時序衝刺：超頻跑酷》或另訂中英文名稱。

---

## 第二章：MDA 框架分析 (MDA Framework Analysis)

### 2.1 Mechanics（機制層：系統規則與參數定義）

嚴格基於 MVP 已確認功能，將底層機制拆解為六大模組：

1. **操作機制 (Controls)**：
  - 支援雙動作輸入：**跳躍（Jump）**（應對地面矮障）與 **滑行／下墜（Slide）**（縮小碰撞體高度以通過高空懸掛障，或於空中快速落地）。
  - **主動超頻觸發（Manual Overdrive Trigger）**：當超頻能量槽集滿（100%）時，由玩家手動按下觸發鍵啟動。
  - **預設鍵位切換**：提供 2 組固定按鍵配置供玩家於主選單選擇。
2. **碰撞機制 (Collision)**：
  - **致命碰撞箱（Hitbox）**：主角核心判定框與三類障礙物（地面矮障、高空懸掛障、連續組合障）發生重疊時，非超頻狀態下立即判定死亡（Game Over）。
  - **擦身感應框（Near-Miss Sensor）**：包覆於障礙物外圍的擴大觸發區域（Trigger）；主角進入感應框且未觸發致命碰撞框，離開障礙物瞬間判定為「擦身成功」。
3. **獎勵機制 (Rewards)**：
  - 成功觸發「擦身閃避」時，依比例增加超頻能量槽（Overdrive Gauge）。
  - 啟動「超頻模式」後，主角進入**短暫無敵狀態**（無視致命碰撞、可直接穿過障礙物），並啟動 **2 倍分數倍率（2x Score Multiplier）**，持續固定秒數後恢復常態。
4. **計分機制 (Scoring)**：
  - 基礎分數隨前進距離（或存活時間）持續累加；超頻期間所有距離得分以 2 倍計算。
  - 單局結束後結算總分、擦身次數與存活時間，若進入本機 Top 3 紀錄（`PlayerPrefs`），則更新排行榜並顯示 `NEW RECORD!` 標章。
5. **難度機制 (Difficulty)**：
  - **線性加速與階段組合制**：基礎移動速度採連續線性公式隨時間成長至上限，障礙物組合複雜度與生成間隔權重則隨階段推進平滑升級。
  - **安全緩衝帶（Safe Buffer Zone）**：在累計一定數量障礙或高密度連續組合障之後，強制插入一段無障礙的平緩地形供玩家調整節奏。
6. **核心規則 (Core Rules)**：
  - 單局制（無血量條、無復活接關），碰撞即結束並進入結算；無道具拾取、無多角色數值差異。

---

### 2.2 MDA 三欄對應表（Mechanics → Dynamics → Aesthetics）

> **說明**：下表之預期體驗均標示為 **`[假設]`**，需透過後續原型測試（Playtest）驗證是否如實發生。

| Mechanics（機制） | Dynamics（玩家行為與策略） | Aesthetics（預期體驗 `[假設]`） |
| :--- | :--- | :--- |
| **跳躍 + 滑行雙動作** 與 **三類基礎障礙組合**（矮障、高障、連續組合障） | 玩家在高速移動中快速辨識障礙高度，在「提前起跳求穩」與「壓秒起跳／滑行銜接下一個障礙」之間動態切換操作節奏。 | **`[假設]` 感官刺激與心流（Sensation & Flow）**：透過零延遲操作與節奏變化，讓玩家進入高度專注、手眼直覺反應的沉浸狀態。 |
| **擦身感應框** 與 **能量累積規則** | 玩家不再滿足於遠離障礙的安全路線，而是刻意「貼臉」極限起跳或延遲滑行，以主動刷取擦身能量。 | **`[假設]` 緊張刺激與冒險快感（Tension & Thrill）**：每次貼近障礙邊緣都能感受到「差一點就撞上」的腎上腺素飆升。 |
| **集滿手動開啟超頻**（短暫無敵 + 2 倍分數倍率） | 玩家會刻意扣住滿格能量，觀察前方障礙密度，選擇在「連續組合障」或「高速度階段」才啟動超頻，以最大化無敵保命效益與 2 倍得分。 | **`[假設]` 掌控感與爆發爽快感（Power & Mastery）**：從「被動閃避」轉為「主動碾壓障礙並衝高分數」的情緒釋放與策略成就感。 |
| **線性加速與階段組合制** 搭配 **安全緩衝帶** | 玩家在高壓高速段全力專注，進入緩衝帶時進行呼吸調整與心態重置，並準備迎接下一階段的加速挑戰。 | **`[假設]` 節奏張力（Pacing & Challenge）**：張弛有度的速度曲線，避免長時間神經緊繃導致的快速疲乏。 |
| **單局一擊死規則** 與 **本地 Top 3 最高分紀錄** | 玩家在死亡後因單局時間短（1～3 分鐘）且清楚死因，傾向立刻點擊重開（Quick Restart）挑戰刷新最高分或超越 `DEV` 基準分。 | **`[假設]` 自我挑戰與競爭欲（Challenge & Self-Competition）**：產生「剛才那波超頻再晚一秒開就能破紀錄」的強烈重玩動力。 |

---

### 2.3 體驗風險評估：挫折點與重玩動力分析

#### 可能造成挫折的機制（Frustration Risks）
1. **碰撞箱與視覺輪廓不一致（Unfair Hitbox）**：
  - 若致命碰撞箱大於角色／障礙物的實際視覺圖形，玩家在刻意執行「擦身閃避」時會感覺「明明沒碰到卻死掉」，直接摧毀擦身機制的信任感。
2. **連續組合障的無解間距（Impossible Patterns）**：
  - 在高速度階段（High Pace Tier）下，若隨機生成的「高空障接地面障」間距小於主角完成「滑行起身＋起跳」所需的物理幀數，會造成系統性的必死局，引發強烈挫折。
3. **超頻結束瞬間的突發碰撞（Post-Overdrive Sudden Death）**：
  - 超頻無敵時間結束的當下，若主角剛好位於障礙物重疊位置，瞬間解除無敵導致直接死亡，會讓玩家覺得獎勵機制反過來害死自己。

#### 增加重玩意願的機制（Replayability Drivers）
1. **「差一點就破紀錄」的貪分博弈（Risk-Reward Near-Miss）**：
  - 因為擦身能加快超頻充能，玩家每局都有動機嘗試比上一局更極限的閃避路線，使每次遊玩都帶有主動尋求高分的變化性，而非單純背板。
2. **超頻時機的微策略選擇（Tactical Activation）**：
  - 手動開啟超頻讓玩家在「保命救急」與「留到高密度區賺 2 倍分」之間做決策，死亡時容易歸因於「自己的時機判斷失誤」而非系統不公，進而產生「再試一局」的衝動。
3. **極短單局週期與即時重開（Low Friction Loop）**：
  - 單局 1～3 分鐘配合本地最高分與 `DEV` 標竿顯示，降低失敗成本，強化「再玩一分鐘就好」的循環黏著度。

---

### 2.4 可觀察指標與驗證方法（Observable Metrics & Verification）

| 驗證目標 | 可觀察指標 (Observable Metrics) | 驗證方法 (Verification Method) |
| :--- | :--- | :--- |
| **驗證 `[假設]` 擦身冒險行為是否成立** | • **單局平均擦身次數**（目標：$\ge 3$ 次／局）<br>• **非必要貼近閃避比例**（空間充足時仍選擇貼近障礙的比例） | 1. 在程式中紀錄每局 `NearMissCount` 並於結算 Log 輸出。<br>2. 觀察測試者前 3 局與第 5 局的起跳位置是否明顯更貼近障礙物。 |
| **驗證 `[假設]` 超頻策略性與爽快感** | • **能量集滿至開啟超頻的延遲秒數**（若皆為 0 秒即按，代表無策略保留空間；若平均延遲 $1 \sim 5$ 秒，代表玩家有在觀察時機）<br>• 測試者口頭回饋與表情反應 | 1. 紀錄 `OverdriveReadyTime` 與 `OverdriveTriggerTime` 的時間差。<br>2. 試玩後訪談（Think-Aloud）：詢問「你剛才為什麼選擇在那個時間點開超頻？」 |
| **排查「挫折點 1 & 2」：不公平判定與無解組合** | • **測試者抱怨「沒碰到卻死」的次數**（目標：$0$ 次）<br>• **同一障礙組合連續導致死亡的集中率** | 1. 開啟 Unity Gizmos 錄影測試過程，逐幀檢視死亡瞬間 Hitbox 與 Near-Miss Sensor 的重疊狀態。<br>2. 計算最高速階段下「滑行接跳躍」的最短物理距離，鎖定生成器最小間距下限。 |
| **排查「挫折點 3」：超頻結束暴斃** | • **超頻結束後 $0.5$ 秒內的死亡佔比**（目標：$< 5\%$） | 紀錄死亡時距離上次超頻結束的時間差 `TimeSinceOverdriveEnd`，若過高則需在規則層確認「超頻結束時推開／清除重疊障礙」之邊界處理。 |
| **驗證重玩意願與心流體驗** | • **單次試玩階段的平均重開次數**（目標：連續遊玩 $\ge 4$ 局）<br>• **死亡後點擊 Retry 的平均反應時間**（目標：$< 3$ 秒） | 記錄結算畫面出現到按下重開鍵的時間間隔，並統計每位測試者主動遊玩的總局數。 |

---

## 第三章：心流理論與難度曲線設計 (Flow Theory & Difficulty Curve)

> **聲明**：本章所有數值與公式參數均為**待驗證初始值（Unverified Initial Parameters）**，僅作為原型開發基準，不宣稱已證實能達成心流狀態，需透過後續實機測試調整。

### 3.1 心流通道理論應用（Flow Channel Mapping）

根據 Mihaly Csikszentmihalyi 的心流理論（Flow Theory），當「挑戰難度（Challenge）」與「玩家技巧（Skill）」維持動態平衡時，玩家最容易進入專注狀態：
- **低挑戰 × 高技巧 $\rightarrow$ 無聊（Boredom）**：若初始速度過慢或安全時間過長，老手在前 20 秒就會失去耐心。
- **高挑戰 × 低技巧 $\rightarrow$ 焦慮／挫折（Anxiety / Frustration）**：若速度上升過快或連續障礙間距小於人體反應與物理動作極限，玩家會因「無法反應」而放棄。
- **動態調節機制（Pacing & Recovery）**：本遊戲採「**基礎移動速度連續線性成長，障礙物組合複雜度與生成間隔權重隨階段切換**」之雙軌設計，並搭配第一章定義的**安全緩衝帶（Safe Buffer Zone）**調節瞬間挑戰峰值，讓玩家在「高專注閃避」與「短暫喘息」之間交替推進。

---

### 3.2 速度曲線與時間節點分析

採用指定之線性截斷公式：
$$v(t) = \min(\text{maxSpeed},\ \text{initialSpeed} + \text{acceleration} \times t)$$

代入初始參數：$\text{initialSpeed} = 5.0\ \text{units/s}$、$\text{acceleration} = 0.05\ \text{units/s}^2$、$\text{maxSpeed} = 10.0\ \text{units/s}$。速度將於 $t = 100\ \text{s}$（1 分 40 秒）達到上限，契合第一章設定之「單局 1～3 分鐘」節奏。

| 經過時間 $t$ | 當前速度 $v(t)$ | 單一障礙通過視野時間（假設螢幕寬 $18\ \text{units}$） | 障礙生成間隔 $I(t)$（待驗證初始值） | 障礙距離間距 $D(t) = v(t) \times I(t)$ | 挑戰階段與心流定位（假設） |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **$0\ \text{s}$** | $5.0\ \text{units/s}$ | $3.60\ \text{s}$ | $2.20\ \text{s}$ | $11.00\ \text{units}$ | **暖身期（Onboarding）**：建立操作節奏，測試擦身感應框手感。 |
| **$20\ \text{s}$** | $6.0\ \text{units/s}$ | $3.00\ \text{s}$ | $1.90\ \text{s}$ | $11.40\ \text{units}$ | **進入期（Engagement）**：開始混入高空懸掛障，要求跳躍與滑行切換。 |
| **$40\ \text{s}$** | $7.0\ \text{units/s}$ | $2.57\ \text{s}$ | $1.65\ \text{s}$ | $11.55\ \text{units}$ | **成長期（Flow Entry）**：引入「連續組合障」，玩家開始利用擦身刷能量。 |
| **$60\ \text{s}$** | $8.0\ \text{units/s}$ | $2.25\ \text{s}$ | $1.45\ \text{s}$ | $11.60\ \text{units}$ | **高專注期（Deep Focus）**：決策時間縮短，超頻開啟時機成為生存關鍵。 |
| **$80\ \text{s}$** | $9.0\ \text{units/s}$ | $2.00\ \text{s}$ | $1.30\ \text{s}$ | $11.70\ \text{units}$ | **高壓挑戰期（High Tension）**：接近速度上限，連續節奏考驗肌肉記憶。 |
| **$100\ \text{s}$ 及以後** | $10.0\ \text{units/s}$（上限） | $1.80\ \text{s}$ | $1.20\ \text{s}$（下限） | $12.00\ \text{units}$ | **極限考驗期（Mastery Peak）**：速度鎖定上限，僅靠組合變化與擦身博弈分出高下。 |

---

### 3.3 可玩性限制與「無解組合」防呆機制

為避免高速移動下隨機生成產生物理上無法閃避的死局，生成器（Spawner）必須強制執行以下三項限制：

1. **物理動作硬冷卻距離（Minimum Action Distance, $D_{\min}$）**：
  - 玩家完成一次完整「起跳 $\rightarrow$ 滯空 $\rightarrow$ 落地」或「滑行 $\rightarrow$ 站起」需要固定的物理時間 $T_{\text{action}}$（初始設為 $0.65\ \text{s}$），加上人類視覺反應時間 $T_{\text{react}}$（約 $0.25\ \text{s}$）。
  - 兩個連續障礙物邊緣之間的**最小安全空間距離**必須滿足：
     $$D_{\text{safe}}(v) = v(t) \times (T_{\text{action}} + T_{\text{react}}) + W_{\text{player}}$$
  - 在最高速 $v = 10\ \text{units/s}$ 下，若 $T_{\text{action}} + T_{\text{react}} = 0.90\ \text{s}$ 且玩家寬度 $W_{\text{player}} = 1.0\ \text{unit}$，則兩障礙物淨空距離**絕對不可小於 $10.0\ \text{units}$**。當隨機抽出的間隔時間換算距離小於 $D_{\text{safe}}(v)$ 時，系統自動將生成時間向後順延。
2. **互斥狀態組合禁制（State-Conflict Blacklist）**：
  - **禁止「高空懸掛障」緊接「地面矮障」且無緩衝**：當玩家處於滑行壓低碰撞箱狀態通過高空障時，無法在滑行中途直接起跳；若後方緊貼地面障，必死無疑。生成器規則強制：高空障後方若接地面障，兩者淨空距離至少需額外增加 $0.3\ \text{s} \times v(t)$ 的起身緩衝。
  - **禁止連續超過 3 個同類型高頻障礙**：防止單純重複按鍵導致的手指疲勞與節奏單調。
3. **強制安全緩衝帶（Safe Buffer Zone）觸發條件**：
  - 每當累計生成 $N$ 組障礙（初始設為 $8$ 組）或連續出現「連續組合障」後，系統強制插入一段時間長度為 $T_{\text{buffer}}$（初始設為 $2.5\ \text{s}$）的純平地無障礙區間，重置玩家操作節奏並提供觀察下一步的喘息空間。

---

### 3.4 難度與生成參數規格表（待驗證初始值）

> **架構統一說明**：本表所有參數統一併入第六章及第八章定義之 `GameRules`（ScriptableObject）集中管理，方便在不改動程式碼的情況下進行數值微調。

| 參數名稱 (Parameter Name) | 待驗證初始值 | 單位 | 建議調整範圍 | 測試與驗證方法 (Verification Method) |
| :--- | :--- | :--- | :--- | :--- |
| `initialSpeed` | `5.0` | `units/s` | `4.0 ~ 6.5` | 觀察前 15 秒測試者是否出現「覺得太慢想快轉」的反應，或首個障礙即失誤。 |
| `acceleration` | `0.05` | `units/s²` | `0.03 ~ 0.08` | 記錄測試者平均存活秒數；目標讓初次遊玩者可存活 $30 \sim 50\ \text{s}$，熟練者可達 $100\ \text{s}$ 以上。 |
| `maxSpeed` | `10.0` | `units/s` | `8.5 ~ 13.0` | 在 $t \ge 100\ \text{s}$ 區段測試人類反應極限，確認測試者是否仍能穩定辨識障礙類型。 |
| `baseSpawnInterval` | `2.20` | `s` | `1.80 ~ 2.60` | 檢查開局 $0 \sim 10\ \text{s}$ 畫面內同時存在的障礙數量是否維持在 $1 \sim 2$ 個。 |
| `minSpawnInterval` | `1.20` | `s` | `0.95 ~ 1.50` | 於最高速下進行自動化模擬（Bot 或無敵跑測），確認實際生成距離恒大於 $D_{\text{safe}}(10)$。 |
| `minSafeActionTime` | `0.90` | `s` | `0.75 ~ 1.15` | 錄製 Unity Gizmos 畫面，逐幀測量「滑行起身＋起跳越過矮障」的最短完成時間並加上 $0.2\ \text{s}$ 容錯。 |
| `bufferTriggerCount` | `8` | `個障礙組` | `6 ~ 12` | 訪談測試者在高難度段是否感到過度疲勞，觀察緩衝帶出現時是否出現放鬆呼吸行為。 |
| `safeBufferDuration` | `2.50` | `s` | `1.80 ~ 3.20` | 確認緩衝帶結束後的下一個障礙物在進入畫面時，玩家有至少 $1.5\ \text{s}$ 的視野預判時間。 |

---

## 第四章：自我決定理論（SDT）玩家動機分析 (Self-Determination Theory Analysis)

> **方法論聲明**：依據 Deci & Ryan 的自我決定理論（SDT），Autonomy（自主性）、Competence（勝任感）與 Relatedness（關聯性）屬於玩家內在的**主觀心理狀態**。本章所列之「可觀察行為指標」僅作為行為推論的間接參考（Proxy），**不可直接等同於心理需求的滿足程度**；心理需求滿足與否，必須搭配試玩後的自陳式問卷（Likert 5 點量表）進行交叉驗證。

### 4.1 三大核心心理需求拆解與設計對應

#### 一、 自主性（Autonomy）
- **心理需求定義**：玩家感受到行為是出於自我意志與主動選擇，而非被系統單向逼迫或牽著鼻子走。
- **對應遊戲功能**：
  1. **手動觸發超頻（Manual Overdrive Trigger）**：能量集滿後不強制自動發動，由玩家自主決定「立刻保命」或「扣牌留到高密度區衝 2 倍分」。
  2. **路線風險選擇（Safe vs. Near-Miss Pathing）**：面對同一障礙，玩家可選擇提早起跳求穩，或刻意壓秒貼近觸發擦身。
  3. **操作鍵位預設切換（Input Preset Toggle）**：在主選單提供 2 組固定按鍵配置切換（`Preset 1` 鍵盤雙手／單手與 `Preset 2` 鍵鼠混合），讓不同習慣的玩家選擇順手的操作方式。
- **預期玩家行為**：玩家會依當局局勢主動扣留超頻能量，並在低速與高速階段採取不同的閃避距離策略。
- **可觀察指標（間接行為參考，非直接心理量測）**：
  - `OverdriveHoldDuration`：能量滿格到實際按下觸發鍵的保留時間分布（若出現變異度而非全為 `0s`，顯示玩家有進行時機選擇）。
  - `NearMissRatio`：同一玩家在不同局數中的擦身嘗試頻率變化。
- **主觀心理驗證問卷題目（1～5 分李克特量表，1 = 非常不同意，5 = 非常同意）**：
  - Q1：「在遊玩過程中，我覺得我可以自己決定何時開啟超頻以及採取哪種閃避策略。」
  - Q2：「遊戲的操作方式讓我感覺順手且能照自己的節奏遊玩，而不是被迫應付系統。」
- **Unity 實作難度**：**極低（★☆☆☆☆）** — 核心手動觸發與雙路線已包含在既有邏輯中；2 組鍵位切換僅需在 `InputReader` 中切換 Input Action Control Scheme 並存入 `PlayerPrefs`。

---

#### 二、 勝任感（Competence）
- **心理需求定義**：玩家感受到自己有能力應對挑戰、技巧隨練習而進步，並獲得清晰且即時的正面能力回饋。
- **對應遊戲功能**：
  1. **擦身即時回饋（Near-Miss Audio/Visual Feedback）**：擦身瞬間觸發清脆音效、能量條跳動與微粒子特效，明確告知玩家「剛剛的極限操作成功了」。
  2. **超頻無敵碾壓回饋（Overdrive Impact Feedback）**：開啟超頻穿過障礙時，障礙物碎裂／彈飛並跳出 `2X` 視覺提示，放大技巧兌現的成就感。
  3. **結算關鍵數據與「破紀錄提示」（End-Game Stats & New Best Banner）**：結算面板除了顯示總分與最高分外，額外列出本局「擦身次數」與「存活時間」，打破紀錄時顯示 `NEW RECORD!` 標章。
- **預期玩家行為**：玩家在熟悉操作後，平均存活時間與單局擦身次數逐步提升，且在接近個人最高分時展現更高的專注度。
- **可觀察指標（間接行為參考，非直接心理量測）**：
  - `LearningCurveSlope`：單一玩家連續遊玩 $1 \sim 5$ 局的分數與存活時間成長趨勢。
  - `SessionRetryRate`：單局結束後在 $5$ 秒內點擊重新開始的比例。
- **主觀心理驗證問卷題目（1～5 分李克特量表）**：
  - Q3：「隨著遊玩次數增加，我能明顯感覺到自己對障礙物節奏與擦身判定的掌控度變好了。」
  - Q4：「當我成功完成擦身閃避或開啟超頻衝刺時，畫面與音效給了我很明確的成就感回饋。」
- **Unity 實作難度**：**低（★★☆☆☆）** — 擦身與超頻特效屬於基礎 `AudioSource` 與 `ParticleSystem` 觸發；結算面板統計數據僅需在 `GameSessionState` 累加 `int nearMissCount` 與 `float elapsedTime`，於 UI `TextMeshPro` 顯示即可。

---

#### 三、 關聯性（Relatedness）
- **心理需求定義**：玩家在遊玩過程中感受到與他人（其他玩家、開發者或社群）產生連結、歸屬感或良性競爭互動。
- **單人離線遊戲在關聯性上的結構性限制**：
  - 由於本專案嚴格界定為 **1 人 4 週、純單機離線 MVP（無線上排行榜、無帳號與多人連線）**，遊戲**無法提供真實的即時社交連結或全球玩家排名**。若強行加入聯網功能會直接導致開發超時；因此本專案在 Relatedness 維度屬於**先天弱項（Structural Limitation）**，設計目標僅為「在零網路成本下提供最低限度的擬社交／同機競爭氛圍」，不追求成為核心驅動力。
- **對應遊戲功能（嚴格遵守無聯網限制之本地設計）**：
  1. **同機本機排行榜 Top 3（Local Arcade Leaderboard）**（純本地 `PlayerPrefs`）：在結算畫面顯示本機前 3 名高分紀錄（允許輸入 3 個英文字母縮寫，如 `AAA`），方便同學或試玩現場輪流在同一台電腦／瀏覽器挑戰彼此紀錄。
  2. **開發者基準分數標竿（Developer Target Score）**（靜態常數）：在本地排行榜預設一筆「開發者紀錄（例如 `DEV - 1500 分`）」，讓單人遊玩時有一個具象的「擬人化挑戰對象」，而非對著冷冰冰的 `0` 分起步。
- **預期玩家行為**：在現場展示（如課程發表或朋友試玩）時，玩家會輪流操作同一台裝置嘗試超越前一位測試者或 `DEV` 的本地紀錄。
- **可觀察指標（間接行為參考，非直接心理量測）**：
  - `LocalRankChallengeCount`：試玩現場有多人輪流遊玩時，玩家主動詢問或嘗試超越上一位測試者分數的次數。
  - `DevScoreBeatRate`：單人測試者成功超越預設 `DEV` 基準分數的比例。
- **主觀心理驗證問卷題目（1～5 分李克特量表）**：
  - Q5：「看到本地排行榜上的分數標竿（如開發者紀錄或其他試玩者的分數），會讓我有想超越對方的動力。」
  - Q6：「如果把這款遊戲分享給朋友或同學輪流挑戰最高分，我覺得會很有趣。」
- **Unity 實作難度**：**低（★★☆☆☆）** — 完全不需要任何網路 API 或後端；只需在 `LocalLeaderboard` 維護一個長度為 3 的分數陣列（預設包含 `DEV` 基準分），用 `PlayerPrefs` 儲存 3 組字串與整數即可完成。

---

### 4.2 SDT 三維度總覽對照表

| SDT 維度 | 在本專案的定位 | 對應核心功能（均符合 4 週單人 MVP） | 間接行為指標（Proxy） | 主觀心理量測 | 實作難度 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Autonomy（自主性）** | **核心驅動之一** | • 手動開啟超頻時機選擇<br>• 穩健閃避 vs. 貼臉擦身路線選擇<br>• 2 組預設按鍵配置切換 | 超頻能量滿格後延遲開啟秒數、擦身嘗試頻率變化 | 問卷 Q1、Q2（自主決策感） | ★☆☆☆☆（極低） |
| **Competence（勝任感）** | **最核心驅動力** | • 擦身成功音效與粒子即時回饋<br>• 超頻無敵穿障與 2X 分數視覺強化<br>• 結算數據統計與 `NEW RECORD!` 標章 | 跨局存活時間與分數成長斜率、5 秒內重開率 | 問卷 Q3、Q4（掌控感與成就回饋） | ★★☆☆☆（低） |
| **Relatedness（關聯性）** | **受限維度（單機離線限制）** | • 同機本機 Top 3 街機式高分榜<br>• 內建 `DEV` 開發者基準目標分數 | 多人輪流試玩時的破紀錄嘗試次數、`DEV` 分數達成率 | 問卷 Q5、Q6（競爭連結與分享意願） | ★★☆☆☆（低） |

---

## 第五章：核心遊戲循環 (Core Game Loop)

### 5.1 核心遊戲循環流程圖（Mermaid `flowchart TD`）

此流程圖涵蓋「單局微循環（Frame-by-Frame / 躲避與超頻迴圈）」與「局間宏循環（`MainMenu` $\rightarrow$ `Ready` $\rightarrow$ `Playing` $\leftrightarrow$ `Paused` $\rightarrow$ `GameOver` $\rightarrow$ `Ready`／`MainMenu`）」，並明確標示終止出口與狀態防呆。

```mermaid
flowchart TD
    Start(["啟動遊戲 / 載入 MainMenu"]) --> LoadData["讀取本地 Top 3 紀錄與按鍵預設"]
    LoadData --> MenuWait{"MainMenu 主選單待機"}
    
    MenuWait -->|"切換按鍵預設"| ToggleInput["切換 Preset 1 / 2 並寫入 PlayerPrefs"]
    ToggleInput --> MenuWait
    MenuWait -->|"點擊退出遊戲 (Windows)"| ExitApp(["終止程式 / 關閉視窗"])
    MenuWait -->|"點擊開始遊戲 Start"| InitReady["進入 Ready 狀態：重置單局變數<br/>速度設為 initialSpeed / 能量與分數歸零 / 清空障礙池"]
    
    InitReady --> ReadyWait{"Ready 準備起跑待機"}
    ReadyWait -->|"按下空白鍵 Space (僅開始，不跳躍)"| GameLoop["Playing 單局即時更新迴圈<br/>依 v(t) 推進距離、生成障礙與緩衝帶、累加分數"]
    
    GameLoop --> PauseCheck{"是否按下 ESC?"}
    PauseCheck -->|"是"| PausedState["Paused 暫停態 (Time.timeScale = 0)"]
    PausedState -->|"按下 ESC 或點擊繼續"| GameLoop
    PausedState -->|"點擊返回主選單 Menu"| MenuWait
    
    PauseCheck -->|"否"| InputCheck{"偵測玩家動作輸入"}
    InputCheck -->|"跳躍鍵"| ActJump["執行跳躍動作"]
    InputCheck -->|"滑行鍵"| ActSlide["執行滑行 / 空中下墜"]
    InputCheck -->|"超頻鍵且能量 = 100%"| ActOverdrive["啟動超頻模式<br/>無敵狀態 + 2X 分數倍率 + 開始倒數"]
    InputCheck -->|"無有效輸入"| StateUpdate
    
    ActJump --> StateUpdate["更新主角物理狀態與超頻剩餘時間"]
    ActSlide --> StateUpdate
    ActOverdrive --> StateUpdate
    
    StateUpdate --> OverdriveEndCheck{"超頻時間是否剛歸零?"}
    OverdriveEndCheck -->|"是"| ClearOverlap["清除重疊區障礙物並恢復常態"]
    OverdriveEndCheck -->|"否"| CollisionCheck
    ClearOverlap --> CollisionCheck
    
    CollisionCheck{"碰撞與感應判定"}
    CollisionCheck -->|"無接觸"| GameLoop
    CollisionCheck -->|"通過擦身感應框且未撞擊"| NearMissGain["判定擦身成功<br/>擦身次數 +1 / 補充超頻能量至上限 100%"]
    NearMissGain --> GameLoop
    
    CollisionCheck -->|"接觸致命碰撞箱"| InvincibleCheck{"是否處於超頻無敵中?"}
    InvincibleCheck -->|"是"| SmashObstacle["無視傷害並擊碎障礙 / 維持 2X 計分"]
    SmashObstacle --> GameLoop
    
    InvincibleCheck -->|"否"| TriggerDeath["進入 GameOver：判定死亡 / 停止關卡推進與生成"]
    TriggerDeath --> CalcResult["結算本局總分、存活時間與擦身次數"]
    CalcResult --> RankCheck{"是否進入本地 Top 3?"}
    
    RankCheck -->|"是"| SaveRecord["顯示 NEW RECORD! / 寫入姓名縮寫並更新 PlayerPrefs"]
    RankCheck -->|"否"| ShowGameOver["顯示 Game Over 結算面板與 Top 3 排行榜"]
    SaveRecord --> ShowGameOver
    
    ShowGameOver --> EndChoice{"結算畫面玩家選擇"}
    EndChoice -->|"點擊再玩一局 Retry"| InitReady
    EndChoice -->|"點擊返回主選單 Menu"| MenuWait
```

---

## 第六章：遊戲規則與參數規格 (Game Rules & Parameter Specifications)

### 6.1 參數集中管理與資料隔離原則

1. **唯讀共享配置（`ScriptableObject GameRules`）**：
   - 所有平衡性與可調參數集中存放於 `Assets/_Project/Configs/DefaultGameRules.asset`（`GameRules` ScriptableObject 實例），供各系統於執行期唯讀讀取。
   - **每局狀態不可寫回共享 Asset**：單局動態數據（如當前速度 `currentSpeed`、經過時間 `elapsedTime`、累積分數 `score`、超頻能量 `overdriveEnergy`、超頻剩餘秒數 `overdriveTimer`、擦身次數 `nearMissCount`）必須獨立存放於執行期記憶體物件 `GameSessionState` 中；進入 `Ready` 狀態時由 `GameRules` 重新初始化，嚴禁在執行期修改或寫回 `DefaultGameRules.asset`。
2. **數值狀態標記說明**：
   - `[固定]`：核心玩法規格已鎖定之常數。
   - `[待測試]`：已有設計初始基準值，需透過實機試玩驗證手感與節奏。
   - `[TBD]`：尚待原型測試或實作階段確認細節之參數。

---

### 6.2 遊戲規則規格表（Game Rules Specification）

| Rule ID | 名稱 | 觸發條件 | 行為 | 限制 | 參數及單位 | 驗收標準 |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **`GR-01`** | **玩家定位與捲動移動** | 進入 `Ready` 或 `Playing` 狀態。 | 主角水平座標鎖定於左側基準點，僅在 Y 軸進行跳躍／落地／滑行位移；地面、障礙物與視差背景於 `Playing` 狀態依當前速度 $v(t)$ 向左（$-X$ 方向）捲動。 | 主角不可自行左右移動；`Ready`、`Paused`、`GameOver` 狀態下世界捲動速度必須為 `0`。 | • `playerAnchorX = -5.0` `units` `[待測試]` | 在 `Playing` 狀態持續跑動 $30\ \text{s}$，主角 X 座標始終維持於 `playerAnchorX`（誤差 $< 0.01\ \text{units}$），且障礙物以 $-v(t)$ 穩定左移。 |
| **`GR-02`** | **動態線性加速曲線** | 處於 `Playing` 狀態時每幀隨局內經過時間 $t$ 更新。 | 依公式 $v(t) = \min(\text{maxSpeed},\ \text{initialSpeed} + \text{acceleration} \times t)$ 計算當下捲動速度並存入 `GameSessionState`。 | 速度不得超過 `maxSpeed`；暫停（`Paused`）期間時間 $t$ 停止累計；重開進入 `Ready` 時必須重置回 `initialSpeed`。 | • `initialSpeed = 5.0` `units/s` `[待測試]`<br>• `acceleration = 0.05` `units/s²` `[待測試]`<br>• `maxSpeed = 10.0` `units/s` `[待測試]` | 在 $t = 0\ \text{s}$ 速度為 `5.0 units/s`，$t = 100\ \text{s}$ 達到 `10.0 units/s`，且 $t = 120\ \text{s}$ 時仍維持 `10.0 units/s` 不再上升。 |
| **`GR-03`** | **跳躍與可變重力** | 在 `Playing` 狀態下，玩家於接地或土狼時間（Coyote Time）內按下跳躍鍵；或於上升中途放開跳躍鍵。 | 給予主角向上初始速度起跳；若於上升階段提前放開跳躍鍵，則將上升速度乘以 `jumpCutMultiplier` 實現短跳；當垂直速度 $< 0$（下落階段）時套用較高重力倍率 `fallGravityMultiplier`。 | 不可空中二段跳；從 `Ready` 按下 `Space` 開始遊戲的當次按鍵**僅切換至 `Playing`，不得同時觸發跳躍**；滑行壓低狀態不可直接起跳，須先起身或解除滑行。 | • `jumpForce = 14.0` `units/s` `[待測試]`<br>• `jumpCutMultiplier = 0.5` `倍率` `[TBD]`<br>• `coyoteTime = 0.08` `s` `[TBD]`<br>• `gravityScale = 3.5` `倍率` `[待測試]`<br>• `fallGravityMultiplier = 1.4` `倍率` `[TBD]` | 輕點跳躍鍵與長按跳躍鍵可觀察到明顯跳躍高度差異；於 `Ready` 按 `Space` 開跑時主角保持貼地跑步不跳起。 |
| **`GR-04`** | **滑行與空中速降** | 在 `Playing` 狀態下按住或按下滑行鍵。 | **接地時**：切換為滑行姿勢並依 `slideColliderHeightRatio` 縮減主角碰撞體高度（底邊貼齊地面不浮空），放開按鍵且上方無阻擋時恢復站立高度。<br>**滯空時**：立即覆寫向下速度為 `-fastFallSpeed` 執行快速落地，落地後若仍按住滑行鍵則直接銜接滑行。 | 滑行狀態不可觸發跳躍；碰撞箱縮放僅影響物理高度，不可改變腳底接地基準線。 | • `fastFallSpeed = 20.0` `units/s` `[待測試]`<br>• `slideColliderHeightRatio = 0.5` `倍率` `[待測試]` | 滑行期間可無傷通過高空懸掛障下方且腳底貼地；空中按下滑行鍵時主角以更快速度垂直落下並即時進入滑行。 |
| **`GR-05`** | **障礙生成、防死局限制與安全緩衝帶** | 處於 `Playing` 狀態且生成計時器倒數歸零。 | 從物件池（`ObjectPooler`）抽取 `Obs_Low`、`Obs_High` 或 `Obs_Combo_A` 於螢幕右側外生成。<br>兩連續障礙邊緣淨空距離須滿足 $D_{\text{safe}}(v) = v(t) \times \text{minSafeActionTime} + W_{\text{player}}$（其中 $W_{\text{player}} = 1.0\ \text{unit}$）；累計生成達 `bufferTriggerCount` 組障礙或連續組合障後，強制插入長度為 `safeBufferDuration` 的無障礙平地緩衝帶。 | 生成間隔不可小於 `minSpawnInterval`；**禁止「高空懸掛障」緊接「地面矮障」且淨空不足**（須額外增加 $0.3\ \text{s} \times v(t)$ 起身緩衝）；**禁止連續超過 3 個同類型高頻障礙**。 | • `baseSpawnInterval = 2.20` `s` `[待測試]`<br>• `minSpawnInterval = 1.20` `s` `[待測試]`<br>• `minSafeActionTime = 0.90` `s` `[待測試]`<br>• `bufferTriggerCount = 8` `組` `[待測試]`<br>• `safeBufferDuration = 2.50` `s` `[待測試]`<br>• `W_player = 1.0` `unit`（結構基準） | 於最高速 `10.0 units/s` 連續跑測 3 分鐘，所有相鄰障礙淨空距離皆 $\ge 10.0\ \text{units}$，高障接矮障皆含額外 $3.0\ \text{units}$ 緩衝，且每 8 組後出現 `2.50 s` 無障礙區間。 |
| **`GR-06`** | **致命碰撞、擦身閃避與超頻無敵系統** | **致命碰撞**：主角 Hitbox 重疊障礙物本體。<br>**擦身**：主角進入障礙物外圍 `Near-Miss Sensor` 且未撞擊並完整離開。<br>**超頻**：能量達 `maxOverdriveEnergy` 時玩家按下觸發鍵。 | **常態碰撞**：立即觸發死亡並進入 `GameOver`。<br>**擦身成功**：`nearMissCount + 1`，超頻能量增加 `nearMissEnergyGain`（上限 `maxOverdriveEnergy`）。<br>**超頻啟動**：進入無敵狀態並開始 `overdriveDuration` 倒數；期間撞到障礙物視為擊碎／彈飛並維持計分。<br>**超頻結束**：倒數歸零瞬間清除主角半徑 `overdriveClearRadius` 內的重疊障礙物後恢復常態。 | 未達 `100%` 能量時按下超頻鍵無效；超頻期間不可再累積能量；同一個障礙物僅能觸發一次擦身判定，不可重複刷能量；超頻結束清除障礙不額外給分。 | • `nearMissEnergyGain = 25.0` `%` `[待測試]`<br>• `maxOverdriveEnergy = 100.0` `%` `[固定]`<br>• `overdriveDuration = 5.0` `s` `[待測試]`<br>• `overdriveClearRadius = 2.5` `units` `[TBD]` | 擦身 4 次後能量條達 `100%`；按下超頻鍵可無傷穿過障礙持續 `5.0 s`；超頻結束瞬間不會因重疊障礙立即暴斃。 |
| **`GR-07`** | **距離計分與 2X 超頻倍率** | 處於 `Playing` 狀態時每幀依移動距離 $\Delta d = v(t) \times \Delta t$ 累加。 | 依公式 $\Delta\text{Score} = \Delta d \times \text{baseScorePerUnit} \times M$ 累加分數；常態時倍率 $M = 1$，超頻模式期間 $M = \text{overdriveScoreMultiplier}$。 | 顯示分數取整數（無條件捨去或四捨五入顯示，內部以浮點精確累加）；`Paused` 與 `GameOver` 狀態停止計分。 | • `baseScorePerUnit = 10.0` `分/unit` `[待測試]`<br>• `overdriveScoreMultiplier = 2.0` `倍率` `[固定]` | 在 `v = 5.0 units/s` 常態下跑 `2.0 s`（移動 `10 units`）得分約 `100` 分；相同速度開啟超頻跑 `2.0 s` 得分約 `200` 分。 |
| **`GR-08`** | **暫停、平台退出與防誤觸重玩** | **暫停**：於 `Playing` 按下 `ESC`；於 `Paused` 按 `ESC` 或點擊繼續／主選單。<br>**重玩**：於 `GameOver` 點擊 Retry。<br>**退出**：於 `MainMenu` 點擊 Exit。 | **暫停**：切換至 `Paused` 並將 `Time.timeScale = 0`（`AudioListener` 或 BGM 依規格降音或暫停），恢復時還原 `Time.timeScale = 1`。<br>**重玩**：須經過 `restartInputDelay` 防誤觸延遲後才接受重新開始輸入，進入 `Ready` 並清空障礙池與重置 `GameSessionState`。<br>**退出**：僅 Windows 獨立執行檔顯示並可關閉程式，WebGL 平台自動隱藏退出按鈕。 | `MainMenu`、`Ready`、`GameOver` 狀態按下 `ESC` 不得觸發暫停；死亡後 `restartInputDelay` 秒內連續狂按按鍵不得瞬間重開跳過結算面板。 | • `restartInputDelay = 0.3` `s` `[TBD]` | `Paused` 期間 `Time.timeScale == 0` 且障礙與計時完全靜止；死亡瞬間連按空白鍵在 `0.3 s` 內不會誤觸重開；WebGL 建置下主選單無 Exit 按鈕。 |
| **`GR-09`** | **結算與本地 Top 3 最高分榜** | 進入 `GameOver` 狀態時觸發結算。 | 結算本局最終分數、存活時間與擦身次數；讀取本地 `PlayerPrefs` 內之 Top 3 排行榜（初始無紀錄時預載 `defaultDevName` 與 `defaultDevScore`）。若本局分數大於第 3 名或空缺名次，顯示 `NEW RECORD!` 標章並開放輸入 3 個英文字母縮寫寫入本地榜單。 | 純本機 `PlayerPrefs` 儲存，嚴禁任何網路 API 呼叫；姓名縮寫固定為 3 個英數大寫字元（未輸入預設 `AAA` 或待定）；排行榜嚴格保留前 3 名降冪排序。 | • `defaultDevName = "DEV"` `字串` `[固定]`<br>• `defaultDevScore = 1500` `分` `[待測試]` | 全新安裝首度死亡（分數 `< 1500`）時榜單顯示 `DEV - 1500`；得分 `1600` 時顯示 `NEW RECORD!`，輸入縮寫重開遊戲後仍於本機 Top 3 保留該紀錄。 |

---

### 6.3 `GameRules`（ScriptableObject）欄位結構總覽（非完整執行程式）

> 本結構已對應並同步於 `Assets/_Project/Scripts/Core/GameRules.cs` 與 `Assets/_Project/Configs/DefaultGameRules.asset`：

```text
GameRules (ScriptableObject - 唯讀配置資產)
├── [1. 速度與加速曲線 (GR-01, GR-02)]
│   ├── playerAnchorX : float = -5.0         (units, [待測試])
│   ├── initialSpeed  : float = 5.0          (units/s, [待測試])
│   ├── acceleration  : float = 0.05         (units/s², [待測試])
│   └── maxSpeed      : float = 10.0         (units/s, [待測試])
├── [2. 跳躍、重力與滑行手感 (GR-03, GR-04)]
│   ├── jumpForce                : float = 14.0  (units/s, [待測試])
│   ├── jumpCutMultiplier        : float = 0.5   (倍率, [TBD])
│   ├── coyoteTime               : float = 0.08  (s, [TBD])
│   ├── gravityScale             : float = 3.5   (倍率, [待測試])
│   ├── fallGravityMultiplier    : float = 1.4   (倍率, [TBD])
│   ├── fastFallSpeed            : float = 20.0  (units/s, [待測試])
│   └── slideColliderHeightRatio : float = 0.5   (倍率, [待測試])
├── [3. 障礙生成與安全緩衝帶 (GR-05)]
│   ├── baseSpawnInterval  : float = 2.20    (s, [待測試])
│   ├── minSpawnInterval   : float = 1.20    (s, [待測試])
│   ├── minSafeActionTime  : float = 0.90    (s, [待測試])
│   ├── bufferTriggerCount : int   = 8       (組, [待測試])
│   └── safeBufferDuration : float = 2.50    (s, [待測試])
├── [4. 擦身與超頻無敵系統 (GR-06)]
│   ├── nearMissEnergyGain   : float = 25.0  (%, [待測試])
│   ├── maxOverdriveEnergy   : float = 100.0 (%, [固定])
│   ├── overdriveDuration    : float = 5.0   (s, [待測試])
│   └── overdriveClearRadius : float = 2.5   (units, [TBD])
└── [5. 計分、重開與本地榜單 (GR-07, GR-08, GR-09)]
    ├── baseScorePerUnit         : float  = 10.0  (分/unit, [待測試])
    ├── overdriveScoreMultiplier : float  = 2.0   (倍率, [固定])
    ├── restartInputDelay        : float  = 0.3   (s, [TBD])
    ├── defaultDevName           : string = "DEV" (字串, [固定])
    └── defaultDevScore          : int    = 1500  (分, [待測試])
```

---

## 第七章：遊戲狀態機規格 (Game State Machine Specification)

### 7.1 狀態機圖（Mermaid `stateDiagram-v2`）

> 本圖對應專案文件 `Assets/Docs/遊戲狀態機規格.mmd` 與 `Assets/_Project/Scripts/Core/GameState.cs`。

```mermaid
stateDiagram-v2
    [*] --> MainMenu : 啟動遊戲 / 載入完成

    state MainMenu {
        [*] --> MenuIdle
        MenuIdle --> MenuIdle : 切換按鍵預設 (Preset 1/2)
    }

    MainMenu --> Ready : 點擊 [開始遊戲 Start]
    MainMenu --> [*] : 點擊 [退出遊戲 Exit] (僅 Windows)

    Ready --> Playing : 按下 [空白鍵 Space] (僅開始遊戲，不觸發跳躍)

    Playing --> Paused : 按下 [ESC]
    Playing --> GameOver : 致命碰撞 (非超頻無敵狀態)

    Paused --> Playing : 按下 [ESC] 或點擊 [繼續 Resume]
    Paused --> MainMenu : 點擊 [返回主選單 Menu]

    GameOver --> Ready : 點擊 [再玩一局 Retry] (過 restartInputDelay 後)
    GameOver --> MainMenu : 點擊 [返回主選單 Menu]
```

---

### 7.2 各狀態詳細規格定義（進入／離開／操作／功能啟停）

| 狀態 (`GameState`) | 進入條件與初始化 (`OnEnter`) | 允許操作 (`Allowed Inputs`) | 執行中的功能 (`Active`) | 停止的功能 (`Stopped`) | 離開條件、清理動作 (`OnExit`) 與轉移目標 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **`MainMenu`** | • 程式啟動載入完成，或從 `Paused` / `GameOver` 點擊返回主選單。<br>• 確保 `Time.timeScale = 1`、回收場上所有障礙物、顯示 `Panel_MainMenu`、載入本地 Top 3 榜單與按鍵 Preset。 | • 點擊 `[Start]` 按鈕<br>• 切換按鍵預設（Preset 1 / Preset 2）<br>• 點擊 `[Exit]` 按鈕（**僅 Windows**，WebGL 隱藏，依 `GR-08`） | • `MainMenuUI` 與本地排行榜顯示<br>• 按鍵 Preset 寫入 `PlayerPrefs`<br>• 選單待機 BGM／視差背景靜態或慢速展示（`TBD`） | • 局內計時 `elapsedTime`<br>• 玩家操作與角色物理判定<br>• 障礙生成（`ObstacleSpawner`）<br>• 分數累加與超頻倒數 | • **點擊 Start** $\rightarrow$ `Ready`<br>• **點擊 Exit（Windows）** $\rightarrow$ 結束程式<br>• 離開時隱藏 `Panel_MainMenu`。 |
| **`Ready`** | • 從 `MainMenu` 點擊 Start，或從 `GameOver` 點擊 Retry。<br>• 重置 `GameSessionState`（`elapsedTime = 0`、`score = 0`、`nearMissCount = 0`、`overdriveEnergy = 0`、`overdriveTimer = 0`、`currentSpeed = initialSpeed`）。<br>• 清空並回收物件池內殘留障礙物、主角重設至 `(playerAnchorX, 地面基準)`、顯示 `Panel_Ready`。 | • **僅接受 `[Space]` 開始遊戲**（該次按鍵事件必須消費掉，**不得傳遞給跳躍輸入**，依 `GR-03`）。 | • `ReadyUI` 操作按鍵圖示與閃爍提示<br>• 主角待機／原地跑步動畫（`Time.timeScale = 1`） | • `elapsedTime` 計時推進<br>• 世界捲動（速度為 `0`）<br>• 跳躍／滑行／超頻輸入與 `ESC` 暫停<br>• 障礙生成（`ObstacleSpawner`）與計分 | • **按下 Space** $\rightarrow$ `Playing`<br>• 離開時隱藏 `Panel_Ready`，開啟局內輸入與生成計時。 |
| **`Playing`** | • 從 `Ready` 按下 `Space`，或從 `Paused` 按 `ESC` / 點擊 Resume。<br>• 確保 `Time.timeScale = 1`、顯示 `Panel_HUD`、啟用局內操作（Jump / Slide / Overdrive / Pause）。 | • 跳躍鍵（依 Preset：`W / Up / Space` 或 `左鍵 / Space`）<br>• 滑行／空中速降鍵（`S / Down` 或 `右鍵`）<br>• 超頻鍵（`Shift / E`，能量 `100%` 時有效）<br>• `ESC`（暫停） | • **時間**：`elapsedTime` 累計與超頻倒數<br>• **速度與捲動**：依 `GR-02` 推進 $v(t)$<br>• **物理**：主角重力、跳躍、滑行碰撞縮放與致命／擦身感應<br>• **生成**：`ObstacleSpawner` 與安全緩衝帶（`GR-05`）<br>• **計分**：距離與 `2X` 倍率累加（`GR-07`） | • 選單／結算面板互動<br>• 按鍵預設切換 | • **按下 ESC** $\rightarrow$ `Paused`<br>• **非超頻狀態下發生致命碰撞** $\rightarrow$ `GameOver`<br>• 離開時關閉 `Playing` 專用操作監聽（或由狀態鎖定）。 |
| **`Paused`** | • 於 `Playing` 狀態按下 `ESC`。<br>• 鎖定 `Time.timeScale = 0`、顯示 `Panel_Paused`、降低或暫停 BGM 音量（細節 `TBD`）。 | • 按下 `ESC` 或點擊 `[繼續 Resume]`<br>• 點擊 `[返回主選單 Menu]` | • `PausedUI` 面板與按鈕互動（使用 `unscaledTime` 或 UI 輸入模組） | • **時間**：`Time.timeScale = 0`，`elapsedTime` 與超頻倒數完全凍結<br>• **物理**：所有 `FixedUpdate` 與剛體運動暫停<br>• **生成與捲動**：完全靜止<br>• **計分**：完全停止 | • **按下 ESC 或點擊 Resume** $\rightarrow$ 還原 `Time.timeScale = 1`、隱藏 `Panel_Paused` $\rightarrow$ `Playing`<br>• **點擊 Menu** $\rightarrow$ **必須先還原 `Time.timeScale = 1`**、回收場上障礙物、隱藏 `Panel_Paused` 與 `Panel_HUD` $\rightarrow$ `MainMenu`。 |
| **`GameOver`** | • 於 `Playing` 發生非超頻致命碰撞。<br>• 確保 `Time.timeScale = 1`（供結算動畫與防誤觸計時運作）、停止世界捲動與生成、執行 `GR-09` 結算（比對本地 Top 3，若上榜顯示 `NEW RECORD!`）、啟動 `restartInputDelay` 計時、顯示 `Panel_GameOver`。 | • `restartInputDelay`（`0.3 s [TBD]`）期間**忽略所有重玩／快捷鍵輸入**。<br>• 延遲結束後：輸入 3 字元姓名縮寫（若上榜）、點擊 `[再玩一局 Retry]`、點擊 `[返回主選單 Menu]`。 | • `GameOverUI` 與 `LocalLeaderboard` 讀寫（`PlayerPrefs`）<br>• 死亡動畫／撞擊 SFX 與結算面板顯示<br>• `restartInputDelay` 倒數計時 | • `elapsedTime` 累計與速度曲線推進<br>• 世界捲動與 `ObstacleSpawner` 生成<br>• 主角跳躍／滑行／超頻輸入與 `ESC` 暫停<br>• 分數繼續累加（鎖定最終結算分） | • **點擊 Retry（過 `restartInputDelay` 後）** $\rightarrow$ 隱藏 `Panel_GameOver`、觸發完整重開重置 $\rightarrow$ `Ready`<br>• **點擊 Menu** $\rightarrow$ 隱藏 `Panel_GameOver`、回收障礙物 $\rightarrow$ `MainMenu`。 |

---

### 7.3 狀態轉移表（State Transition Table）

| 來源狀態 (`From`) | 觸發事件 (`Trigger / Input`) | 防呆與前置條件 (`Guard Condition`) | 執行動作 (`Action`) | 目標狀態 (`To`) |
| :--- | :--- | :--- | :--- | :--- |
| `[*]`（啟動） | 場景載入完成 | 無 | 讀取本地 `PlayerPrefs`（Top 3 與鍵位 Preset）、初始化 UI 與物件池 | `MainMenu` |
| `MainMenu` | 切換按鍵預設 | 處於 `MainMenu` | 切換 Preset 1 / Preset 2 並儲存至 `PlayerPrefs` | `MainMenu` |
| `MainMenu` | 點擊 `[Start]` | 處於 `MainMenu` | 重置 `GameSessionState`、清空障礙池、主角定位於 `playerAnchorX` | `Ready` |
| `MainMenu` | 點擊 `[Exit]` | 僅 Windows 平台（`#if !UNITY_WEBGL`） | 呼叫 `Application.Quit()` | `[*]`（結束） |
| `Ready` | 按下 `[Space]` | 處於 `Ready` | **消費該次空白鍵事件（不觸發跳躍）**、顯示 HUD、啟動計時與生成 | `Playing` |
| `Playing` | 按下 `[ESC]` | 處於 `Playing` | 設定 `Time.timeScale = 0`、顯示 `Panel_Paused` | `Paused` |
| `Playing` | 致命碰撞 | 處於 `Playing` 且 `isOverdriveActive == false` | 停止捲動、生成與計分；執行死亡特效與 Top 3 結算；啟動 `restartInputDelay` | `GameOver` |
| `Paused` | 按下 `[ESC]` 或點擊 `[Resume]` | 處於 `Paused` | 隱藏 `Panel_Paused`、還原 `Time.timeScale = 1` | `Playing` |
| `Paused` | 點擊 `[Menu]` | 處於 `Paused` | **還原 `Time.timeScale = 1`**、回收障礙物、隱藏 `Panel_Paused` 與 `Panel_HUD` | `MainMenu` |
| `GameOver` | 點擊 `[Retry]` | 處於 `GameOver` 且已過 `restartInputDelay` | 儲存榜單（若有新紀錄）、重置 `GameSessionState`、清空障礙池、主角復位 | `Ready` |
| `GameOver` | 點擊 `[Menu]` | 處於 `GameOver` | 儲存榜單（若有新紀錄）、回收障礙物、隱藏 `Panel_GameOver` | `MainMenu` |

---

### 7.4 關鍵系統狀態核對表（時間、物理、生成、計分與重玩）

| 核對項目 | `MainMenu` | `Ready` | `Playing` | `Paused` | `GameOver` |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **時間 (`Time.timeScale`)** | `1.0` | `1.0` | `1.0` | **`0.0`**（離態必還原為 `1.0`） | `1.0` |
| **局內經過時間 (`elapsedTime`)** | 不適用 / `0` | 鎖定 `0` | **持續累計**（驅動 $v(t)$） | **凍結不累計** | **停止累計**（保留存活秒數供結算顯示） |
| **物理與操作 (`Player` / `Input`)** | 停用角色物理與局內操作 | 貼地待機，**`Space` 僅開始、不跳躍** | **完整啟用**（跳躍、滑行、碰撞、擦身、超頻） | **完全凍結**（`FixedUpdate` 停止） | 停止移動與碰撞判定（播放死亡動畫／靜止） |
| **生成與捲動 (`Spawner` / `Mover`)** | 停止生成，障礙池清空 | 停止生成，世界速度 `0` | **依 `GR-05` 生成與捲動** | **完全靜止** | **立即停止生成與捲動** |
| **計分 (`Score` / `2X`)** | `0`（僅顯示 Top 3） | 鎖定 `0` | **依距離與超頻倍率即時累加** | **停止計分** | **鎖定最終分數**並比對 Top 3 |
| **重玩重置 (`Retry` $\rightarrow$ `Ready`)** | — | 接收全部初始狀態 | — | 回主選單須先清空池與還原 `timeScale` | 須過 `restartInputDelay` (`0.3s [TBD]`) 才可觸發；回 `Ready` 時重置速度、能量、分數、擦身數與障礙池（**不寫回 `GameRules` asset**） |

---

## 第八章：Unity 6 系統技術架構設計 (Unity 6 Technical Architecture)

### 8.1 輸入系統與套件規範（Input & Package Policy）

- **唯一輸入方案**：採用 Unity 官方 **Input System**（`com.unity.inputsystem`），透過 `Assets/_Project/Input/GameControls.inputactions` 統一管理動作映射（`Jump`、`Slide`、`Overdrive`、`Pause`、`StartGame`）與兩組 Control Schemes（`Preset1` / `Preset2`）。
- **禁止混用**：所有腳本嚴禁呼叫舊版 `Input.GetKey` / `Input.GetMouseButton`；UI `EventSystem` 僅使用 `InputSystemUIInputModule`。
- **套件精簡原則**：僅使用 Unity 6 2D 核心內建模組（UGUI、TextMeshPro、Input System、2D Physics / Sprite / Animation），不引入額外第三方商業或未核准套件，以確保 1 人 4 週開發可控且 WebGL 打包維持輕量（$\le 30\ \text{MB}$）。

---

### 8.2 `Assets/` 資料夾結構規劃

> 設計原則：將所有專案自製資源集中於 `Assets/_Project/`，與後續可能匯入的免費素材包完全隔離；設計文件統一置於 `Assets/Docs/`。

```text
Assets/
├── _Project/                     # 專案專屬根目錄
│   ├── Art/                      # 2D 精靈圖、圖集與背景素材
│   │   ├── Characters/           # 主角 Sprite Sheet（跑、跳、滑、死）
│   │   ├── Obstacles/            # 障礙物精靈圖（地面矮障、高空懸掛障）
│   │   └── Environments/         # 地面區塊與多層視差背景圖
│   ├── Audio/                    # 音效與配樂
│   │   ├── BGM/                  # 背景音樂
│   │   └── SFX/                  # 跳躍、滑行、擦身、超頻、撞擊音效
│   ├── Animations/               # Animator Controller 與 Animation Clips
│   │   └── Player/               # Player_AC.controller 及各狀態動畫片段
│   ├── Configs/                  # ScriptableObject 配置資產
│   │   └── DefaultGameRules.asset# 唯一唯讀規則配置（GameRules 實例）
│   ├── Input/                    # 新版 Input System 設定檔
│   │   └── GameControls.inputactions
│   ├── Prefabs/                  # 可重複生成與核心預製件
│   │   ├── Player.prefab
│   │   ├── GroundChunk.prefab
│   │   └── Obstacles/
│   │       ├── Obs_Low.prefab        # 地面矮障
│   │       ├── Obs_High.prefab       # 高空懸掛障
│   │       └── Obs_Combo_A.prefab    # 連續組合障（預設組合預製件）
│   ├── Scenes/                   # 遊戲場景
│   │   └── MainScene.unity       # 唯一核心遊戲場景
│   └── Scripts/                  # C# 腳本（依職責分資料夾）
│       ├── Core/                 # GameManager, GameState, GameRules, GameSessionState
│       ├── Input/                # InputReader
│       ├── Player/               # PlayerController, PlayerCollision
│       ├── Level/                # ObstacleSpawner, ObstacleMover, ObjectPooler, ParallaxScroller
│       ├── Audio/                # AudioManager
│       └── UI/                   # UIManager, MainMenuUI, ReadyUI, HudUI, PausedUI, GameOverUI, LocalLeaderboard
└── Docs/                         # 設計文件（GDD_draft.md、遊戲狀態機規格.mmd、無循環依賴實作順序.mmd）
```

---

### 8.3 Scene 清單與用途

| 場景名稱 | 路徑 | 用途與架構理由 |
| :--- | :--- | :--- |
| **`MainScene`** | `Assets/_Project/Scenes/MainScene.unity` | **唯一核心場景**。透過 `MainCanvas` 內五大 UI Panel 的顯示／隱藏配合 `GameState` 狀態機切換 `MainMenu` $\rightarrow$ `Ready` $\rightarrow$ `Playing` $\leftrightarrow$ `Paused` $\rightarrow$ `GameOver`，免除跨場景載入延遲與物件重綁問題，最利於 WebGL 快速重開與初學者單場景除錯。 |

---

### 8.4 `MainScene` GameObject Hierarchy 結構

```text
MainScene
├── --- MANAGERS ---
│   ├── GameManager               # [GameManager] 核心狀態機與局內狀態協調者
│   ├── InputReader               # [InputReader] 封裝 Input System 輸入事件與鍵位預設切換
│   ├── ObjectPooler              # [ObjectPooler] 管理 3 類障礙物與地面區塊物件池
│   └── AudioManager              # [AudioManager] 管理 BGM 與 SFX 播放
├── --- CAMERAS & LIGHTS ---
│   └── Main Camera               # 正交攝影機 (Orthographic Size = 5, 畫面寬度約 17.8~18 units)
├── --- WORLD ---
│   ├── Player                    # 主角實體（掛載 Rigidbody2D、BoxCollider2D、Animator）
│   ├── GroundSystem              # 地面碰撞基準線與無限捲動地板容器
│   ├── ParallaxBackground        # 多層視差背景容器（遠景、中景、近景）
│   └── ObstacleSpawner           # [ObstacleSpawner] 依 GR-05 規則生成障礙與安全緩衝帶
└── --- UI ---
    ├── EventSystem               # 掛載 EventSystem + InputSystemUIInputModule（新版 Input System 專用）
    └── MainCanvas                # Screen Space - Overlay (CanvasScaler: 1920x1080)
        ├── Panel_MainMenu        # 主選單面板（開始按鈕、鍵位 Preset 切換、Top 3 榜單、Windows 退出鈕）
        ├── Panel_Ready           # 準備起跑面板（操作按鍵圖示、「按 SPACE 起跑」閃爍提示）
        ├── Panel_HUD             # 遊玩中抬頭顯示（即時分數、超頻能量條、2X 倍率標示）
        ├── Panel_Paused          # 暫停面板（繼續按鈕、返回主選單按鈕、按鍵說明）
        └── Panel_GameOver        # 結算面板（本局分數、存活時間、擦身次數、NEW RECORD!、3字元輸入、Top 3 榜單、重玩/主選單鈕）
```

---

### 8.5 Prefab 規格清單

| Prefab 名稱 | 路徑 | 組成結構與元件配置 | 用途 |
| :--- | :--- | :--- | :--- |
| **`Player.prefab`** | `Prefabs/Player.prefab` | 根物件：`SpriteRenderer`、`Rigidbody2D`、`BoxCollider2D`、`Animator`、`PlayerController`、`PlayerCollision`；子物件可選 `GroundCheck`（腳底射線／重疊點） | 主角可重用預製件，位置錨定於 `playerAnchorX`。 |
| **`GroundChunk.prefab`** | `Prefabs/GroundChunk.prefab` | `SpriteRenderer`、`BoxCollider2D`（地面碰撞或僅視覺循環區塊，視 `GroundSystem` 碰撞線策略）與捲動位移元件 | 無限捲動地板區塊，由 `ObjectPooler` 循環回收。 |
| **`Obs_Low.prefab`** | `Prefabs/Obstacles/Obs_Low.prefab` | **根物件**：`SpriteRenderer`、`BoxCollider2D`（`IsTrigger = true`，Layer `Obstacle`）、`ObstacleMover`<br>**子物件 `NearMissSensor`**：`BoxCollider2D`（`IsTrigger = true`，Layer `NearMiss`，略大於本體外圍） | 地面矮障（需跳躍閃避或擦身）。 |
| **`Obs_High.prefab`** | `Prefabs/Obstacles/Obs_High.prefab` | 結構同 `Obs_Low.prefab`，懸掛於站立身高可碰撞、滑行身高可通過之高度 | 高空懸掛障（需滑行通過或擦身）。 |
| **`Obs_Combo_A.prefab`** | `Prefabs/Obstacles/Obs_Combo_A.prefab` | **根物件**：`ObstacleMover`（統一移動與整體回池管理）<br>**子物件**：依 `GR-05` 預設安全淨空距離排列之多個矮障／高障節點與各自 `NearMissSensor` | 連續組合障，避免單體隨機拼接產生無解間距。 |

---

### 8.6 C# Script 職責與腳本依賴關係

#### 1. 腳本職責總表（共 19 支，依資料夾分類）

| 資料夾 | 腳本名稱 | 單一職責說明 |
| :--- | :--- | :--- |
| **`Core/`** | `GameState.cs` | 定義 `MainMenu`、`Ready`、`Playing`、`Paused`、`GameOver` 五大狀態列舉。 |
| **`Core/`** | `GameRules.cs` | 唯讀 `ScriptableObject` 配置類別，集中管理第 6 章所有規則參數（`GR-01`～`GR-09`）。 |
| **`Core/`** | `GameSessionState.cs` | 單局執行期記憶體資料容器（`elapsedTime`、`currentSpeed`、`score`、`overdriveEnergy`、`overdriveTimer`、`isOverdriveActive`、`nearMissCount`），不寫回 `GameRules` asset。 |
| **`Core/`** | `GameManager.cs` | 核心狀態機控制器：管理五大狀態切換、驅動 $v(t)$ 與計分、超頻倒數與結束清障觸發、對外發布狀態與數值更新事件。 |
| **`Input/`** | `InputReader.cs` | 封裝 `GameControls.inputactions`，管理 Preset 1/2 切換（`PlayerPrefs`），依當前 `GameState` 過濾並發布 `OnStartPressed`、`OnJumpPressed`、`OnJumpReleased`、`OnSlideChanged`、`OnOverdrivePressed`、`OnPausePressed`。 |
| **`Player/`** | `PlayerController.cs` | 鎖定 `playerAnchorX`、執行接地偵測（含 `coyoteTime`）、跳躍／可變跳高、滑行碰撞箱縮放與空中速降、同步 `Animator` 狀態參數。 |
| **`Player/`** | `PlayerCollision.cs` | 偵測 `Obstacle` 與 `NearMiss` 觸發事件：常態撞障回報死亡；超頻期間撞障觸發擊碎視覺與音效；離開感應框且未碰撞時回報擦身成功（同一障礙不重複計次）；超頻結束時執行 `overdriveClearRadius` 清除重疊障礙。 |
| **`Level/`** | `ObjectPooler.cs` | 預生成與回收 `Obs_Low`、`Obs_High`、`Obs_Combo_A` 及 `GroundChunk`，提供 `Spawn`、`Despawn` 與 `RecycleAllObstacles`。 |
| **`Level/`** | `ObstacleSpawner.cs` | 僅於 `Playing` 狀態運作；依 `GR-05` 計算生成間隔、檢查 $D_{\text{safe}}(v)$ 與高接矮額外緩衝、禁止連 3 同類、每 `bufferTriggerCount` 組插入 `safeBufferDuration` 緩衝帶。 |
| **`Level/`** | `ObstacleMover.cs` | 掛載於障礙物／地板區塊；向 `GameManager` 讀取目前 $v(t)$ 向左位移，超出螢幕左側邊界自動呼叫 `ObjectPooler` 回收。 |
| **`Level/`** | `ParallaxScroller.cs` | 依層級倍率（遠景最慢、近景最快）與目前 $v(t)$ 捲動 `ParallaxBackground` 多層背景。 |
| **`Audio/`** | `AudioManager.cs` | 訂閱狀態與動作事件，負責播放 BGM 與跳躍、滑行、擦身、超頻啟動、撞擊死亡等 SFX。 |
| **`UI/`** | `LocalLeaderboard.cs` | 純本機 `PlayerPrefs` 排行榜資料存取類別（維護前 3 名、預載 `DEV - 1500`、判斷是否上榜與寫入 3 字元縮寫）。 |
| **`UI/`** | `UIManager.cs` | 訂閱 `GameManager.OnStateChanged`，集中切換五大 UI Panel 的顯示與隱藏。 |
| **`UI/`** | `MainMenuUI.cs` | 控制 `Panel_MainMenu`（Start 按鈕、Preset 切換顯示、Top 3 榜單顯示、WebGL 下隱藏 Exit 按鈕）。 |
| **`UI/`** | `ReadyUI.cs` | 控制 `Panel_Ready`（鍵位圖示與「按 SPACE 起跑」閃爍提示）。 |
| **`UI/`** | `HudUI.cs` | 控制 `Panel_HUD`（即時分數、超頻能量條百分比與滿格提示、`2X` 倍率與倒數顯示）。 |
| **`UI/`** | `PausedUI.cs` | 控制 `Panel_Paused`（繼續 Resume 與返回主選單 Menu 按鈕事件）。 |
| **`UI/`** | `GameOverUI.cs` | 控制 `Panel_GameOver`（結算分數／存活時間／擦身數、`NEW RECORD!` 標章、3 字元輸入框、Top 3 榜單、過 `restartInputDelay` 後啟用 Retry 與 Menu 按鈕）。 |

#### 2. 腳本依賴圖（單向無循環依賴）

```text
[GameRules (SO)] + [GameSessionState] (底層資料，零依賴)
         ▲
         │ 讀取參數 / 更新狀態
[InputReader] ──(事件)──▶ [GameManager] ◀──(碰撞/擦身回報)── [PlayerCollision]
                              │
         ┌────────────────────┼────────────────────┬────────────────────┐
         ▼                    ▼                    ▼                    ▼
 [PlayerController]  [ObstacleSpawner /   [UIManager &         [AudioManager]
                      Mover / Scroller]    各 Panel UI]
                              │                    │
                              ▼                    ▼
                       [ObjectPooler]      [LocalLeaderboard]
```

- **無循環依賴原則**：`UI`、`Audio`、`Level`、`Player` 不相互直接持有參考；跨模組通訊一律透過 `GameManager` 狀態與 C# `event` 轉發，避免出現「`Player` 呼叫 `UI` 又被 `UI` 反呼叫」的網狀依賴。

---

### 8.7 `ScriptableObject` 欄位參考

- 唯一配置資產：`Assets/_Project/Configs/DefaultGameRules.asset`（對應 `GameRules.cs`）。
- 完整 25 個欄位名稱、型別、預設值與單位已定義於 **第六章 `6.3` 節**，此處直接沿用，不重複複製以免產生雙重維護衝突。

---

### 8.8 `Rigidbody2D` / `Collider2D` / `Animator` 設定規格

| 物件 | 元件 | 關鍵設定 | 設計說明 |
| :--- | :--- | :--- | :--- |
| **`Player`** | `Rigidbody2D` | `Body Type = Dynamic`、`Gravity Scale = 3.5`（啟動時由 `GameRules` 同步）、`Collision Detection = Continuous`、`Constraints = Freeze Rotation Z` | 連續碰撞偵測避免高速下落穿透地面；鎖定 Z 軸旋轉防止角色翻倒。 |
| **`Player`** | `BoxCollider2D` | `IsTrigger = false`；站立尺寸基準寬 `1.0`；滑行時 `size.y *= slideColliderHeightRatio`，同步向下調整 `offset.y` | **底邊鎖定對齊腳底**：縮小高度時不可讓角色懸空或穿入地板。 |
| **`Player`** | `Animator` | Controller：`Player_AC.controller`；參數：`IsGrounded (bool)`、`IsSliding (bool)`、`IsOverdrive (bool)`、`Die (trigger)` | 對應 4 組基本狀態動畫：Run、Jump、Slide、Dead。 |
| **`GroundSystem`** | `BoxCollider2D` | `IsTrigger = false`（靜態地面碰撞線，建議掛於 `GroundSystem` 基準線或各 `GroundChunk`） | 提供穩定無接縫地面承托，避免地板塊拼接縫隙卡住角色。 |
| **障礙物本體** | `BoxCollider2D` | `IsTrigger = true`；碰撞箱略小於或緊貼美術輪廓（確保公平手感，見 `2.3` 節風險控制） | 採 Trigger 判定死亡或超頻擊碎，避免產生物理反彈造成畫面抖動。 |
| **`NearMissSensor`** | `BoxCollider2D` | `IsTrigger = true`；包覆於障礙物外圍安全邊緣 | 主角進入後未撞擊本體且離開時，回報擦身成功（單一障礙以旗標鎖定僅觸發一次）。 |

---

### 8.9 Tag / Layer 與 2D 物理碰撞矩陣

#### Tags 與 Layers 定義

| 項目 | 設定清單 | 用途 |
| :--- | :--- | :--- |
| **Tags** | `MainCamera`、`Player`、`Ground`、`Obstacle`、`NearMissSensor` | 供程式碼於觸發或查詢時快速識別物件類型（或配合 LayerMask 雙重確認）。 |
| **Layers** | `0: Default`、`5: UI`、`6: Player`、`7: Ground`、`8: Obstacle`、`9: NearMiss` | 用於物理碰撞矩陣過濾與腳底接地射線 `LayerMask`（僅偵測 `Ground`）。 |

#### 2D 物理碰撞矩陣（Layer Collision Matrix）

| Layer | `Player` | `Ground` | `Obstacle` | `NearMiss` |
| :--- | :---: | :---: | :---: | :---: |
| **`Player`** | ❌ | ✅（實體碰撞） | ✅（Trigger） | ✅（Trigger） |
| **`Ground`** | ✅ | ❌ | ❌ | ❌ |
| **`Obstacle`** | ✅ | ❌ | ❌ | ❌ |
| **`NearMiss`** | ✅ | ❌ | ❌ | ❌ |

*(說明：其餘未列出之預設 Layer 與遊戲層互不碰撞，降低 2D 物理引擎無謂檢測成本。)*

---

### 8.10 重點腳本 Inspector 公開／序列化欄位清單（非完整程式）

| 腳本 | Inspector 欄位（`[SerializeField]` / 參考綁定） | 用途 |
| :--- | :--- | :--- |
| **`GameManager`** | `gameRules` (`GameRules`)、`inputReader` (`InputReader`)、`objectPooler` (`ObjectPooler`)、`playerController` (`PlayerController`) | 綁定核心配置與協調主要模組生命週期。 |
| **`InputReader`** | `inputActions` (`InputActionAsset`) | 綁定 `GameControls.inputactions` 並切換 Preset 1 / 2 Control Scheme。 |
| **`PlayerController`** | `gameRules` (`GameRules`)、`groundLayer` (`LayerMask`)、`groundCheckPoint` (`Transform`)、`groundCheckSize` (`Vector2`)、`animator` (`Animator`) | 控制物理手感參數、接地盒範圍與動畫同步。 |
| **`PlayerCollision`** | `gameRules` (`GameRules`)、`obstacleLayer` (`LayerMask`)、`nearMissLayer` (`LayerMask`)、`overdriveSfxVfx`（`ParticleSystem` 參考） | 處理致命碰撞、擦身旗標防重複計次與超頻結束清障半徑。 |
| **`ObjectPooler`** | `obsLowPrefab`、`obsHighPrefab`、`obsComboAPrefab`、`groundChunkPrefab`、各池初始預生成數量（`int`） | 編輯器指定預製件與預載數量，避免局內 GC 抖動。 |
| **`ObstacleSpawner`** | `gameRules` (`GameRules`)、`objectPooler` (`ObjectPooler`)、`spawnPointX` (`float`)、`lowObstacleY` / `highObstacleY` (`float`) | 控制右側螢幕外生成點與高／矮障高度基準。 |
| **`ParallaxScroller`** | `layers`（背景 Transform 與對應速度倍率 `speedFactor` 陣列）、`tileWidth` (`float`) | 在編輯器調整遠／中／近景視差倍率與無縫循環寬度。 |
| **`AudioManager`** | `bgmSource` / `sfxSource` (`AudioSource`)、`bgmClip`、`jumpClip`、`slideClip`、`nearMissClip`、`overdriveClip`、`hitClip` | 在 Inspector 指定所有音效資產並統一控制靜音／音量。 |
| **`UIManager`** | `panelMainMenu`、`panelReady`、`panelHud`、`panelPaused`、`panelGameOver`（`GameObject`） | 依 `GameState` 切換五大介面顯示狀態。 |
