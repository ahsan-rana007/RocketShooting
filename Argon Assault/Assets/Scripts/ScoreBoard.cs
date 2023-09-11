using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreBoard : MonoBehaviour
{
    public GameManager gm;

    public int ScoreIncrement(int currentScore)
    {
        currentScore++;
        return currentScore;
    }
}
