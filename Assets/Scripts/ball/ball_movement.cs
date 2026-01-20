using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ball_movement : MonoBehaviour
{
    public GameObject ball;

    void Start() {
    }

    // Update is called once per frame
    void Update()
    {
        

        if (Input.GetKey(KeyCode.Space)) {
            ball.transform.Translate(Vector3.up * 0.7f);
        }
    }
}
