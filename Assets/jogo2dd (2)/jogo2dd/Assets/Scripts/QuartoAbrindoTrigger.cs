using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuartoAbrindoTrigger : MonoBehaviour
{
    public Animator portaAnimator;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            portaAnimator.SetTrigger("QuartoAbrindo");

            // Desativa este gatilho para a animação não rodar duas vezes
            this.enabled = false;
        }
    }
}
