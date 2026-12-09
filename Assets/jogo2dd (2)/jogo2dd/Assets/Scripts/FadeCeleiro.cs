using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeCeleiro : MonoBehaviour
{
    public Image telaPreta;

    [Header("Abertura da Cutscene")]
    public float tempoEspera = 0.2f;
    public float duracaoFade = 0.2f;

    void Start()
    {
        telaPreta.gameObject.SetActive(true);

        Color cor = telaPreta.color;
        cor.a = 1f;
        telaPreta.color = cor;

        StartCoroutine(AbrirCena());
    }

    IEnumerator AbrirCena()
    {
        yield return new WaitForSeconds(tempoEspera);

        float tempo = 0f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            Color cor = telaPreta.color;
            cor.a = Mathf.Lerp(1f, 0f, tempo / duracaoFade);
            telaPreta.color = cor;

            yield return null;
        }

        Color final = telaPreta.color;
        final.a = 0f;
        telaPreta.color = final;

        telaPreta.gameObject.SetActive(false);
    }
}