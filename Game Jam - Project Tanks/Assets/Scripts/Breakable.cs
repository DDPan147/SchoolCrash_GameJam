using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Breakable : MonoBehaviour
{
    public int objectLevel;
    public GameObject brokenObject;
    private GameManager gm;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
    }
    public void StartVibrate()
    {
        if(gm == null)
        {
            gm = FindObjectOfType<GameManager>();
        }
        StopAllCoroutines();
        StartCoroutine(Vibrate(gm.vibrationTime));
    }
    IEnumerator Vibrate(float time)
    {
        float timeInterval = Time.deltaTime;

        float elapsedTime = 0;

        while(elapsedTime < time) 
        {
            float x = originalPosition.x + Random.Range(-gm.vibrationScale, gm.vibrationScale);
            float y = originalPosition.y + Random.Range(-gm.vibrationScale, gm.vibrationScale);
            float z = originalPosition.z + Random.Range(-gm.vibrationScale, gm.vibrationScale);

            transform.position = new Vector3(x, y, z);
            elapsedTime += timeInterval;
            yield return new WaitForSeconds(timeInterval);
        }
        if(elapsedTime >= time) 
        {
            transform.position = originalPosition;
        }
    }
}
