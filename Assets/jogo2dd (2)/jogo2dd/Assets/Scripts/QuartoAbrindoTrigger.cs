
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuartoAbrindoTrigger : MonoBehaviour
{
    [Header("Porta")]
    public Animator portaAnimator;

    [Header("Transição")]
    public GameObject telaTransicao;
    public AudioSource somMonstro;
    public float tempoParaMostrarTela = 2f;
    public float tempoNaTela = 4f;

    public string nomeDaFase2 = "Fase2";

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

            StartCoroutine(EntrarNaFase2());
        }
    }

    IEnumerator EntrarNaFase2()
    {
        // Espera a porta abrir e Jorge passar
        yield return new WaitForSeconds(tempoParaMostrarTela);

        // Mostra a tela preta
        telaTransicao.SetActive(true);

        // Toca o som do monstro
        if (somMonstro != null)
        {
            somMonstro.Play();
        }

        // Aguarda o texto e o som
        yield return new WaitForSeconds(tempoNaTela);

        // Carrega a Fase 2
        SceneManager.LoadScene(nomeDaFase2);
    }
}
