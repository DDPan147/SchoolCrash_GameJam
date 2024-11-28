using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Microfono1 : MonoBehaviour
{

    [SerializeField]private TMP_Text text;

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

    [Range(5.0f, 60.0f)]
    public float frecuenciaDePitido;

    bool sampleActual;
    bool sampleAnterior;
    int contadorSamples;
    int contadorSamplesConvertido;
    [SerializeField]List<int> historiaContadorSamples = new List<int>();
    public string puntosYRayas;

    public string fraseFinal;

    public string caracter;

    [System.Serializable]
    public struct alfabetoMorse
    {
        public string morse;
        public char letra;
    }
    public alfabetoMorse[] alfabeto;
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        audioMicrophone = Microphone.Start(null, true, tiempoGrabacion, frecuencia);
        audioSource.clip = audioMicrophone;
        //audioSource.Play();
        audioGrabado = new float[longitud];
        contadorSamples = 0;
        puntosYRayas = string.Empty;
        fraseFinal = string.Empty;
    }

    void Update()
    {
        //Muestra el array de letras obtenidas en pantalla
        text.text = fraseFinal;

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

            //Rellenamos el array de crestas con true o false dependiendo de su intensidad
        }
        
        //Calculo final de la media
        nivelMedia /= audioGrabado.Length;

        //Si la media es superior a la del umbral se activa la condicion
        if (nivelMedia > umbral)
        {
            CheckSampleActual(true);
        }
        else
        {
            CheckSampleActual(false);
        }

    }

    void CheckSampleActual(bool sample)
    {
        sampleActual = sample;

        if (sampleActual && sampleAnterior)
        {
            contadorSamples++;
            contadorSamplesConvertido = Mathf.RoundToInt(contadorSamples * frecuenciaDePitido / 5);
        }
        else if (sampleActual && !sampleAnterior) 
        {
            historiaContadorSamples.Add(contadorSamplesConvertido);
            if (50 < contadorSamplesConvertido && contadorSamplesConvertido < 140)
            {
                puntosYRayas += "";
            }
            else if (170 < contadorSamplesConvertido && contadorSamplesConvertido < 500)
            {
                puntosYRayas += " "; CharacterConverter();
            }
            else if (700 < contadorSamplesConvertido && contadorSamplesConvertido < 900)
            {
                puntosYRayas += "/"; CharacterConverter();
            }
            contadorSamples = 0;
            //CancelInvoke();
        }
        else if (!sampleActual && sampleAnterior)
        {
            historiaContadorSamples.Add(contadorSamplesConvertido);
            if (50 < contadorSamplesConvertido && contadorSamplesConvertido < 150)
            {
                puntosYRayas += "·";
            }
            else if (170 < contadorSamplesConvertido && contadorSamplesConvertido < 500)
            {
                puntosYRayas += "_";
            }
            contadorSamples = 0;
            //Invoke("CharacterConverter", 4.0f);
        }
        else if (!sampleActual && !sampleAnterior)
        {
            contadorSamples++;
            contadorSamplesConvertido = Mathf.RoundToInt(contadorSamples * frecuenciaDePitido / 5);
            if (contadorSamplesConvertido >= 1000 && puntosYRayas != string.Empty)
            {
                CharacterConverter();
                AlphabethChecker();
            }
        }

        sampleAnterior = sampleActual;
    }

    void CharacterConverter()
    {
        char[] ArrayCaracteres = puntosYRayas.ToCharArray();
        caracter = string.Empty;

        foreach (char C in ArrayCaracteres)
        {
            if(C == ' ')
            {
                AlphabethChecker();
            }
            else if(C == '/')
            {
                AlphabethChecker();
                fraseFinal += " ";
            }
            else
            {
                caracter += char.ToString(C);
            }
        }
    }

    void AlphabethChecker()
    {
        foreach (alfabetoMorse a in alfabeto)
        {
            if (a.morse == caracter)
            {
                fraseFinal += a.letra;
                caracter = string.Empty;
                puntosYRayas = string.Empty;
                break;
            }
        }
        if(caracter !=  string.Empty)
        {
            Debug.LogError("Letter not found!");
            caracter = string.Empty;
            puntosYRayas = string.Empty;
        }
    }


}
