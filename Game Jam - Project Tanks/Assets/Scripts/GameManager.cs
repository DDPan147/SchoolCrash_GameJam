using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Leveling System")]
    public int[] objectExpPoints = new int[] {1, 2, 3};
    public int[] playerExpThresholds = new int[] {5, 10, 15};
    public int[] playerExpThresholdsTransformed = new int[3];

    [Header("Object Vibration")]
    public float vibrationTime;
    public float vibrationScale;

    [Header("ScreenPixelize")]
    public PixelizeFeature screenPixelize;          //Variable que hace que la pantalla se pixele (Para acceder al valor: screenPixelize.settings.screenHeight)
    [Space(10)]
    public int pixelationRate;
    public int pixelationTime;
    public int depixelationPunchRate;

    [Header("UI")]
    [SerializeField]private Image powerBarFill;


    void Start()
    {
        StartCoroutine(Pixelate());
        playerExpThresholdsTransformed[0] = playerExpThresholds[0];
        playerExpThresholdsTransformed[1] = playerExpThresholds[1] - playerExpThresholds[0];
        playerExpThresholdsTransformed[2] = playerExpThresholds[2] - playerExpThresholds[1] - playerExpThresholds[0];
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

    public void RefreshPowerBar(int exp)
    {
        float fillAmount = 0;

        
        float level1Points = 0;
        float level2Points = 0;
        float level3Points = 0;
        for(int i  = 0; i < exp; i++)
        {
            if(i < playerExpThresholds[0])
            {
                fillAmount += 1.0f / (playerExpThresholdsTransformed[0] * 2.9887f);
                level1Points++;
            }
            else if (i >= playerExpThresholds[0] && i < playerExpThresholds[1])
            {
                fillAmount += 1.0f / (playerExpThresholdsTransformed[1] * 2.7142f);
                level2Points++;
            }
            else if (i >= playerExpThresholds[1] && i < playerExpThresholds[2])
            {
                fillAmount += 1.0f / (playerExpThresholdsTransformed[2] * 3.3670f);
                level3Points++;
            }

        }

        powerBarFill.fillAmount = fillAmount;
        Debug.Log("Level 1 points: " + level1Points);
        Debug.Log("Level 2 points: " + level2Points);
        Debug.Log("Level 3 points: " + level3Points);
    }
}
