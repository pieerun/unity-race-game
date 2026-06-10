using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float turnSpeed = 100f;
    public float driftMaxMultiplier = 5f;    // ドリフトブースト最大倍率
    public float driftChargeRate = 0.2f;       // 1秒あたりのブースト増加量
    public float driftSpeedDecay = 2f;         // ドリフト中の減速率
    public float brakePower = 5f;

    [Header("Effects (GameObjects)")]
    public GameObject driftLeftEffect;        // 左ドリフトエフェクト
    public GameObject driftRightEffect;       // 右ドリフトエフェクト
    public GameObject driftBoostEffect;       // ドリフト解除ブーストエフェクト

    // ★追加: エフェクト生成位置のTransform
    [Header("Effect Spawn Points")]
    public Transform driftLeftSpawnPoint;      // 左ドリフトエフェクトの発生位置
    public Transform driftRightSpawnPoint;     // 右ドリフトエフェクトの発生位置
    public Transform driftBoostSpawnPoint;     // ドリフトブーストエフェクトの発生位置

    // ★追加: 固定ワープ先のTransform
    [Header("Respawn Settings")]
    public Transform fixedRespawnPoint; // Unityエディタで「checkpoint4」のTransformを設定

    private Rigidbody rb;
    private bool isDrifting = false;
    private float driftTime = 0f;
    private float currentBoostMultiplier = 1f;

    public static Vector3 prePosition;
    public static Vector3 worldRotation;
    private Vector3 calSpeed;

    private GameObject activeDriftEffect;      // 現在表示中のドリフトエフェクト

    public static int playerCheckNum;

    float driftStartTime;

    float driftRefuser; //ここRefuser

    public float limitAngle = 45f;
    private float initialX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;

        prePosition = transform.position;

        playerCheckNum = 0;

        initialX = transform.eulerAngles.x;

        driftRefuser = 1f; //ここRefuser
    }

    void Update()
    {
        if (Mathf.Approximately(Time.deltaTime, 0))
            return;

        Vector3 position = transform.position;
        worldRotation = transform.eulerAngles;
        Vector3 nowSpeed = (position - prePosition) / Time.deltaTime;

        prePosition = position;
        calSpeed = nowSpeed;


        if((Mathf.Pow(calSpeed.x, 2) + Mathf.Pow(calSpeed.z, 2)) >= 1600)  //ここRefuser
        {
           driftRefuser = (1600 / (Mathf.Pow(calSpeed.x, 2) + Mathf.Pow(calSpeed.z, 2)));
        }
        else 
        {
            driftRefuser = 1f;
        }
        
    }

    void FixedUpdate()
    {
        MoveForward();
        HandleTurn();
        HandleBrake();
        RotateFix();
    }

    void MoveForward()
    {
        // LapManagerがない場合、この部分でエラーになる可能性があるため注意してください。
        // ここではコードをそのまま維持します。
        // LapManager.lapChecker の値によって車の挙動が変わるロジック
        if (LapManager.lapChecker < 4)
        {
            if (Mathf.Pow(calSpeed.x, 2) + Mathf.Pow(calSpeed.z, 2) <= 6400)
            {
                rb.AddForce(-transform.up * moveSpeed, ForceMode.Acceleration);
            }
            else
            {
                rb.AddForce(transform.up * moveSpeed * 0.5f, ForceMode.Acceleration);
            }


        }
        else
        {
            if (Mathf.Pow(calSpeed.x, 2) + Mathf.Pow(calSpeed.z, 2) <= 500)
            {
                rb.AddForce(transform.up * moveSpeed * 0.3f, ForceMode.Acceleration);
            }
        }

    }

    void HandleTurn()
    {
        bool isTurning = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);

        if (isTurning)
        {
            if (!isDrifting)
            {
                isDrifting = true;
                driftTime = 0f;

                driftStartTime = Time.time;
            }

            float turnDirection = Input.GetKey(KeyCode.LeftArrow) ? -1f : 1f;
            transform.Rotate(0, 0, turnDirection * turnSpeed * 0.4f * 0.02f);

            if (Time.time - driftStartTime <= 1.5f)
            {
                driftTime = Time.time - driftStartTime;
            }
            else
            {
                driftTime = 1.5f;
            }

                // ドリフト中は減速
                rb.linearVelocity *= (1f - driftSpeedDecay * driftTime * 0.01f);
            　　//rb.AddForce(transform.up * moveSpeed * 0.4f, ForceMode.Acceleration);//ここ問題！！！！！！

            // ドリフト中のエフェクト生成
            if (activeDriftEffect == null)
            {
                Vector3 directionB = transform.up; // 後ろ方向
                Quaternion rotation = Quaternion.LookRotation(directionB);

                Vector3 spawnPosL = driftLeftSpawnPoint.position;
                Vector3 spawnPosR = driftRightSpawnPoint.position;// スポーンポイント

                if (turnDirection < 0 && driftLeftEffect != null && driftLeftSpawnPoint != null)
                {
                    // 左ドリフト時は左のスポーンポイントの位置と回転を使用
                    activeDriftEffect = Instantiate(driftLeftEffect, new Vector3(spawnPosL.x, spawnPosL.y, spawnPosL.z), rotation, transform);
                }
                if (turnDirection > 0 && driftRightEffect != null && driftRightSpawnPoint != null)
                {
                    // 右ドリフト時は右のスポーンポイントの位置と回転を使用
                    activeDriftEffect = Instantiate(driftLeftEffect, new Vector3(spawnPosR.x, spawnPosR.y, spawnPosR.z), rotation, transform);
                }
            }
        }
        else
        {
            if (isDrifting)
            {
                float chargedBoost = (1f + driftTime * driftChargeRate); //ここRefuser
                currentBoostMultiplier = Mathf.Min(chargedBoost, driftMaxMultiplier); //ここRefuser

                StartCoroutine(DriftBoostEffect(currentBoostMultiplier));

                isDrifting = false;
                driftTime = 0f;

                // ドリフト中エフェクトを削除
                if (activeDriftEffect != null)
                {
                    Destroy(activeDriftEffect);
                    activeDriftEffect = null;
                }
            }
        }
    }

    IEnumerator DriftBoostEffect(float boostMultiplier)
    {
        Vector3 directionBE = transform.up; // 後ろ方向
        Quaternion rotationE = Quaternion.LookRotation(directionBE);

        Vector3 spawnPosE = driftBoostSpawnPoint.position; // スポーンポイント


        // ブーストエフェクトを生成
        if (driftBoostEffect != null && driftBoostSpawnPoint != null)
        {
            // ブーストエフェクトはブーストスポーンポイントの位置と回転を使用
            GameObject boostObj = Instantiate(driftBoostEffect, new Vector3(spawnPosE.x, spawnPosE.y, spawnPosE.z), rotationE, transform);
            Destroy(boostObj, 1f); // 1秒後に削除
        }

        float boostDuration = 0.2f;
        float elapsed = 0f;
        float boostForce = moveSpeed * (boostMultiplier - 1f) * 30 * driftRefuser; //ここRefuser

        while (elapsed < boostDuration)
        {
            // 車の「前」（青矢印が左、赤矢印が前、緑矢印が上とのことなので、transform.up が前方向と仮定）
            rb.AddForce(-transform.up * boostForce, ForceMode.Acceleration);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void HandleBrake()
    {
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rb.linearVelocity *= (1f - brakePower * Time.deltaTime);
        }
    }

    void RotateFix()
    {
        float currentX = transform.eulerAngles.x;

        if (Mathf.Abs(Mathf.DeltaAngle(initialX, currentX)) > limitAngle)
        {
            transform.eulerAngles = new Vector3(
                initialX,
                transform.eulerAngles.y,
                transform.eulerAngles.z
            );
        }
    }

    // ------------------------------------------------------------------
    // ★ワープ機能 (90度回転を追加)
    // ------------------------------------------------------------------

    /// <summary>
    /// プレイヤーを固定されたリスポーン地点にワープさせます。
    /// </summary>
    public void RespawnAtFixedPoint()
    {
        // fixedRespawnPointが設定されているか確認
        if (fixedRespawnPoint == null)
        {
            Debug.LogError("Fixed Respawn Point が設定されていません。Unityエディタで設定してください。");
            return;
        }

        // 速度をリセット
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // 1. 固定チェックポイントの回転を取得
        Quaternion baseRotation = fixedRespawnPoint.rotation;

        // 2. その回転に対して、Y軸周りに90度加算 (右向き)
        // Quaternion.Euler(0, 90, 0) は Y軸周りに90度の回転を表します。
        Quaternion respawnRotation = baseRotation * Quaternion.Euler(0, 90f, 0);

        // ワープ処理
        transform.position = fixedRespawnPoint.position;
        transform.rotation = respawnRotation; // ★修正した回転を適用

        // Update内の速度計算をリセットするため
        prePosition = transform.position;

        Debug.Log("海に落ちたため固定チェックポイントにワープしました。90度右向きでリスポーン。");
    }

    /// <summary>
    /// トリガーコライダーとの接触を検出します。
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // 海のタグ（「Water」と仮定）に触れたらワープ処理を実行
        if (other.CompareTag("Water"))
        {
            RespawnAtFixedPoint();
        }
    }
}