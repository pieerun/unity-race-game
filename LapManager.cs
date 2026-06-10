using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class LapManager : MonoBehaviour
{
    public static LapManager instance;

    public static int lapChecker;    // checkpoint0 を通った回数（ラップ用）
    public bool UpdateToggle = false;

    // GoalUIManager と重複していますが、LapManager側でゴール演出を行うため維持します
    public TextMeshProUGUI goalText; // GOAL! 表示用

    private void Awake()
    {
        instance = this;
        // goalText が LapManager 側に割り当てられている場合
        if (goalText != null)
            goalText.gameObject.SetActive(false);
    }

    private void Start()
    {
        lapChecker = 0;
        UpdateToggle = false;
    }

    private void Update()
    {
        // **★修正点: 3周終わったら（checkpoint0 を3回通過、lapChecker == 3）ゴール演出**
        if (lapChecker >= 3 && UpdateToggle == false)
        {
            UpdateToggle = true;

            // ゴール時に音を鳴らす
            if (RaceSoundManager.instance != null)
            {
                RaceSoundManager.instance.PlayGoalSound(); // BGM停止とゴール音再生
            }

            // GoalUIManager を使っている場合、そちらの ShowGoalText を呼び出すこともできますが、
            // 今回は元のコードに合わせて LapManager 内で処理します。
            ShowGoalText();
            Invoke("Result", 1.2f);
        }
    }

    // ラップ完了時に checkpoint0 から呼ばれる
    public static void LapScaler()
    {
        // 既にゴールしている場合は処理しない
        if (instance.UpdateToggle) return;

        // lapChecker は checkpoint0 を通過するたびにインクリメントされる想定
        // 例: lapChecker++; というコードがチェックポイントスクリプト内にあると仮定。

        if (lapChecker >= 1)
        {
            Debug.Log("ラップ完了！ 現在ラップ数: " + lapChecker);

            // 3周完走（この時点で lapChecker == 3）
            if (lapChecker == 3) // または lapChecker >= 3
            {
                Debug.Log("完走！ゴール！");
                // ゴール演出は Update() で処理されます
            }
        }
    }

    // GOAL表示 (GoalUIManagerの代わりにLapManager側で持つ場合)
    public void ShowGoalText()
    {
        // GoalUIManager を使う場合は GoalUIManager.instance.ShowGoalText(); に変更
        if (goalText == null) return;
        StartCoroutine(ShowGoalRoutine());
    }

    IEnumerator ShowGoalRoutine()
    {
        goalText.gameObject.SetActive(true);
        goalText.text = "GOAL!";
        yield return new WaitForSeconds(2.0f);
        goalText.gameObject.SetActive(false);
    }

    // リザルト画面へ
    void Result()
    {
        SceneManager.LoadScene("ResultScene");
    }
}


