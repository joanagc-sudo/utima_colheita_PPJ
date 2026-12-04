using System.Collections;
using UnityEngine;
using TMPro;

public class Saude : MonoBehaviour
{
    public bool morto;
    public int saude = 100;

    [Header("Pontos ao derrotar (só inimigos)")]
    public int pontosAoDerrotar = 20;   // galinha 20 | pré-boss 100 | boss final 200

    [Header("Tela de morte")]
    public GameObject painelMorte;      // NÃO pode ser pai dos corações nem do gerenciador
    public TextMeshProUGUI textoMorte;

    [Header("Invulnerabilidade (só Player)")]
    public float tempoInvulneravel = 1f;
    private bool invulneravel;

    [Header("Debug")]
    public bool mostrarLogs = true;

    private Animator animator;
    private Rigidbody2D rb;
    private Controle controle;
    private SpriteRenderer sprite;

    private Vector3 posicaoInicial;

    void Start()
    {
        morto = false;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        controle = GetComponent<Controle>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        posicaoInicial = transform.position;
    }

    // DANO NORMAL (inimigos, tiros...)
    public void dano(int x)
    {
        if (morto)
            return;

        if (CompareTag("Player"))
        {
            if (invulneravel)
                return;

            Log("Player levou dano. Origem: veja a pilha abaixo");

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.LevarDano();

            bool aindaTemVidas = PerderCoracao();

            if (aindaTemVidas)
                StartCoroutine(Invulnerabilidade());
            else
                morrer();

            return;
        }

        // Inimigos
        saude -= x;
        Debug.Log(gameObject.name + " Vida: " + saude);

        if (saude <= 0)
            morrer();
    }

    // DANO INSTANTÂNEO (zona mortal)
    public void danoMax()
    {
        if (morto)
            return;

        if (CompareTag("Player"))
        {
            Log("danoMax chamado no Player (zona mortal?)");

            if (GerenciadorVidas.Instancia != null)
                GerenciadorVidas.Instancia.ZerarVidas();

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.ZonaMortal();

            morrer(false);
            return;
        }

        saude = 0;
        morrer();
    }

    // Retorna true se ainda restam corações
    bool PerderCoracao()
    {
        GerenciadorVidas g = GerenciadorVidas.Instancia;

        if (g == null)
        {
            Debug.LogError("GerenciadorVidas não está na cena!");
            return false;   // sem gerenciador, a Gina morre (não fica imortal)
        }

        return g.PerderVida();
    }

    IEnumerator Invulnerabilidade()
    {
        invulneravel = true;

        float tempo = 0f;
        while (tempo < tempoInvulneravel)
        {
            if (sprite != null)
                sprite.enabled = !sprite.enabled;

            yield return new WaitForSeconds(0.1f);
            tempo += 0.1f;
        }

        if (sprite != null)
            sprite.enabled = true;

        invulneravel = false;
    }

    // MORTE
    void morrer(bool penalizar = true)
    {
        morto = true;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
            animator.SetTrigger("Morte");

        if (CompareTag("Player"))
        {
            if (penalizar && GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.Morrer();

            mostrarTelaMorte();
            StartCoroutine(reiniciarNoCheckpoint());
        }
        else
        {
            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.Adicionar(pontosAoDerrotar);

            StartCoroutine(destruirInimigo());
        }
    }

    void mostrarTelaMorte()
    {
        if (painelMorte != null)
            painelMorte.SetActive(true);

        if (textoMorte != null)
            textoMorte.text = "VOCÊ MORREU";
    }

    // RENASCIMENTO NO CHECKPOINT
    IEnumerator reiniciarNoCheckpoint()
    {
        yield return new WaitForSeconds(2f);

        Vector3 destino = Checkpoint.TemCheckpoint
            ? Checkpoint.PosicaoRespawn
            : posicaoInicial;

        if (rb != null)
        {
            rb.simulated = true;
            rb.position = new Vector2(destino.x, destino.y);
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        transform.position = destino;

        saude = 100;
        morto = false;

        // Devolve os corações
        if (GerenciadorVidas.Instancia != null)
            GerenciadorVidas.Instancia.ResetarVidas();

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
            animator.ResetTrigger("Morte");
            animator.Play("Idle", 0, 0f);
            animator.Update(0f);
        }

        if (controle != null)
            controle.enabled = true;

        if (sprite != null)
            sprite.enabled = true;

        if (painelMorte != null)
            painelMorte.SetActive(false);

        Log("GINA RENASCEU!");
    }

    IEnumerator destruirInimigo()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }

    void Log(string msg)
    {
        if (mostrarLogs)
            Debug.Log("[Saude:" + gameObject.name + "] " + msg, gameObject);
    }
}