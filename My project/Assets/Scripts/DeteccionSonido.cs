using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Microfono1 : MonoBehaviour
{
    private AudioSource audioSource;
    private AudioClip audioMicrophone;

    private Rigidbody rb;

    public int tiempoGrabacion = 1;
    public int frecuencia = 44100;

    [Range(0.0f, 1.0f)]
    public float nivelMedia = 0f;

    [Range(0.0f, 1.0f)]
    public float umbral = 0.5f;

    float[] audioGrabado;
    const int longitud = 512;

    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        audioMicrophone = Microphone.Start(null, true, tiempoGrabacion, frecuencia);
        audioSource.clip = audioMicrophone;
        //audioSource.Play();
        audioGrabado = new float[longitud];

    }

    void Update()
    {
        //Recopilando el array del float con lo último grabado del telefono
        int posicionInicial = Microphone.GetPosition(null) - longitud;

        //En caso que su posicion sea menor a 0, aumenta en lo que tarda en grabar el microfono cada vez que se cumpla la condicion
        if (posicionInicial < 0)
        {
            posicionInicial += (tiempoGrabacion * frecuencia);
        }
        audioMicrophone.GetData(audioGrabado, posicionInicial);



        //Recorrer los datos
        for (int i = 0; i < audioGrabado.Length; i++)
        {
            //Quedarme solo con el volumen (positivo)
            float actualSample = Mathf.Abs(audioGrabado[i]);
            //Voy calculando la "media" de todo el array (envolvente)
            nivelMedia += actualSample;
        }
        //Calculo final de la media
        nivelMedia /= audioGrabado.Length;

        //Si la media es superior a la del umbral se activa la condicion
        if (nivelMedia > umbral)
        {
            //Si detecto ruido el objeto se empuja hacia arriba
            rb.AddForce(Vector3.up * 10);
        }

    }
}
