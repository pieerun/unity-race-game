using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Timer : MonoBehaviour
{
    private float timer;
    private float showtime;
    private int prelapChecker;

    public TextMeshProUGUI timerText;

    public static List<float> lapList = new List<float>();  // 累積タイム
    public static List<float> lapPure = new List<float>();  // 各ラップの純粋なタイム

    void Start()
    {
        timer = -3f;
        prelapChecker = 0;

        lapList.Clear();
        lapPure.Clear();

        // 3周 + ゴール用に4つ
        for (int i = 0; i < 4; i++)
        {
            lapList.Add(0);
        }
    }

    void Update()
    {
        if (LapManager.lapChecker < 4)
        {
            timer += Time.deltaTime;

            showtime = Mathf.Ceil(timer * 100) / 100;
        }

        if (timer >= 0f)
        {
            timerText.gameObject.SetActive(true);
            timerText.text = showtime.ToString("F2");
        }

        // チェックポイント0を通ったら
        if (LapManager.lapChecker - prelapChecker == 1)
        {
            prelapChecker++;

            lapList[prelapChecker - 1] = showtime;

            if (prelapChecker >= 2)
            {
                // 純粋な周回タイム = 今 - 前
                float pureTime = lapList[prelapChecker - 1] - lapList[prelapChecker - 2];
                lapPure.Add(pureTime);
            }
            else
            {
                // 1周目は累積 = そのまま
                lapPure.Add(lapList[0]);
            }
        }
    }
}

