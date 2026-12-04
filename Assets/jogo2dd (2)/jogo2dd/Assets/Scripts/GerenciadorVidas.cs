using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GerenciadorVidas : MonoBehaviour
{
    public static GerenciadorVidas instancia;

    public int vidasIniciais = 3;
    public int vidas;
    public TextMeshProUGUI textoVidas;   // opcional
    public Image[] coracoes;
    public Sprite coracaoCheio;
    public Sprite coracaoVazio;
    void Awake()
    {
        instancia = this;
        vidas = vidasIniciais;
    }

    void Start()
    {
        AtualizarUI();
    }

    // Retorna true se ainda restam corações
    public bool PerderVida()
    {
        vidas--;
        if (vidas < 0) vidas = 0;
        AtualizarUI();
        return vidas > 0;
    }

    // Retorna true se recuperou um coração, false se já estava cheio
    public bool GanharVida(int quantidade = 1)
    {
        if (vidas >= vidasIniciais)
            return false;

        vidas = Mathf.Min(vidas + quantidade, vidasIniciais);
        AtualizarUI();
        return true;
    }

    public void ResetarVidas()
    {
        vidas = vidasIniciais;
        AtualizarUI();
    }

    void AtualizarUI()
    {
        if (textoVidas != null)
            textoVidas.text = "Vidas: " + vidas;

        for (int i = 0; i < coracoes.Length; i++)
        {
            if (coracoes[i] != null)
                coracoes[i].sprite = i < vidas ? coracaoCheio : coracaoVazio;
        }
    }

    // Zera todos os corações (retorna false sempre)
    public void ZerarVidas()
    {
        vidas = 0;
        AtualizarUI();
    }
}