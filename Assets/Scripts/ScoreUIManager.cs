using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUIManager : MonoBehaviour
{
    public TextMeshProUGUI Txt_Score;
    public int score = 0;


    // Start is called before the first frame update
    void Start()
    {
        Txt_Score.text = score.ToString();    
    }

  public void AddPointAndUpdateScore()
    {
        score++;

        if(score >= 3)
        {
            Txt_Score.text = "GANASTE";
        }
        else
        {
            Txt_Score.text = score.ToString();
        }
    }
}
