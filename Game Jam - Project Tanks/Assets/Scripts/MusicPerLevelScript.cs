using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPerLevelScript : MonoBehaviour
{
    public SoundManager Audio_Manager;
    private bool IntroDone = false;
    public int LevelPlayer;

    // Start is called before the first frame update
    void Start()
    {
        Audio_Manager = FindObjectOfType<SoundManager>();

        Audio_Manager.Play("MADNESS (WithIntro)");
        StartCoroutine("MADNESINTRO");
    }

    private void FixedUpdate()
    {
        if (IntroDone && LevelPlayer == 1)
        {
            Audio_Manager.Stop("MADNESS (WithIntro)");
            Audio_Manager.Play("MADNESS");
        }
        else if(IntroDone && LevelPlayer == 2)
        {
            Audio_Manager.Stop("MADNESS");
            Audio_Manager.Play("MADNESS V2");
        }
        else if (IntroDone && LevelPlayer == 3)
        {
            Audio_Manager.Stop("MADNESS V2");
            Audio_Manager.Play("MADNESS V3");
        }


    }

    IEnumerator MADNESINTRO()
    {
        yield return new WaitForSeconds(83f);
        IntroDone = true;

    }

}
