using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blue_side_script : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // If this script is on the ball, check the ground's tag:
        if (collision.collider.CompareTag("Ball"))
        {
            score_script.redScoreCount += 1;
        }
    }
}
