using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ArmScript : MonoBehaviour
{
    private Animator armAnimator;               //Animator del brazo

    [Header("Configuracion del brazo")]
    public bool isRightArm;

    [Space]

    [Header("Ajustes")]
    public float forceMultiplayer;              //Variable que indica la fuerza a la que se dispara el objeto
    public float verticalPropulsion;            //Variable que indica cuanto va a elevarse en el eje y el objeto a que se golpea

    [Space]

    public Transform armsCenter;                //Centro de donde se ira propulsado el objeto
    void Start()
    {
        armAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isRightArm)                      //Condicion que indica si el brazo es el derecho pues se activa la animacion del brazo derecho, si no el izquierdo
        {
            if (Input.GetMouseButtonDown(1)) //Right Click
            {
                armAnimator.Play("RightPunch");
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0)) //Left Click
            {
                armAnimator.Play("LeftPunch");
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Breakeable")                                //Detecto si el objeto con el que se colisiona es capaz de romperse (Perdon por mi ingles)
        {
            Debug.Log("Empujo");
            Vector3 direction = other.transform.position - armsCenter.position; //Calculo el vector direccion de donde va a salir disparado el objeto
            if (other.GetComponent<Rigidbody>() == null)                        // Detecto si el objeto ajeno tenia un rigidbody, si no se ejecuta lo que hay dentro
            {
                Rigidbody rb = other.AddComponent<Rigidbody>();                 //Añado un rigidbody al objeto ajeno para poder empujarlo
                rb.AddForce(direction.x * forceMultiplayer, direction.y * forceMultiplayer + verticalPropulsion, direction.z * forceMultiplayer, ForceMode.Impulse);  //Formula para empujar el objeto ajeno
            }
        }
    }
}
