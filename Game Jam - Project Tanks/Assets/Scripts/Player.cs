using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    [SerializeField][Range(0, 10)] private float moveSpeed;
    [SerializeField][Range(0, 10)] private float turnSpeed;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0)
        {

                                        //turnSpeed se multiplica por 20 para poder hacer que los rangos de moveSpeed y turnSpeed sean parecidos
            rb.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y + turnSpeed * 40 * Input.GetAxisRaw("Horizontal") * Time.deltaTime, transform.eulerAngles.z);
            //transform.Rotate(0, turnSpeed * 20 * Input.GetAxisRaw("Horizontal") * Time.deltaTime, 0);
        }
        if (Input.GetAxisRaw("Vertical") != 0)
        {
            rb.velocity = transform.forward * moveSpeed * Input.GetAxisRaw("Vertical");
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
    }
}
