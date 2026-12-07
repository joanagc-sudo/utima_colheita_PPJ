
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
        if (iniciou)
            yield break;

        iniciou = true;

        // 1. Jorge caminha de costas até a galinha
        yield return StartCoroutine(
            CaminharAte(pontoGalinha, "JorgeAndandoDeCostas")
        );

        Debug.Log("JORGE CHEGOU NA GALINHA!");

        // 2. A galinha começa a animação e se transforma
        animacaoGalinha.enabled = true;
        animacaoGalinha.Play("GalinhaNormal", 0, 0f);

        Debug.Log("A GALINHA COMECOU A TRANSFORMACAO!");

        // 3. Aguarda a animação da galinha terminar
        yield return new WaitForSeconds(tempoAnimacaoGalinha);

        // 4. Jorge caminha de lado até o papel
        yield return StartCoroutine(
            CaminharAte(pontoPapel, "JorgeAndandoDeLado")
        );

        Debug.Log("JORGE CHEGOU AO PAPEL!");

        // 5. O papel desaparece
        papel.SetActive(false);

        // 6. O diário ampliado aparece
        diarioAmpliado.SetActive(true);

        Debug.Log("JORGE ENCONTROU O DIARIO!");
    }

    IEnumerator CaminharAte(RectTransform destino, string nomeAnimacao)
    {
        // Ativa a animação escolhida
        animacaoJorge.enabled = true;
        animacaoJorge.Play(nomeAnimacao, 0, 0f);

        Debug.Log("JORGE COMECOU A CAMINHAR: " + nomeAnimacao);

        // Move Jorge até o ponto de chegada
        while (Vector3.Distance(jorge.position, destino.position) > 5f)
        {
            jorge.position = Vector3.MoveTowards(
                jorge.position,
                destino.position,
                velocidadeJorge * Time.deltaTime
            );

            yield return null;
        }

        // Garante que Jorge pare exatamente no destino
        jorge.position = destino.position;

        // Para a animação
        animacaoJorge.enabled = false;
    }
}
