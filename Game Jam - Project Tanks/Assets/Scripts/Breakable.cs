using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Breakable : MonoBehaviour
{
    public int objectLevel;
    public GameObject brokenObject;

    public float vibrateScale = 0.1f;

    public void StartVibrate(float maxTime)
    {
        StopAllCoroutines();
        StartCoroutine(Vibrate(maxTime));
    }
    IEnumerator Vibrate(float time)
    {
        Vector3 originalPosition = transform.position;

        float timeInterval = Time.deltaTime;

        float elapsedTime = 0;

        while(elapsedTime < time) 
        {
            float x = originalPosition.x + Random.Range(-vibrateScale, vibrateScale);
            float y = originalPosition.y + Random.Range(-vibrateScale, vibrateScale);
            float z = originalPosition.z + Random.Range(-vibrateScale, vibrateScale);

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
