using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wasd_movement : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject player;
    public float moveSpeed = 5f;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            player.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S))
        {
            player.transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.A))
        {
            player.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.D))
        {
            player.transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
    }
}
