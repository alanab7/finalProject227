using UnityEngine;
using TMPro;

public class CountText : MonoBehaviour
{
    public TMP_Text counterText;

    void Update()
    {
        counterText.text = "Score: " + CapsuleCollectible.totalScore;
    }
}