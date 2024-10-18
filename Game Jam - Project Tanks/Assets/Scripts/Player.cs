using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement variables")]
    [SerializeField][Range(0, 10)] private float moveSpeed;
    [SerializeField][Range(0, 10)] private float turnSpeed;

    //Leveling System
    private int playerLevel;
    private float currentExp;
    

    //Components & References
    private Rigidbody rb;

    private GameManager gm;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gm = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0)
        {
                                        //turnSpeed se multiplica por 20 para poder hacer que los rangos de moveSpeed y turnSpeed sean parecidos
            rb.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y + turnSpeed * 40 * Input.GetAxisRaw("Horizontal") * Time.deltaTime, transform.eulerAngles.z);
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

    void GetExpPoints(int typeIndex) //GetExpPoints se llama introduciéndole como parámetro de entrada el nivel del objeto que se ha destruido
    {
        currentExp += gm.objectExpPoints[typeIndex]; //a la variable de experiencia actual se le suma el valor de puntos de cada uno de los niveles de objetos
        if(currentExp >= gm.playerExpThresholds[playerLevel - 1])  //si la experiencia actual supera el límite de experiencia del nivel, el jugador sube de nivel
        {
            playerLevel++;
        }
    }

    void 
}
