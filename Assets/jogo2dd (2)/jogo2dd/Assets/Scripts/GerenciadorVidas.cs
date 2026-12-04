using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GerenciadorVidas : MonoBehaviour
{
    public static GerenciadorVidas instancia;

    // Se a referência se perder, procura o objeto na cena (inclusive desativado)
    public static GerenciadorVidas Instancia
    {
        get
        {
            if (instancia == null)
                instancia = FindFirstObjectByType<GerenciadorVidas>(FindObjectsInactive.Include);
            return instancia;
        }
    }

    public int vidasIniciais = 3;
    public int vidas;

    [Header("UI")]
    public TextMeshProUGUI textoVidas;   // opcional
    public Image[] coracoes;
    public Sprite coracaoCheio;
    public Sprite coracaoVazio;

    [Header("Debug")]
    public bool mostrarLogs = true;

    void Awake()
    {
        instancia = this;
        vidas = vidasIniciais;
        Log("Awake: vidas = " + vidas);
    }

    void OnEnable()
    {
        instancia = this;
    }

    void OnDestroy()
    {
        if (instancia == this)
            instancia = null;
    }

    void Start()
    {
        if (vidas <= 0)
            vidas = vidasIniciais;

        AtualizarUI();
    }

    // Retorna true se ainda restam corações
    public bool PerderVida()
    {
        Log("PerderVida chamado! Vidas antes: " + vidas);

        vidas--;
        if (vidas < 0) vidas = 0;
        AtualizarUI();
        return vidas > 0;
    }

    // Retorna true se recuperou, false se já estava cheio
    public bool GanharVida(int quantidade = 1)
    {
        if (vidas >= vidasIniciais)
            return false;

        vidas = Mathf.Min(vidas + quantidade, vidasIniciais);
        AtualizarUI();
        return true;
    }

    public void ZerarVidas()
    {
        Log("ZerarVidas chamado!");

        vidas = 0;
        AtualizarUI();
    }

    public void ResetarVidas()
    {
        Log("ResetarVidas chamado!");

        vidas = vidasIniciais;
        AtualizarUI();
    }

    void AtualizarUI()
    {
        if (textoVidas != null)
            textoVidas.text = "Vidas: " + vidas;

        for (int i = 0; i < coracoes.Length; i++)
        {
            if (coracoes[i] == null)
                continue;

            // Garante que o coração nunca fique escondido
            coracoes[i].gameObject.SetActive(true);
            coracoes[i].enabled = true;
            coracoes[i].color = Color.white;

            if (coracaoCheio != null && coracaoVazio != null)
            {
                coracoes[i].sprite = i < vidas ? coracaoCheio : coracaoVazio;
            }
            else
            {
                // Sem sprites configurados: esconde só a imagem
                coracoes[i].enabled = i < vidas;
            }
        }
    }

    void Log(string msg)
    {
        if (mostrarLogs)
            Debug.Log("[Vidas] " + msg, gameObject);
    }
}