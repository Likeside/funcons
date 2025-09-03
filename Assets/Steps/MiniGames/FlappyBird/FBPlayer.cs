using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class FBPlayer : MonoBehaviour
{
    Vector3 startingPosition;
    Rigidbody2D playerRb;
    [SerializeField] float jumpPower;

    void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
        startingPosition = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.CompareTag("Column"))
        {
            FlappyBirdClient.Instance.AddDeath(collision.transform.parent.gameObject);
            transform.position = startingPosition;
        }
        else if (collision.gameObject.CompareTag("Bounds"))
        {
            FlappyBirdClient.Instance.AddDeath(null);
            transform.position = startingPosition;
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Pass"))
        {
            FlappyBirdClient.Instance.AddScore();
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            playerRb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        }

        float newAngle = Mathf.Clamp(Mathf.Lerp(transform.eulerAngles.z, 20 * playerRb.linearVelocity.y + 90, 0.2f), -70 + 90, 70 + 90);
        transform.SetEulerAnglesZ(newAngle);
    }

    public void Jump()
    {
        playerRb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }
}
