using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class score_script : MonoBehaviour
{
    public Text scoreText;
    public static int redScoreCount;
    public static int blueScoreCount;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Red: " + redScoreCount + " Blue: " + blueScoreCount;
    }
}
