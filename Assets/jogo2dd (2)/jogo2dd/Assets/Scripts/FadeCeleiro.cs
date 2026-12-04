
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeCutSceneCeleiro : MonoBehaviour
{
    public Image telaPreta;

    [Header("Abertura da Cutscene")]
    public float tempoEspera = 1.5f;
    public float duracaoFade = 3f;

    [Header("Final da Cutscene")]
    public float duracaoFadeFinal = 2f;
    public string nomeCenaJogo = "Fase3";

    private bool cutsceneFinalizada = false;

    void Start()
    {
        // Começa com a tela totalmente preta
        telaPreta.gameObject.SetActive(true);

        Color cor = telaPreta.color;
        cor.a = 1f;
        telaPreta.color = cor;

        StartCoroutine(AbrirCena());
    }

    IEnumerator AbrirCena()
    {
        // Aguarda antes de revelar o celeiro
        yield return new WaitForSeconds(tempoEspera);

        float tempo = 0f;

        // Faz a tela preta desaparecer lentamente
        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            float transparencia = Mathf.Lerp(
                1f, 0f, tempo / duracaoFade
            );

            Color cor = telaPreta.color;
            cor.a = transparencia;
            telaPreta.color = cor;

            yield return null;
        }

        Color final = telaPreta.color;
        final.a = 0f;
        telaPreta.color = final;

        telaPreta.gameObject.SetActive(false);
    }

    // Chamar quando a cutscene terminar
    public void FinalizarCutScene()
    {
        if (cutsceneFinalizada)
            return;

        cutsceneFinalizada = true;

        StartCoroutine(FecharCena());
    }

    IEnumerator FecharCena()
    {
        // Mostra novamente a tela preta
        telaPreta.gameObject.SetActive(true);

        Color cor = telaPreta.color;
        cor.a = 0f;
        telaPreta.color = cor;

        float tempo = 0f;

        // Escurece a tela lentamente
        while (tempo < duracaoFadeFinal)
        {
            tempo += Time.deltaTime;

            float transparencia = Mathf.Lerp(
                0f, 1f, tempo / duracaoFadeFinal
            );

            cor = telaPreta.color;
            cor.a = transparencia;
            telaPreta.color = cor;

            yield return null;
        }

        cor = telaPreta.color;
        cor.a = 1f;
        telaPreta.color = cor;

        // Carrega a fase jogável
        SceneManager.LoadScene(nomeCenaJogo);
    }
}

