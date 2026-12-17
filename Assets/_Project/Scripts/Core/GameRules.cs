using UnityEngine;

/// <summary>
/// 集中管理《時序衝刺：超頻跑酷》所有核心遊戲規則與平衡參數的唯讀配置資產。
/// </summary>
[CreateAssetMenu(fileName = "DefaultGameRules", menuName = "OverclockRunner/GameRules")]
public class GameRules : ScriptableObject
{
    [Header("1. 速度與加速曲線 (GR-01, GR-02)")]
    public float playerAnchorX = -5.0f;           // units [待測試]
    public float initialSpeed = 5.0f;             // units/s [待測試]
    public float acceleration = 0.05f;            // units/s² [待測試]
    public float maxSpeed = 10.0f;                // units/s [待測試]

    [Header("2. 跳躍、重力與滑行手感 (GR-03, GR-04)")]
    public float jumpForce = 14.0f;               // units/s [待測試]
    public float jumpCutMultiplier = 0.5f;        // 倍率 [TBD]
    public float coyoteTime = 0.08f;              // s [TBD]
    public float gravityScale = 3.5f;             // 倍率 [待測試]
    public float fallGravityMultiplier = 1.4f;    // 倍率 [TBD]
    public float fastFallSpeed = 20.0f;           // units/s [待測試]
    public float slideColliderHeightRatio = 0.5f; // 倍率 [待測試]

    [Header("3. 障礙生成與安全緩衝帶 (GR-05)")]
    public float baseSpawnInterval = 2.20f;       // s [待測試]
    public float minSpawnInterval = 1.20f;        // s [待測試]
    public float minSafeActionTime = 0.90f;       // s [待測試]
    public int bufferTriggerCount = 8;            // 組 [待測試]
    public float safeBufferDuration = 2.50f;      // s [待測試]

    [Header("4. 擦身與超頻無敵系統 (GR-06)")]
    public float nearMissEnergyGain = 25.0f;      // % [待測試]
    public float maxOverdriveEnergy = 100.0f;     // % [固定]
    public float overdriveDuration = 5.0f;        // s [待測試]
    public float overdriveClearRadius = 2.5f;     // units [TBD]

    [Header("5. 計分、重開與本地榜單 (GR-07, GR-08, GR-09)")]
    public float baseScorePerUnit = 10.0f;        // 分/unit [待測試]
    public float overdriveScoreMultiplier = 2.0f; // 倍率 [固定]
    public float restartInputDelay = 0.3f;        // s [TBD]
    public string defaultDevName = "DEV";         // 字串 [固定]
    public int defaultDevScore = 1500;            // 分 [待測試]
}
