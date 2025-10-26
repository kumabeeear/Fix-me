using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 

public class Player : MonoBehaviour
{
    public float speed;
    public TextMeshProUGUI messageText; 

    void Start()
    {
        if (messageText != null)
        {
            messageText.text = "hiahiahia";
        }
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            transform.position += new Vector3(0, speed, 0) * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            transform.position += new Vector3(0, -speed, 0) * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += new Vector3(-speed, 0, 0) * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += new Vector3(speed, 0, 0) * Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("I have been hit");
        if (collision.gameObject.tag == "Enemy")
        {
            messageText.text = "!!!";
        }
    }
}
