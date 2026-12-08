
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CenaFinal : MonoBehaviour
{
    [Header("Elementos da tela")]
    public Image TelaPreta;
    public TMP_Text TextoHistoria;
    public TMP_Text TextoCreditos;
    public TMP_Text TextoFinal;

    [Header("Área dos créditos")]
    public RectTransform creditosRect;

    [Header("Fade inicial")]
    public float tempoEspera = 1.5f;
    public float duracaoFadeInicial = 3f;
    public float tempoAntesHistoria = 0.5f;

    [Header("Fade da história e créditos")]
    public float velocidadeFade = 1f;

    [Header("Rolagem dos créditos")]
    public float posicaoInicialY = -600f;
    public float posicaoFinalY = 2500f;
    public float velocidadeCreditos = 50f;

    [Header("Tempos")]
    public float velocidadeDigitacao = 0.04f;
    public float tempoFraseFinal = 4f;

    [Header("Cena do menu")]
    public string nomeCenaMenu = "MenuInicial";

    private string[] historia =
    {
        "Após uma batalha intensa, Jorge finalmente consegue derrotar o Faminto utilizando seu machado.",

        "Porém, com a criatura derrotada, algo ainda parecia errado.",

        "O silêncio tomou conta da caverna, mas os sinais da infecção continuavam presentes.",

        "Jorge percebe que aquele monstro era apenas parte de algo muito maior.",

        "O pacto realizado pelo fazendeiro ainda não havia sido desfeito, e a origem de toda aquela contaminação permanecia um mistério.",

        "Determinado a descobrir a verdade, Jorge decide retornar à superfície e confrontar aquele que estava por trás de tudo.",

        "Mas a fazenda ainda escondia segredos que ele jamais poderia imaginar..."
    };

    private int indiceHistoria = 0;

    private bool digitando = false;
    private bool aguardandoClique = false;
    private bool pularDigitacao = false;
    private bool avancarHistoria = false;
    private bool dialogoAtivo = false;

    void Start()
    {
        StartCoroutine(ExecutarFinal());
    }

    void Update()
    {
        if (!dialogoAtivo)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (digitando)
            {
                pularDigitacao = true;
            }
            else if (aguardandoClique)
            {
                avancarHistoria = true;
            }
        }
    }

    IEnumerator ExecutarFinal()
    {
        // COMEÇA COM A TELA PRETA
        TelaPreta.gameObject.SetActive(true);

        Color cor = TelaPreta.color;
        cor.a = 1f;
        TelaPreta.color = cor;

        TextoHistoria.gameObject.SetActive(false);
        TextoHistoria.text = "";

        TextoCreditos.gameObject.SetActive(false);
        TextoFinal.gameObject.SetActive(false);

        // AGUARDA ANTES DE REVELAR A CENA
        yield return new WaitForSeconds(tempoEspera);

        // FADE IN: REVELA O CENÁRIO
        float tempo = 0f;

        while (tempo < duracaoFadeInicial)
        {
            tempo += Time.deltaTime;

            float transparencia = Mathf.Lerp(
                1f, 0f, tempo / duracaoFadeInicial
            );

            cor = TelaPreta.color;
            cor.a = transparencia;
            TelaPreta.color = cor;

            yield return null;
        }

        cor = TelaPreta.color;
        cor.a = 0f;
        TelaPreta.color = cor;

        TelaPreta.gameObject.SetActive(false);

        // DEIXA O CENÁRIO APARECER UM POUCO
        yield return new WaitForSeconds(tempoAntesHistoria);

        // COBRE O CENÁRIO NOVAMENTE
        TelaPreta.gameObject.SetActive(true);

        cor = TelaPreta.color;
        cor.a = 0f;
        TelaPreta.color = cor;

        yield return StartCoroutine(FadeTela(0f, 1f));

        // COMEÇA A HISTÓRIA
        TextoHistoria.gameObject.SetActive(true);
        dialogoAtivo = true;

        while (indiceHistoria < historia.Length)
        {
            yield return StartCoroutine(
                DigitarTexto(historia[indiceHistoria])
            );

            aguardandoClique = true;
            avancarHistoria = false;

            while (!avancarHistoria)
                yield return null;

            aguardandoClique = false;
            indiceHistoria++;
        }

        dialogoAtivo = false;

        // PREPARA OS CRÉDITOS
        TextoHistoria.gameObject.SetActive(false);
        TextoCreditos.gameObject.SetActive(true);

        creditosRect.anchoredPosition = new Vector2(
            creditosRect.anchoredPosition.x,
            posicaoInicialY
        );

        // REVELA OS CRÉDITOS
        yield return StartCoroutine(FadeTela(1f, 0f));

        // SOBE OS CRÉDITOS
        while (creditosRect.anchoredPosition.y < posicaoFinalY)
        {
            Vector2 posicao = creditosRect.anchoredPosition;

            posicao.y += velocidadeCreditos * Time.deltaTime;

            creditosRect.anchoredPosition = posicao;

            yield return null;
        }

        // ESCURECE A TELA
        yield return StartCoroutine(FadeTela(0f, 1f));

        TextoCreditos.gameObject.SetActive(false);

        // MOSTRA A FRASE FINAL
        TextoFinal.gameObject.SetActive(true);

        cor = TextoFinal.color;
        cor.a = 0f;
        TextoFinal.color = cor;

        yield return StartCoroutine(FadeTextoFinal());

        yield return new WaitForSeconds(tempoFraseFinal);

        SceneManager.LoadScene(nomeCenaMenu);
    }

    IEnumerator DigitarTexto(string fala)
    {
        digitando = true;
        pularDigitacao = false;

        TextoHistoria.text = "";

        foreach (char letra in fala)
        {
            if (pularDigitacao)
            {
                TextoHistoria.text = fala;
                break;
            }

            TextoHistoria.text += letra;

            yield return new WaitForSeconds(velocidadeDigitacao);
        }

        digitando = false;
        pularDigitacao = false;
    }

    IEnumerator FadeTela(float inicio, float fim)
    {
        float tempo = 0f;
        Color cor = TelaPreta.color;

        while (tempo < velocidadeFade)
        {
            tempo += Time.deltaTime;

            cor.a = Mathf.Lerp(inicio, fim, tempo / velocidadeFade);
            TelaPreta.color = cor;

            yield return null;
        }

        cor.a = fim;
        TelaPreta.color = cor;
    }

    IEnumerator FadeTextoFinal()
    {
        float tempo = 0f;
        Color cor = TextoFinal.color;

        while (tempo < velocidadeFade)
        {
            tempo += Time.deltaTime;

            cor.a = Mathf.Lerp(0f, 1f, tempo / velocidadeFade);
            TextoFinal.color = cor;

            yield return null;
        }

        cor.a = 1f;
        TextoFinal.color = cor;
    }
}
