using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUIManager : MonoBehaviour
{
    public Animator BackgroundLore;
    public Animator TextLore1;
    public Animator TextLore2;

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
        TextLore1.Play("TextoLore1");
    }
    public void TextoLore2()
    {
        TextLore2.Play("TextoLore2");
    }

    IEnumerator StartGameinTime()
    {
        yield return new WaitForSeconds(14);
        SceneManager.LoadScene("Level 1");
    }

}

