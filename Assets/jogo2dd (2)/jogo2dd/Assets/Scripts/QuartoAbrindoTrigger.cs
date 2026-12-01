using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuartoAbrindoTrigger : MonoBehaviour
{
    public Animator portaAnimator;
    private bool jaAbriu = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !jaAbriu)
        {
            jaAbriu = true;

            if (portaAnimator != null)
            {
                portaAnimator.SetTrigger("QuartoAbrindo");
            }
        }
    }
}