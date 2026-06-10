using UnityEngine;
using TMPro;
using System.Collections;

public class CountdownManager : MonoBehaviour
{
    [Header("UI (TextMeshPro)")]
    public TextMeshProUGUI countdownText;

    [Header("Settings")]
    public int startFrom = 3;
    public float interval = 1f;
    public string goText = "GO!";

    [Header("Cars")]
    public GameObject playerCar;
    public GameObject cpuCar1;
    public GameObject cpuCar2;
    public GameObject cpuCar3;

    public static bool gameStarted;

    void Start()
    {
        if (countdownText == null)
        {
            Debug.LogError("CountdownManager: countdownText が未設定です");
            return;
        }

        gameStarted = false;

        // 全車ロック
        SetCarsActive(false);

        // カウントダウン開始
        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        for (int i = startFrom; i > 0; i--)
        {
            countdownText.text = i.ToString();

            // 3,2,1 のタイミングで音を鳴らす
            if (RaceSoundManager.instance != null)
            {
                RaceSoundManager.instance.sfxSource.PlayOneShot(
                    RaceSoundManager.instance.countdown321
                );
            }

            yield return new WaitForSeconds(interval);
        }

        // GO!
        countdownText.text = goText;

        // GO! の音を鳴らす
        if (RaceSoundManager.instance != null)
        {
            RaceSoundManager.instance.sfxSource.PlayOneShot(
                RaceSoundManager.instance.goVoice
            );
        }

        // レース開始
        SetCarsActive(true);
        gameStarted = true;

        // **★修正点:** GO! の音の再生後（約0.5秒後）にBGM開始
        yield return new WaitForSeconds(0.5f);

        if (RaceSoundManager.instance != null)
        {
            RaceSoundManager.instance.StartRaceBGM();
        }

        // GO の表示0.7秒後に非表示
        yield return new WaitForSeconds(0.7f);
        countdownText.gameObject.SetActive(false);
    }

    // --- 車のON/OFF ---
    void SetCarsActive(bool active)
    {
        SetCarActive(playerCar, active);
        SetCarActive(cpuCar1, active);
        SetCarActive(cpuCar2, active);
        SetCarActive(cpuCar3, active);
    }

    void SetCarActive(GameObject car, bool active)
    {
        if (car == null) return;
        Rigidbody rb = car.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = !active;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}


