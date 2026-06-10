using UnityEngine;
using TMPro;

public class lapTimeResult : MonoBehaviour
{
    public TextMeshProUGUI lapResultText;

    void Start()
    {
        float lap1 = Timer.lapPure[0];
        float lap2 = Timer.lapPure[1];
        float lap3 = Timer.lapPure[2];

        float total = lap1 + lap2 + lap3;

        lapResultText.text =
            "1st Lap: " + lap1.ToString("F2") + "\n" +
            "2nd Lap: " + lap2.ToString("F2") + "\n" +
            "3rd Lap: " + lap3.ToString("F2") + "\n\n" +
            "Total: " + total.ToString("F2");
    }
}

