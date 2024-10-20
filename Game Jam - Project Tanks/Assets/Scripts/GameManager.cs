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

    [Header("ScreenPixelize")]
    public PixelizeFeature screenPixelize;          //Variable que hace que la pantalla se pixele (Para acceder al valor: screenPixelize.settings.screenHeight)
    [Space(10)]
    public int pixelationRate;
    public int pixelationTime;
    public int depixelationPunchRate;


    void Start()
    {
        StartCoroutine(Pixelate());
    }

    void Update()
    {
        
    }

    IEnumerator Pixelate()
    {
        while (screenPixelize.settings.screenHeight > 5) 
        {
            screenPixelize.settings.screenHeight -= pixelationRate;
            if(screenPixelize.settings.screenHeight < 5)
            {
                screenPixelize.settings.screenHeight = 5;
            }
            yield return new WaitForSeconds(pixelationTime);
        }       
    }

    public void Unpixelate()
    {
        screenPixelize.settings.screenHeight += depixelationPunchRate;
        if (screenPixelize.settings.screenHeight > 220)
        {
            screenPixelize.settings.screenHeight = 220;
        }
    }
}
