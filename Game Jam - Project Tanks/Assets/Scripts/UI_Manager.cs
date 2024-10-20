using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MainMenuUIManager : MonoBehaviour
{
    public Animator BackgroundLore;
    public VideoPlayer VideoPong;
    public Animator PongPlay;

    private void Start()
    {
        VideoPong.Stop();
        FindObjectOfType<SoundManager>().Play("GameBoyTheme");
        
    }
    public void StartGame()
    {
        StartCoroutine("StartGameinTime");
        
        BackgroundLore.Play("Backgorund_Lore");

    }

    public void Apagaeljuego()
    {

        Application.Quit();
    }

    public void TextoLore1()
    {
        PongPlay.Play("VideoPLay");
;       VideoPong.Play();

    }

    IEnumerator StartGameinTime()
    {
        yield return new WaitForSeconds(38f);
        FindObjectOfType<SoundManager>().Stop("GameBoyTheme");

        StartCoroutine("LoadScena");
        
    }

    IEnumerator LoadScena()
    {
        yield return new WaitForSeconds(6);
        Destroy(VideoPong.gameObject);
        SceneManager.LoadScene("Level 1");
    }
}

