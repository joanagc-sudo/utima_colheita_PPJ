
using System.Collections;
using UnityEngine;

public class ControladorCeleiro : MonoBehaviour
{
    [Header("Personagens")]
    public RectTransform jorge;
    public Animator animacaoJorge;
    public Animator animacaoGalinha;

    [Header("Pontos de chegada")]
    public RectTransform pontoGalinha;
    public RectTransform pontoPapel;

    [Header("Objetos")]
    public GameObject papel;
    public GameObject diarioAmpliado;

    [Header("Configurações")]
    public float velocidadeJorge = 180f;
    public float tempoAnimacaoGalinha = 8.33f;

    private bool iniciou = false;

    void Start()
    {
        diarioAmpliado.SetActive(false);

        animacaoJorge.enabled = false;
        animacaoGalinha.enabled = false;

        StartCoroutine(ExecutarCutScene());
    }

    IEnumerator ExecutarCutScene()
    {
        if (iniciou) yield break;

        iniciou = true;

        // Jorge caminha até a galinha
        yield return StartCoroutine(
            CaminharAte(pontoGalinha)
        );

        // A galinha começa sua animação
        animacaoGalinha.enabled = true;
        Debug.Log("JORGE CHEGOU NA GALINHA!");
        animacaoGalinha.Play("GalinhaNormal", 0, 0f);

        // Aguarda a transformação terminar
        yield return new WaitForSeconds(tempoAnimacaoGalinha);

        // Jorge caminha até o papel
        yield return StartCoroutine(
            CaminharAte(pontoPapel)
        );

        // O papel do chão desaparece
        papel.SetActive(false);

        // O diário ampliado aparece
        diarioAmpliado.SetActive(true);

        Debug.Log("Jorge encontrou o diário!");
    }
    IEnumerator CaminharAte(RectTransform destino)
    {
        animacaoJorge.enabled = true;
        animacaoJorge.Play("JorgeAndandoDeCostas", 0, 0f);

        Debug.Log("JORGE COMEÇOU A CAMINHAR!");

        while (Vector3.Distance(jorge.position, destino.position) > 5f)
        {
            jorge.position = Vector3.MoveTowards(
                jorge.position,
                destino.position,
                velocidadeJorge * Time.deltaTime
            );

            yield return null;
        }

        jorge.position = destino.position;

        animacaoJorge.enabled = false;

        Debug.Log("JORGE CHEGOU AO DESTINO!");
    }
}