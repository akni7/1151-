# 第十一章：《時序衝刺：超頻跑酷》GDD 獨立審查報告 (GDD Review Report)

- **審查對象**：[Assets/Docs/GDD_draft.md](GDD_draft.md)（草稿 v1.0，第 1～10 章，共 866 行）與相關設計／實作檔案（[無循環依賴實作順序.mmd](無循環依賴實作順序.mmd)、[遊戲狀態機規格.mmd](遊戲狀態機規格.mmd)、[GameRules.cs](../_Project/Scripts/Core/GameRules.cs)、[DefaultGameRules.asset](../_Project/Configs/DefaultGameRules.asset)、[GameControls.inputactions](../_Project/Input/GameControls.inputactions)）
- **審查角色**：資深遊戲設計審查委員 / Unity 6 工程師 / 軟體測試工程師
- **審查日期**：2026-12-17
- **審查原則**：嚴格檢視邏輯一致性、數學／物理可行性、架構可實作性與測試可觀察性；**不擅自修改原草稿、不假造任何測試結果**。

---

## 一、總評與百分制評分

### 綜合評分：**77 / 100 分（等級：B — 架構骨架完整，但關鍵物理／數值規格存在斷層，須先補齊再全面開發）**

這份 GDD 在理論框架自覺（MDA 標註 `[假設]`、Flow 標明「待驗證初始值」、SDT 誠實承認離線單人專案的 Relatedness 限制）以及 Unity 6 單向無循環依賴分層上表現高於一般學生或獨立開發文件；第 9 章與第 10 章的 Feature ID 與 Test Plan 亦具備明確拓撲結構與 `Not Run` 紀律。

然而，若站在「立刻交付工程師實作與 QA 驗收」的立場，本文件目前存在 **數值與物理尚未閉環** 的硬傷：缺少主角與障礙物尺寸、動態生成曲線公式、階段解鎖參數、固定組合障與動態安全距的矛盾、`Ready` 同鍵防跳的 Input System Action Map 隔離、以及 `NEW RECORD!` 與 `DEV - 1500` 的平衡落差。以下依六大維度逐項給分並列出所有問題。

### 分項評分依據表

| 審查維度 | 滿分 | 得分 | 評分依據摘要 |
| :--- | :---: | :---: | :--- |
| **1. 遊戲目標、MDA、Flow 與 SDT 一致性** | 20 | **16** | MDA／Flow／SDT 均具可觀察指標與方法論聲明；但缺少「擦身／超頻」的新手視覺引導設計、`DEV - 1500` 基準分過低（約 26 秒即超越），且第 3.2 節的階段引入時間未落入規則表。 |
| **2. 規則與數值／物理跳躍可行性** | 20 | **12** | **主要扣分項**：物理跳躍實算時間為 `0.752 s`（大於假設 `0.65 s`）；缺少主角身高、障礙寬高與 `NearMissSensor` 尺寸；全螢幕寬 `18 units` 誤算為視野預判距離（實際僅 `13.89 units`，高速下僅 `1.39 s`）；`Obs_Combo_A` 靜態寬度與動態 $D_{\text{safe}}(v)$ 衝突；$I(t)$ 缺少數學公式。 |
| **3. MVP 範疇與 4 週開發可行性** | 15 | **13** | 明確切割 Out of Scope（無聯網、無商店、單場景物件池），4 週極度可行；但第 2.4／4.1 節的遙測指標未納入腳本與任務排程，且目前大多數腳本（17 支）與 `.inputactions` 仍為空殼。 |
| **4. Unity 6 技術架構與狀態轉移** | 20 | **15** | 單向事件依賴、SO 唯讀隔離與 2D Layer 矩陣設計良好；但 `StartGame`/`Jump` 共用 `Space` 的 Action Map 分離、`Preset2` 純滑鼠 Scheme 陷阱、滑行頭頂偵測（`IsTrigger` 衝突）、`Paused` 時 `Panel_HUD` 是否隱藏與暫停音效行為均未定案。 |
| **5. 功能拆解、ID 完整性與無循環依賴** | 15 | **13** | 20 個 Feature ID 命名清楚、無重複 ID、Phase 1～6 確為嚴格 DAG（無循環依賴）；主要缺口為 `TEST-01` 與第 8 章腳本清單尚未同步，以及 `GR-05` 對 `Obs_Combo_A` 計數歸屬模糊。 |
| **6. 測試計畫與驗收可測性** | 10 | **8** | EditMode / PlayMode / 人工測試分層明確、覆蓋正常／邊界／無效／狀態／整合面向，且嚴守 `Not Run` 原則；部分測試案例（如 `TC-PM-11`、`TC-MN-02`、`TC-EM-06`）受限於 GDD 前置規格留白（`TBD`）而尚無法寫出唯一確定 Assert。 |
| **總計** | **100** | **77** | — |

---

## 二、審查發現清單（依嚴重度分類：Critical / Major / Minor）

### A. Critical（阻斷實作或必然造成系統規則衝突／無法驗收）

#### `[C-01]` 缺乏主角身高、障礙物尺寸與 `NearMissSensor` 幾何規格，無法驗證跳躍／滑行與擦身物理可行性
- **問題位置**：第 `3.3` 節（L162–163）、第 `6.2` 節 `GR-05`（L342）、第 `8.5` 節（L556–560）、第 `8.10` 節（L662）
- **相關 ID**：`GR-03`、`GR-04`、`GR-05`、`GR-06`、`PLAYER-02`、`PLAYER-03`、`PLAYER-04`、`SPAWN-03`
- **問題分析**：
  - 全文僅在 L163 與 L623 提及 `W_player = 1.0 unit`，**完全沒有定義主角站立高度（$H_{\text{player}}$）、地面基準線 $Y$ 座標、`Obs_Low` 寬與高、`Obs_High` 寬高與離地淨空、`Obs_Combo_A` 總寬度，以及 `NearMissSensor` 外擴邊距**。
  - 依 `GR-03`（`jumpForce = 14.0`、`gravityScale = 3.5`、Unity 預設 $g = 9.81\ \text{m/s}^2$）計算，最大跳躍高度為：
    $$H_{\max} = \frac{14.0^2}{2 \times (9.81 \times 3.5)} \approx 2.854\ \text{units}$$
    若 `Obs_Low` 高度 $\ge 2.85\ \text{units}$ 即絕對無法跳過；若 `Obs_High` 底邊離地高度 $\le H_{\text{player}} \times 0.5$ 即無法滑過；且第 3.2 節計算 $D(t) = v(t) \times I(t)$ 實為「中心點間距」，而 `GR-05` 要求的是「邊緣淨空距離」，缺少障礙寬度便無法驗證是否滿足 $D_{\text{safe}}(v)$。
- **具體修正建議**：
  1. 於第 `8.5` 節補齊定量幾何規格表（例：主角站立 `1.0 x 1.8 units`、滑行 `1.0 x 0.9 units`；`Obs_Low` `1.0 x 1.4 units`；`Obs_High` 底邊離地 `1.2 units`；`NearMissSensor` 各向擴張 `+0.6 units`）。
  2. `ObstacleSpawner` 生成間距計算須明確扣除前一障礙物的半寬與下一障礙物的半寬，確保驗算的是邊緣淨空（Edge-to-Edge Clearance）。
- **優先順序**：**P0（立刻修正）**

#### `[C-02]` `Obs_Combo_A` 靜態 Prefab 佈局與 `GR-05` 動態安全距離 $D_{\text{safe}}(v)$ 互相矛盾，且缺階段解鎖參數
- **問題位置**：第 `3.2` 節（L146–148）、第 `6.2` 節 `GR-05`（L342）、第 `6.3` 節（L369–374）、第 `8.5` 節（L560）
- **相關 ID**：`GR-05`、`SPAWN-03`、`TC-EM-07`、`TC-PM-10`
- **問題分析**：
  1. `8.5` 節規定 `Obs_Combo_A.prefab` 是「依 `GR-05` 預設安全淨空距離排列之多個矮障／高障節點」，但 `GR-05` 的安全距離隨速度 $v(t)$ 從 `5.5 units`（$v=5$）動態擴大到 `10.0~13.0 units`（$v=10$）。靜態 Prefab 無法同時滿足低速節奏緊湊與高速不變死局；若依最高速 `13.0 units` 固定排版，加上各自寬度後單一 `Obs_Combo_A` 長度將超過 `16+ units`，完全失去「連續組合」的緊湊感，反而更像兩個獨立障礙。
  2. 第 `3.2` 節明確寫出「`20s` 混入高空懸掛障、`40s` 引入連續組合障」，但 **`GameRules` 25 個欄位中完全沒有任何階段時間或障礙權重／解鎖欄位**，導致工程師無從依時間切換障礙池。
- **具體修正建議**：
  1. 將 `Obs_Combo_A` 改為「組合模板（Combo Pattern）」由 `ObstacleSpawner` 依當下 $v(t)$ 動態代入節點間距生成，**或**固定 `Obs_Combo_A` 只包含可同一動作／確定可解之微節奏（如「雙矮連跳」且僅於特定速度帶出現，並以最高速安全距為下限）。
  2. 於 `GameRules` 補入 `highObstacleUnlockTime`（`20.0 s`）與 `comboObstacleUnlockTime`（`40.0 s`）及各階段權重參數。
- **優先順序**：**P0（立刻修正）**

#### `[C-03]` 生成間隔曲線 $I(t)$ 在第 6 章與 `GameRules` 中遺失公式定義
- **問題位置**：第 `3.2` 節（L144–151）、第 `6.2` 節 `GR-05`（L342）、第 `6.3` 節（L369–374）
- **相關 ID**：`GR-05`、`SPAWN-03`、`TC-EM-07`
- **問題分析**：
  - 第 `3.2` 節表列的 $I(t)$ 數列為：`2.20`（`0s`）→ `1.90`（`20s`）→ `1.65`（`40s`）→ `1.45`（`60s`）→ `1.30`（`80s`）→ `1.20`（`100s`），屬於遞減斜率的非線性曲線（每 20 秒差值 `-0.30, -0.25, -0.20, -0.15, -0.10`）。
  - 但第 `6.2` 節 `GR-05` 與第 `6.3` 節 `GameRules` 僅保留起點 `baseSpawnInterval = 2.20` 與終點 `minSpawnInterval = 1.20`，**完全沒有定義 $I(t)$ 是線性插值、對數還是二次曲線，也沒有時間／速率參數**。實作 `ObstacleSpawner.cs` 時會直接卡關或各自猜測。
- **具體修正建議**：在 `GR-02` / `GR-05` 明定唯一公式（例如依速度正規化比例 $p = \frac{v(t) - v_0}{v_{\max} - v_0}$ 做二次緩動 $I(t) = \text{base} - (\text{base} - \text{min}) \cdot (2p - p^2)$，代入 $p=0,0.2,0.4,0.6,0.8,1.0$ 剛好得 `2.20, 1.84, 1.56...` 或直接採線性並同步更新第 `3.2` 節表格數字）。
- **優先順序**：**P0（立刻修正）**

---

### B. Major（影響規格一致性、核心平衡、Unity 實作安全或測試精準度）

#### `[M-01]` 跳躍物理總滯空時間（`0.752 s`）大於第 `3.3` 節假設值（`0.65 s`），導致 $D_{\text{safe}}(v)$ 低估
- **問題位置**：第 `3.3` 節（L160–163）、第 `3.4` 節（L183）、第 `6.2` 節 `GR-03` / `GR-05`（L340, L342）
- **相關 ID**：`GR-03`、`GR-05`、`PLAYER-02`、`SPAWN-03`
- **問題分析**：
  - 依 `GR-03`：`jumpForce = 14.0`、`gravityScale = 3.5`、`fallGravityMultiplier = 1.4`（設 $g = 9.81$），完整起跳到落地時間為：
    $$t_{\text{up}} = \frac{14.0}{34.335} \approx 0.408\ \text{s}, \quad t_{\text{down}} = \sqrt{\frac{2 \times 2.854}{48.069}} \approx 0.345\ \text{s} \implies T_{\text{jump}} \approx \mathbf{0.752\ \text{s}}$$
  - 這比第 `3.3` 節所設 $T_{\text{action}} = 0.65\ \text{s}$ 多出 `0.102 s`；加上反應時間 `0.25 s` 後應為 **`1.00 s`（約 `11.0 units` 淨空）**，而非 `0.90 s`（`10.0 units`）。
- **具體修正建議**：依實際物理曲線將 `minSafeActionTime` 調升至 `1.00 ~ 1.05 s`，或調整 `gravityScale`（例如提高至 `4.5` 使 $T_{\text{jump}} \approx 0.585\ \text{s}$）以符合 `0.65 s` 的手感預設。
- **優先順序**：**P1**

#### `[M-02]` `Ready` 開跑與 `Jump` 共用 `Space` 的 Input System 隔離機制及 `Preset2` Scheme 陷阱未釐清
- **問題位置**：第 `1.3` 節（L43）、第 `7.2` 節（L427–428）、第 `8.1` 節（L469）、[GameControls.inputactions](../_Project/Input/GameControls.inputactions)
- **相關 ID**：`GR-03`、`CORE-01`、`CORE-02`、`TC-PM-03`、`TC-PM-04`
- **問題分析**：
  1. 目前 `GameControls.inputactions` 內容全空（`maps: [], controlSchemes: []`）。若 `StartGame`（`Space`）與 `Jump`（`Space`）置於同一個 Action Map，玩家在 `Ready` 按下 `Space` 時 Input System 會在同一幀同時觸發兩個 Action；GDD 要求「消費該次按鍵事件」，卻未說明是要分拆為 `MenuReady` Map 與 `Gameplay` Map 切換，還是以狀態延遲消費旗標處理。
  2. `Preset2` 為「滑鼠左鍵/Space 跳躍、滑鼠右鍵滑行、E/Shift 超頻」，同時包含滑鼠與鍵盤按鍵（以及 `ESC` 暫停）。若開發者在 Unity Input System 將 `Preset2` 的 Control Scheme 只設為 `Mouse`，會導致切換後 `Space`、`E`、`Shift`、`ESC` 全部失效。
- **具體修正建議**：
  1. 在第 `8.1` 節明訂 `GameControls.inputactions` 分設兩個 Action Map：`Global/UI`（含 `StartGame`、`Pause`）與 `Gameplay`（含 `Jump`、`Slide`、`Overdrive`），進入 `Playing` 後延遲至下一幀（或 `StartGame` 放開後）才啟用 `Gameplay` Map。
  2. 明訂 `Preset1`（`Keyboard`）與 `Preset2`（`Keyboard&Mouse`）的裝置需求與 `Binding Group` 規則，避免 `ESC` 或 `Space` 在 `Preset2` 失效。
- **優先順序**：**P1**

#### `[M-03]` 滑行起身「上方無阻擋偵測」缺少 Trigger 圖層與 `PlayerController` 欄位規範
- **問題位置**：第 `6.2` 節 `GR-04`（L341）、第 `8.8` 節（L626）、第 `8.10` 節（L659）
- **相關 ID**：`GR-04`、`PLAYER-03`、`TC-PM-06`
- **問題分析**：
  - `GR-04` 要求「放開滑行按鍵且上方無阻擋時恢復站立高度」，但 `Obs_High` 的碰撞箱設定為 `IsTrigger = true`（L626），且 `PlayerController` 在 `8.10` 節僅有 `groundLayer` 與 `groundCheckPoint`，**沒有 `obstacleLayer`、沒有 `ceilingCheckPoint` / `ceilingCheckSize`、也沒有說明需設定 `ContactFilter2D` 含入 Trigger（`useTriggers = true`）**。
  - 若工程師直接寫 `Physics2D.OverlapBox` 而未指定偵測 Trigger，在專案若關閉 `queriesHitTriggers` 時將完全偵測不到頭頂的 `Obs_High`，導致玩家在障礙下方提早放開滑行鍵時原地起身撞死。
- **具體修正建議**：於第 `8.8` 與 `8.10` 節為 `PlayerController` 補齊 `obstacleLayer`（`LayerMask`）、`ceilingCheckPoint`、`ceilingCheckSize` 及「使用 `useTriggers = true` 過濾 `Obstacle` 層」之規格，並補入 `TC-PM-06` 測試「在 `Obs_High` 正下方放開滑行鍵時應維持低姿不撞死，離開後自動起身」。
- **優先順序**：**P1**

#### `[M-04]` 本地 Top 3 排行榜「空缺名次觸發 `NEW RECORD!`」及 `defaultDevScore = 1500` 平衡失準
- **問題位置**：第 `4.1` 節（L235）、第 `6.2` 節 `GR-09`（L346）、第 `7.3` 節（L447–448）、第 `9.2` 節 `DATA-03`
- **相關 ID**：`GR-09`、`DATA-03`、`UI-03`、`SCORE-01`、`TC-EM-05`
- **問題分析**：
  1. 首次啟動榜單只有 1 筆 `DEV - 1500`（第 2、3 名空缺）。依 `GR-09`「大於第 3 名或空缺名次即顯示 `NEW RECORD!`」，玩家第一局就算只拿 `50` 分開局撞牆也會看到大大的 `NEW RECORD!`，與「突破個人最高分／挑戰 `DEV` 基準」的勝任感設計相悖。
  2. 依 `GR-02` 與 `GR-07` 公式積分計算，開局常態不擦身不開超頻跑 `26.5 秒` 即可拿到 `1500` 分；若跑滿 `100 秒`（第 3.2 節目標區間）則高達 `7,500+` 分。`defaultDevScore = 1500` 遠低於實際熟練單局水準，幾乎無法發揮第 4.1 節期望的「開發者標竿」效果。
  3. 依 `7.3` 節，若玩家於 `GameOver` 輸入縮寫後直接關閉程式而未點 `Retry`/`Menu`，榜單寫入不會發生。
- **具體修正建議**：
  1. 區分「創下第 1 名新紀錄才顯示 `NEW RECORD!`」與「進入前 3 名開放輸入 3 字元縮寫」（或預載 3 筆預設紀錄，例如 `DEV - 5000`、`SYS - 3000`、`BOT - 1500`）。
  2. 調整 `defaultDevScore` 至符合 60～90 秒目標水準（依現行計分公式建議約 `4500 ~ 6500` 分，或下修 `baseScorePerUnit`）。
  3. 改為輸入確認或離開欄位即即時寫入 `PlayerPrefs`（進入 `GameOver` 若上榜先以預設 `"AAA"` 佔位儲存）。
- **優先順序**：**P1**

#### `[M-05]` `Paused` 狀態下 `Panel_HUD` 是否維持顯示前後矛盾，導致狀態切換與測試斷言模糊
- **問題位置**：第 `7.2` 節（L429）、第 `7.3` 節（L446）、第 `8.6` 節（L583）、第 `9.2` 節 `UI-01`（L807）
- **相關 ID**：`UI-01`、`CORE-02`、`TC-PM-11`
- **問題分析**：
  - 第 `7.2` 與 `7.3` 節寫點擊 `Paused` 的 `Menu` 按鈕時須「隱藏 `Panel_Paused` 與 `Panel_HUD`」，意即 `Paused` 期間 `Panel_HUD` 是開啟疊加的；但第 `8.6` 節與 `UI-01` 驗收標準卻寫「集中切換五大 UI Panel…僅當前狀態對應面板處於 Active 狀態」（又於括號留白註記可疊加）。這會造成 `UIManager` 實作與 `TC-PM-11` 斷言歧義。
- **具體修正建議**：明確擇一並統一第 `7.2`、`7.3`、`8.6`、`9.2` 與 `10.3` 節敘述（建議：`Paused` 採「Overlay 疊加顯示 `Panel_Paused`，保留 `Panel_HUD` 可見但停止更新」）。
- **優先順序**：**P1**

#### `[M-06]` `AudioManager` 暫停音效策略 `TBD` 且缺乏「死亡撞擊」與「超頻擊碎」音效區分
- **問題位置**：第 `6.2` 節 `GR-08`（L345）、第 `7.2` 節（L429）、第 `8.10` 節（L664）、第 `9.2` 節 `AUDIO-01`
- **相關 ID**：`GR-06`、`GR-08`、`AUDIO-01`、`TC-MN-02`
- **問題分析**：
  - `Paused` 期間 BGM 是「降音」還是「暫停」仍標 `TBD`，沒有目標分貝／音量倍率規格。
  - `8.10` 節 `AudioManager` 僅有一個 `hitClip`，未區分「常態撞死（`Die`）」與「超頻無敵擊碎障礙（`Smash`）」，若共用同一個失敗撞擊音效將嚴重破壞第 4.1 節「超頻碾壓爽快感」。
- **具體修正建議**：於 `AudioManager` 拆出 `smashClip`（擊碎）與 `deathClip`（死亡撞擊），並於 `GameRules` 或 `AudioManager` 明確規定 `Paused` 時 `bgmSource.volume *= 0.25f`（或 `Pause()`），消除 `TBD`。
- **優先順序**：**P2**

#### `[M-07]` 第 `2.4`／`4.1` 節設計驗證遙測指標未落地到第 `8`／`9` 章程式規格
- **問題位置**：第 `2.4` 節（L116–120）、第 `4.1` 節（L203, L220）、第 `8.2`／`8.6` 節（L504, L572）、第 `9.2` 節 `TEST-01`
- **相關 ID**：`DATA-02`、`TEST-01`、`TC-MN-05`
- **問題分析**：
  - 第 `2.4` 與 `4.1` 節要求記錄 `OverdriveReadyTime`、`OverdriveTriggerTime`（計算 `OverdriveHoldDuration`）、`TimeSinceOverdriveEnd`（檢查 `0.5 s` 內死亡佔比 $< 5\%$）與 Retry 反應時間，並作為檢驗核心假設與挫折點 3 的依據。
  - 但 `GameSessionState`（`8.6`）與 `TEST-01`（第 9 章）並未包含這些紀錄欄位或結算 Log 輸出規格；同時 `TEST-01` 仍未同步進第 `8.2`／`8.6` 節的腳本結構中。
- **具體修正建議**：決定是否於第 8 章新增 `Assets/_Project/Scripts/Test/`（含 `PlaytestTelemetryLogger.cs` 與 `AntiDeadlockAutoRunner.cs`）並補入 `OverdriveHoldDuration`、`TimeSinceOverdriveEnd` 等欄位，或從第 `2.4` 節移除未打算實作的自動紀錄項目以免文件承諾落空。
- **優先順序**：**P2**

---

### C. Minor（細節誤差、文件措辭衝突與未驗證假設風險控管）

#### `[m-01]` 第 `3.2` 節以「全螢幕寬 `18 units`」計算視野預判時間，與 `playerAnchorX = -5.0` 矛盾
- **問題位置**：第 `3.2` 節（L144–151）、第 `3.4` 節（L185）、第 `8.4` 節（L534）
- **相關 ID**：`GR-01`、`GR-05`
- **問題分析**：
  - `Main Camera` `Orthographic Size = 5`（`16:9` 寬度為 `17.78 units`，可視 $X \in [-8.89, +8.89]$），而主角固定在 `playerAnchorX = -5.0`。
  - 障礙物自右側進場到接觸主角的有效距離只有 $8.89 - (-5.0) = \mathbf{13.89\ \text{units}}$（而非 `18 units`）。因此在 `v = 10.0 units/s` 下實際預判時間僅 **`1.39 s`**（非表 3.2 的 `1.80 s`），無法滿足第 `3.4` 節 `safeBufferDuration` 驗收欄所寫的「至少 `1.5 s` 視野預判時間」。
- **具體修正建議**：以有效距離 `13.89 units` 重算第 `3.2` 節「通過視野時間」欄位，並將第 `3.4` 節預判時間基準修正為 `>= 1.30 s`（或調整 `playerAnchorX` 至 `-6.0` 以換取 `1.49 s`、`Camera Size` 調至 `5.5`）。
- **優先順序**：**P2**

#### `[m-02]` `GroundSystem` 碰撞方案留有雙重選項未鎖定
- **問題位置**：第 `8.5` 節（L557）、第 `8.8` 節（L625）
- **相關 ID**：`PLAYER-01`、`SPAWN-02`
- **問題分析**：第 `8.5` 與 `8.8` 節同時保留「掛於 `GroundSystem` 靜態碰撞線」與「掛於各 `GroundChunk`」兩種作法。後者在高速下可能因接縫微差造成 `IsGrounded` 閃爍抖動。
- **具體修正建議**：直接鎖定由 `GroundSystem` 提供單一靜態 `BoxCollider2D` 碰撞基準線，`GroundChunk.prefab` 僅作純視覺捲動循環，不掛載碰撞體。
- **優先順序**：**P3**

#### `[m-03]` `GR-05` 中 `Obs_Combo_A` 計入 `bufferTriggerCount` 的計數規則語意不清
- **問題位置**：第 `3.3` 節（L168）、第 `6.2` 節 `GR-05`（L342）
- **相關 ID**：`GR-05`、`SPAWN-03`、`TC-EM-07`、`TC-PM-10`
- **問題分析**：「累計生成達 `bufferTriggerCount`（8）組障礙或連續出現『連續組合障』後強制插入緩衝帶」——未定義 `Obs_Combo_A` 算 1 組還是多組、也未定義「連續出現」是連續 2 個還是 3 個 `Obs_Combo_A`。
- **具體修正建議**：明訂計數單位（1 次 `Spawn` = 1 組，包含 `Obs_Combo_A` 視為 1 組）與連續組合障上限（例如不可連續超過 1 個，即 `Obs_Combo_A` 後必接單體障礙或直接觸發緩衝帶）。
- **優先順序**：**P3**

#### `[m-04]` 新手「10 秒上手無教學」假設與缺乏擦身／超頻引導的衝突
- **問題位置**：第 `1.1` 節（L21）、第 `7.2` 節 `ReadyUI`（L427）、第 `8.4` 節（L544）
- **相關 ID**：`UI-01`、`TC-MN-05`
- **問題分析**：第 `1.1` 節強調「10 秒內上手、無需長篇教學」，但 `ReadyUI` 僅示範操作按鍵圖示。在沒有「貼近障礙＝充能」極簡視覺提示的情況下，初次試玩者極可能僅把本作當作一般小恐龍遊玩，導致第 `2.4` 節「單局平均擦身 $\ge 3$ 次」與超頻機制被動失效。
- **具體修正建議**：於 `Ready` 或 HUD 能量條旁加入一句極簡 1 行圖示提示（例如 `貼近閃避充能 → 滿格按 [E/Shift] 超頻 2X`），不增加教學關卡即可驗證核心機制。
- **優先順序**：**P3**

---

## 三、專項檢查結果摘要（依審查清單逐項核對）

| 檢查項目 | 審查結論 |
| :--- | :--- |
| **遊戲目標與 MDA / Flow / SDT** | 核心目標清晰；MDA 與 SDT 均誠實標示假設與單機離線限制；主要風險在於 `defaultDevScore = 1500` 過低與新手欠缺擦身認知引導。 |
| **規則與數值一致性** | 發現 `T_jump = 0.752 s` vs `0.65 s`、視野距離 `13.89 units` vs `18 units`、以及 `I(t)` 缺公式與階段解鎖參數缺失（詳見 `C-02`、`C-03`、`M-01`、`m-01`）。 |
| **MVP 範疇評估** | 範圍控制優秀，無功能膨脹；但遙測腳本與測試環境（`Tests/`、`.inputactions`、空殼腳本）需注意第 1～4 週進度壓縮風險。 |
| **Unity 6 架構與狀態轉移** | 五大狀態機轉移完整且考量 `Time.timeScale = 0` 與防誤觸；需補齊 Input System Action Map 隔離、`Preset2` 裝置綁定、`Obs_High` Trigger 頭頂偵測與 `Paused` HUD 疊加定案。 |
| **功能遺漏、ID 重複與循環依賴** | 第 9 章 20 個 Feature ID 與第 6 章 9 個 Rule ID **無重複 ID**、實作依賴圖為**嚴格無環 DAG**；唯缺「階段解鎖／遙測」相關實作項，且 `TEST-01` 尚未同步於第 8 章腳本清單。 |
| **驗收可測性與未驗證假設** | 第 10 章 24 項案例全數嚴格標為 `Not Run`、無造假；待 `C-01`～`C-03` 與 `M-03`、`M-05`、`M-06` 拍板定案後，PlayMode Assert 方能完全無歧義實作。另外 `WebGL <= 30 MB`、5 個 `[TBD]` 參數與「10 秒上手」皆屬尚未實測驗證的關鍵假設。 |

---

## 四、建議修正路線（依優先順序執行）

1. **Immediate（P0，開工寫邏輯前必改）**：補齊主角／障礙／`NearMissSensor` 尺寸規格（`C-01`）→ 定案 `Obs_Combo_A` 動態／靜態規則與階段解鎖參數（`C-02`）→ 補齊 $I(t)$ 數學公式（`C-03`）。
2. **Short-term（P1，第 1～2 週實作同步鎖定）**：修正 `minSafeActionTime` 或重力參數（`M-01`）→ 定義 `GameControls.inputactions` 雙 Action Map 與 `Keyboard&Mouse` Scheme（`M-02`）→ 補齊 `PlayerController` 頭頂 Trigger 偵測欄位（`M-03`）→ 調整 `defaultDevScore` 與 `NEW RECORD!` 條件及即時存檔（`M-04`）→ 定案 `Paused` 疊加 `Panel_HUD`（`M-05`）。
3. **Medium-term（P2～P3，第 3 週前完善）**：拆分擊碎／死亡音效並鎖定暫停音量（`M-06`）→ 決定遙測與 `TEST-01` 腳本是否補入第 8 章（`M-07`）→ 修正 `13.89 units` 視野預判表（`m-01`）、鎖定靜態 `GroundSystem`（`m-02`）、明確化 `Obs_Combo_A` 計數（`m-03`）與加入極簡擦身提示（`m-04`）。
