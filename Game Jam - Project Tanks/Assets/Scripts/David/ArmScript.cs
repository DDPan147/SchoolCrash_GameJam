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

    [Header("Ajustes de las Explosiones")]
    public float timeUntilExplote;               //Variable que indica el tiempo que tarda el objeto en explotar
    public float explosionRange;
    public float explosionForce;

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
            Vector3 direction = other.transform.position - armsCenter.position; //Calculo el vector direccion de donde va a salir disparado el objeto
            if (other.GetComponent<Rigidbody>() == null)                        // Detecto si el objeto ajeno tenia un rigidbody, si no se ejecuta lo que hay dentro
            {
                Rigidbody rb = other.AddComponent<Rigidbody>();                 //Añado un rigidbody al objeto ajeno para poder empujarlo
                rb.AddForce(direction.x * forceMultiplayer, direction.y * forceMultiplayer + verticalPropulsion, direction.z * forceMultiplayer, ForceMode.Impulse);  //Formula para empujar el objeto ajeno
                StartCoroutine(Bosta(other.gameObject));
            }
        }
    }

    private IEnumerator Bosta(GameObject obj)                                           //Funcion que hace que los objetos se separen del objeto padre y que exploten a la vez que se destruya al paso de un tiempo
    {
        GameObject center = null;
        yield return new WaitForSeconds(timeUntilExplote);
        if (obj.transform.GetChild(0))
        {
            GameObject[] children = new GameObject[obj.transform.childCount];
            int childNumber = children.Length;
            for (int i = 0; i < childNumber; i++)                                       //Aqui se busca los hijos y se separa un centro para usarlo como objeto centro de la explosion
            {
                if(obj.transform.GetChild(0).name == "Center")
                {
                    center = obj.transform.GetChild(0).gameObject;
                    center.transform.parent = null;
                    continue;
                }
                children[i] = obj.transform.GetChild(0).gameObject;
                children[i].transform.parent = null;
            }
            if(center != null)
            {
                Rigidbody rb;
                for (int i = 1; i < childNumber; i++)                                   //Aqui se añade la fuerza de la explosion para que salgan volando
                {
                    rb = children[i - 1].AddComponent<Rigidbody>();
                    rb.velocity = obj.GetComponent<Rigidbody>().velocity;
                    rb.AddExplosionForce(explosionForce, center.transform.position, explosionRange, 5, ForceMode.Impulse);
                }
            }
            Destroy(obj);                                                                   //Por ultimo se destruye
            yield return new WaitForSeconds(5);

            for (int i = 0;i < childNumber;i++)
            {
                Destroy(children[i]);
                
            }
            Destroy(center);
        }

    }
}
