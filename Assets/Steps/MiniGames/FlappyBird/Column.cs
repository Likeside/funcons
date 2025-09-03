using System.Collections.Generic;
using UnityEngine;

public class Column : MonoBehaviour
{
    [SerializeField] float speed;

    void Awake()
    {
        speed = FlappyBirdClient.Instance.columnSpeed;
    }

    void Update()
    {
        transform.SetPositionX(transform.position.x - (speed * Time.deltaTime));

        if (transform.position.x < FlappyBirdClient.Instance.minColumnX)
        {
            FlappyBirdClient.Instance.columns.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}
