using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Leveling System")]
    public int[] objectExpPoints = new int[] {1, 2, 3};
    public int[] playerExpThresholds = new int[] {5, 10, 15};

    [Header("Object Vibration")]
    public float vibrationTime;
    public float vibrationScale;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
