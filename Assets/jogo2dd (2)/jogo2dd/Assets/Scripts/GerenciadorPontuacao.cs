using UnityEngine;
using TMPro;

public class GerenciadorPontuacao : MonoBehaviour
{
    public static GerenciadorPontuacao instancia;

    [Header("UI")]
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI textoResumo;   // opcional: resumo no fim da fase

    [Header("Ações")]
    public int pontosItem = 10;
    public int pontosPista = 40;
    public int pontosCheckpoint = 50;
    public int pontosConcluirFase = 75;

    [Header("Bônus de fim de fase")]
    public int bonusSemMorrer = 20;
    public int bonusVidaCheia = 50;
    public int bonusTodosItens = 20;

    [Header("Penalidades (valores positivos)")]
    public int penalidadeDano = 20;
    public int penalidadeZonaMortal = 100;
    public int penalidadeMorrer = 100;

    [Header("Estado")]
    public int pontos;

    private int mortes;
    private int itensColetados;
    private int itensTotais;
    private bool faseConcluida;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        // Conta quantos itens (tag "coins") existem na fase
        itensTotais = GameObject.FindGameObjectsWithTag("coins").Length;
        AtualizarUI();
    }

    // ---------- Núcleo ----------
    public void Adicionar(int valor)
    {
        pontos += valor;
        if (pontos < 0) pontos = 0;   // não deixa ficar negativo
        AtualizarUI();
    }

    void AtualizarUI()
    {
        if (textoPontos != null)
            textoPontos.text = "Pontos: " + pontos;
    }

    // ---------- Ações ----------
    public void ColetarItem()
    {
        itensColetados++;
        Adicionar(pontosItem);
    }

    public void EncontrarPista() { Adicionar(pontosPista); }
    public void AtivarCheckpoint() { Adicionar(pontosCheckpoint); }

    // ---------- Penalidades ----------
    public void LevarDano()
    {
        Adicionar(-penalidadeDano);
    }

    public void ZonaMortal()
    {
        mortes++;
        Adicionar(-penalidadeZonaMortal);
    }

    public void Morrer()
    {
        mortes++;
        Adicionar(-penalidadeMorrer);
    }

    // ---------- Fim de fase ----------
    public void ConcluirFase()
    {
        if (faseConcluida)
            return;

        Debug.Log("ConcluirFase chamado!");
        // ... resto igual
        if (faseConcluida)
            return;

        faseConcluida = true;

        int total = pontosConcluirFase;
        string resumo = "Fase concluída: +" + pontosConcluirFase;

        if (mortes == 0)
        {
            total += bonusSemMorrer;
            resumo += "\nSem morrer: +" + bonusSemMorrer;
        }

        if (GerenciadorVidas.instancia != null &&
            GerenciadorVidas.instancia.vidas >= GerenciadorVidas.instancia.vidasIniciais)
        {
            total += bonusVidaCheia;
            resumo += "\nVida cheia: +" + bonusVidaCheia;
        }

        if (itensTotais > 0 && itensColetados >= itensTotais)
        {
            total += bonusTodosItens;
            resumo += "\nTodos os itens: +" + bonusTodosItens;
        }

        Adicionar(total);
        resumo += "\n\nTotal: " + pontos;

        if (textoResumo != null)
        {
            textoResumo.gameObject.SetActive(true);
            textoResumo.text = resumo;
        }

        Debug.Log(resumo);

    }
}