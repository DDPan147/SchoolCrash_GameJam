using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class ReworkArmScript : MonoBehaviour
{

    private PlayerControl ThisPlayerControl;

    public PixelizeFeature screenPixelize;          //Variable que hace que la pantalla se pixele (Para acceder al valor: screenPixelize.settings.screenHeight)
    /*[Header("Brazos")]
    public GameObject LeftArm;
    public GameObject RightArm;*/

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

    private Player player;
    private GameManager gm;
    private SoundManager sm;
    private Animator armsAnimator;

    void Awake() => ThisPlayerControl = new PlayerControl();

    void Start()
    {
        player = FindObjectOfType<Player>();
        gm = FindObjectOfType<GameManager>();
        armsAnimator = GetComponent<Animator>();
        sm = FindObjectOfType<SoundManager>();
    }
    private void OnEnable()
    {

        ThisPlayerControl.Enable();

        ThisPlayerControl.PlayerInGame.LeftPunch.performed += OnLeftPunch;

        ThisPlayerControl.PlayerInGame.RightPunch.performed += OnRightPunch;
    }

    public void OnLeftPunch(InputAction.CallbackContext context)
    {
        armsAnimator.Play("Armature_SM_Left_Attack");
    }

    public void OnRightPunch(InputAction.CallbackContext context)
    {
        armsAnimator.Play("Armature_SM_Right_Attack_001");
        Invoke("PlayPunyetazoAlAire", 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Breakeable")                                //Detecto si el objeto con el que se colisiona es capaz de romperse (Perdon por mi ingles)
        {
            TryBreakBreakable(other);
        }
    }

    private void TryBreakBreakable(Collider other)
    {
        CancelInvoke();
        Breakable br = other.GetComponent<Breakable>();
        if (br.objectLevel <= player.playerLevel)                           /*Si el  player tiene el nivel necesario para romper el objeto, se rompe*/
        {

            GameObject broken = ReplaceWithBroken(other.GetComponent<Breakable>()); /* Se ha cambiado el objeto que se destruye. Ahora en vez de ser con el que se colisiona es el roto que se saca de la función */

            Vector3 direction = broken.transform.position - armsCenter.position; //Calculo el vector direccion de donde va a salir disparado el objeto
            if (broken.GetComponent<Rigidbody>() == null)                        // Detecto si el objeto ajeno tenia un rigidbody, si no se ejecuta lo que hay dentro
            {
                Rigidbody rb = broken.AddComponent<Rigidbody>();                 //Añado un rigidbody al objeto ajeno para poder empujarlo
                rb.AddForce(direction.x * forceMultiplayer, direction.y * forceMultiplayer + verticalPropulsion, direction.z * forceMultiplayer, ForceMode.Impulse);  //Formula para empujar el objeto ajeno
                StartCoroutine(Bosta(broken.gameObject));
            }
        }
        else           /* si el objeto no se puede romper, vibra un poco*/
        {
            br.StartVibrate();
            sm.Play("PunyetazoGolpe");
        }
    }

    private IEnumerator Bosta(GameObject obj)                                           //Funcion que hace que los objetos se separen del objeto padre y que exploten a la vez que se destruya al paso de un tiempo
    {
        PlayBrokenObjectSound();
        GameObject center = null;
        yield return new WaitForSeconds(timeUntilExplote);
        gm.Unpixelate();
        if (obj.transform.GetChild(0))
        {
            GameObject[] children = new GameObject[obj.transform.childCount];
            int childNumber = children.Length;
            for (int i = 0; i < childNumber; i++)                                       //Aqui se busca los hijos y se separa un centro para usarlo como objeto centro de la explosion
            {
                if (obj.transform.GetChild(0).name == "Center")
                {
                    center = obj.transform.GetChild(0).gameObject;
                    center.transform.parent = null;
                    continue;
                }
                children[i] = obj.transform.GetChild(0).gameObject;
                children[i].transform.parent = null;
            }
            if (center != null)
            {
                Rigidbody rb;
                for (int i = 1; i < childNumber; i++)                                   //Aqui se añade la fuerza de la explosion para que salgan volando
                {
                    rb = children[i - 1].AddComponent<Rigidbody>();
                    children[i - 1].AddComponent<BoxCollider>();
                    rb.velocity = obj.GetComponent<Rigidbody>().velocity;
                    rb.AddExplosionForce(explosionForce, center.transform.position, explosionRange, 5, ForceMode.Impulse);
                }
            }
            Destroy(obj);                                                                   //Por ultimo se destruye
            yield return new WaitForSeconds(5);

            for (int i = 0; i < childNumber; i++)
            {
                Destroy(children[i]);

            }
            Destroy(center);
        }

    }

    GameObject ReplaceWithBroken(Breakable other)
    {
        player.GetExpPoints(other.objectLevel);
        other.brokenObject.SetActive(true);
        other.brokenObject.transform.SetParent(other.transform.parent);
        Destroy(other.gameObject);

        return other.brokenObject;
    }

    void PlayPunyetazoAlAire()
    {
        int num = Random.Range(1, 3);
        sm.Play("PunyetazoAlAire" + num);
    }

    void PlayBrokenObjectSound()
    {
        int num = Random.Range(1, 6);
        sm.Play("ObjetoRompiendose" + num);
    }
}
