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
        SceneManager.LoadScene("Level 1");
    }

}

