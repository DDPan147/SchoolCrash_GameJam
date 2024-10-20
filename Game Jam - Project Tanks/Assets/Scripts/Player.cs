using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement variables")]
    [SerializeField][Range(0, 10)] private float moveSpeed;
    [SerializeField][Range(0, 10)] private float turnSpeed;

    //Leveling System
    public int playerLevel;
    [SerializeField]private int currentExp;
    

    //Components & References
    private Rigidbody rb;

    private GameManager gm;

    private Vector3 MovementPlayer;

    private PlayerControl ThisPlayerControl;

    void Awake() => ThisPlayerControl = new PlayerControl();

    private void OnEnable()
    {
        ThisPlayerControl.Enable();

        ThisPlayerControl.PlayerInGame.Movement.performed += OnMovement;
        ThisPlayerControl.PlayerInGame.Movement.canceled += OnMovement;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gm = FindObjectOfType<GameManager>();
        playerLevel = 1;
    }

    public void FixedUpdate()
    {
        MoveAndRotate();
    }

    public void GetExpPoints(int typeIndex) //GetExpPoints se llama introduciéndole como parámetro de entrada el nivel del objeto que se ha destruido
    {
        currentExp += gm.objectExpPoints[typeIndex - 1]; //a la variable de experiencia actual se le suma el valor de puntos de cada uno de los niveles de objetos
        gm.RefreshPowerBar(currentExp);
        if(playerLevel < 4)
        {
            if (currentExp >= gm.playerExpThresholds[playerLevel - 1])  //si la experiencia actual supera el límite de experiencia del nivel, el jugador sube de nivel
            {
                playerLevel++;
            }
        }
    }

    void OnMovement(InputAction.CallbackContext context)
    {
        MovementPlayer = context.ReadValue<Vector3>();
    }

    public void MoveAndRotate()
    {
        rb.velocity = transform.forward * MovementPlayer.z * moveSpeed;
        transform.Rotate(new Vector3(0, MovementPlayer.x, 0) * turnSpeed);
    }

}
