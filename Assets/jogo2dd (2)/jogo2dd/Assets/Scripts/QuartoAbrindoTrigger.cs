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
        yield return new WaitForSeconds(tempoParaMostrarTela);

        if (telaTransicao != null)
        {
            telaTransicao.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Tela de transição não foi atribuída!");
        }

        if (somMonstro != null)
        {
            somMonstro.Play();
        }

        yield return new WaitForSeconds(tempoNaTela);

        SceneManager.LoadScene(nomeDaFase2);
    }
}