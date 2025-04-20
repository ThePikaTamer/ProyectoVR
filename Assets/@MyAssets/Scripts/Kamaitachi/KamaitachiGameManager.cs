using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KamaitachiGameManager : MonoBehaviour
{
    public int maxPoints;
    public int currentPoints;

    public float timeLeft;
    public float timeMax;
    public bool gameIsOn;

    public TMP_Text timerTxt;


    // Start is called before the first frame update
    void Start()
    {
        gameIsOn = true;
    }

    // Update is called once per frame
    void Update()
    {
        updateTimer(timeLeft);
        if (gameIsOn == true)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
            }
            else
            {
                Debug.Log("Time is up");
                timeLeft = 0;
                gameIsOn = false;
            }
        }
    }

    void updateTimer(float currentTime)
    {
        currentPoints += 1;

        float minutes = Mathf.FloorToInt(currentTime / 60);
        float seconds = Mathf.FloorToInt(currentTime % 60);

        timerTxt.text = string.Format("{0:00}", seconds);
    }

}
