using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmScript : MonoBehaviour
{
    private Animator armAnimator;
    public bool isRightArm;
    void Start()
    {
        armAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isRightArm)
        {
            if (Input.GetMouseButtonDown(1))
            {
                armAnimator.Play("RightPunch");
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                armAnimator.Play("LeftPunch");
            }
        }
        
    }
}
