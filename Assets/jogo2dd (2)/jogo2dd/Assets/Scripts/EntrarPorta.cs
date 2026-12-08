using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EntrarPorta : MonoBehaviour
{
    [Header("Configuração da Fase")]
    public string nomeDaProximaFase = "Fase2";
    public AudioSource audioMonstro;
    public float tempoDeEspera = 3.0f;

    [Header("Texto da Cutscene")]
    public string textoCutscene = "que barulho mais estranho...";
    public int tamanhoFonte = 42;

    private bool ativou = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ativou) return;

        if (collision.CompareTag("Player"))
        {
            ativou = true;
            StartCoroutine(ExecutarCutscene(collision.gameObject));
        }
    }

    private IEnumerator ExecutarCutscene(GameObject player)
    {
        // 1. Trava a física e desativa os scripts da personagem
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        foreach (MonoBehaviour script in player.GetComponents<MonoBehaviour>())
        {
            script.enabled = false;
        }

        // 2. Pausa todos os outros áudios da fase para não ficarem por cima
        AudioSource[] todosAudios = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource src in todosAudios)
        {
            if (src != audioMonstro)
            {
                src.Pause();
            }
        }

        // 3. Cria o Canvas e o FundoPreto na frente de tudo
        GameObject canvasObj = new GameObject("CanvasTelaPreta");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject imgObj = new GameObject("FundoPreto");
        imgObj.transform.SetParent(canvasObj.transform, false);
        Image img = imgObj.AddComponent<Image>();
        img.color = Color.black;

        RectTransform fundoRect = img.GetComponent<RectTransform>();
        fundoRect.anchorMin = Vector2.zero;
        fundoRect.anchorMax = Vector2.one;
        fundoRect.offsetMin = Vector2.zero;
        fundoRect.offsetMax = Vector2.zero;

        // 4. Cria o texto centralizado dentro do FundoPreto
        GameObject textoObj = new GameObject("TextoCutscene");
        textoObj.transform.SetParent(imgObj.transform, false);

        RectTransform textoRect = textoObj.AddComponent<RectTransform>();
        textoRect.anchorMin = new Vector2(0.1f, 0.2f);
        textoRect.anchorMax = new Vector2(0.9f, 0.8f);
        textoRect.offsetMin = Vector2.zero;
        textoRect.offsetMax = Vector2.zero;

        TextMeshProUGUI tmpText = textoObj.AddComponent<TextMeshProUGUI>();
        tmpText.text = textoCutscene;
        tmpText.color = Color.white;
        tmpText.fontSize = tamanhoFonte;
        tmpText.alignment = TextAlignmentOptions.Center;

        // 5. Toca o som do monstro
        if (audioMonstro != null)
        {
            audioMonstro.Play();
        }

        // 6. Espera o tempo da cutscene e muda de cena
        yield return new WaitForSeconds(tempoDeEspera);
        SceneManager.LoadScene(nomeDaProximaFase);
    }
}