using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Saude : MonoBehaviour
{
    public bool morto;
    public int saude = 100;

    [Header("Pontos ao derrotar (só inimigos)")]
    public int pontosAoDerrotar = 20;

    [Header("Barra de vida dos inimigos")]
    public Slider barraVida;
    public GameObject canvasVida;

    [Header("Texto de vida (boss)")]
    public TextMeshPro textoVida;              // TextMeshPro 3D (World Space), não o UGUI
    public string formatoTexto = "{0} / {1}";  // {0} = vida atual, {1} = vida máxima
    public Color corVidaCheia = Color.green;
    public Color corVidaMedia = Color.yellow;
    public Color corVidaBaixa = Color.red;

    [Header("Tela de morte")]
    public GameObject painelMorte;
    public TextMeshProUGUI textoMorte;

    [Header("Invulnerabilidade (só Player)")]
    public float tempoInvulneravel = 1f;
    private bool invulneravel;

    [Header("Sons")]
    public AudioClip somMorte;
    [Range(0f, 1f)] public float volumeMorte = 1f;

    public AudioClip somDano;
    [Range(0f, 1f)] public float volumeDano = 1f;

    public AudioClip somRenascer;
    [Range(0f, 1f)] public float volumeRenascer = 1f;

    [Header("Debug")]
    public bool mostrarLogs = true;

    private Animator animator;
    private Rigidbody2D rb;
    private Controle controle;
    private SpriteRenderer sprite;

    private Vector3 posicaoInicial;
    private int saudeMaxima;

    void Start()
    {
        morto = false;

        animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        rb = GetComponent<Rigidbody2D>();
        controle = GetComponent<Controle>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        posicaoInicial = transform.position;
        saudeMaxima = saude;

        // INICIALIZA A BARRA E O TEXTO DE VIDA DOS INIMIGOS
        if (!CompareTag("Player"))
        {
            if (barraVida != null)
            {
                barraVida.minValue = 0;
                barraVida.maxValue = saude;
                barraVida.value = saude;
            }

            AtualizarTextoVida();
        }
    }

    // =========================
    // TEXTO DE VIDA (COM COR)
    // =========================

    void AtualizarTextoVida()
    {
        if (textoVida == null)
            return;

        textoVida.text = string.Format(formatoTexto, saude, saudeMaxima);

        float porcentagem = saudeMaxima > 0
            ? Mathf.Clamp01((float)saude / saudeMaxima)
            : 0f;

        Color cor;

        if (porcentagem > 0.5f)
        {
            // 100% -> 50% : verde -> amarelo
            float t = (porcentagem - 0.5f) / 0.5f;
            cor = Color.Lerp(corVidaMedia, corVidaCheia, t);
        }
        else
        {
            // 50% -> 0% : amarelo -> vermelho
            float t = porcentagem / 0.5f;
            cor = Color.Lerp(corVidaBaixa, corVidaMedia, t);
        }

        textoVida.color = cor;
    }

    // =========================
    // DANO NORMAL
    // =========================

    public void dano(int x)
    {
        if (morto)
            return;

        // PLAYER
        if (CompareTag("Player"))
        {
            if (invulneravel)
                return;

            Log("Player levou dano.");

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.LevarDano();

            bool aindaTemVidas = PerderCoracao();

            if (aindaTemVidas)
            {
                TocarSom(somDano, volumeDano);
                StartCoroutine(Invulnerabilidade());
            }
            else
            {
                morrer();
            }

            return;
        }

        // INIMIGOS
        saude -= x;

        saude = Mathf.Max(0, saude);

        Debug.Log(gameObject.name + " Vida: " + saude);

        // ATUALIZA A BARRA DE VIDA
        if (barraVida != null)
        {
            barraVida.value = saude;
        }

        // ATUALIZA O TEXTO DE VIDA
        AtualizarTextoVida();

        if (saude <= 0)
        {
            morrer();
        }
        else
        {
            TocarSom(somDano, volumeDano);
        }
    }

    // =========================
    // DANO INSTANTÂNEO
    // =========================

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

        if (barraVida != null)
            barraVida.value = 0;

        AtualizarTextoVida();

        morrer();
    }

    // =========================
    // PERDER CORAÇÃO
    // =========================

    bool PerderCoracao()
    {
        GerenciadorVidas g = GerenciadorVidas.Instancia;

        if (g == null)
        {
            Debug.LogError("GerenciadorVidas não está na cena!");
            return false;
        }

        return g.PerderVida();
    }

    // =========================
    // INVULNERABILIDADE
    // =========================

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

    // =========================
    // MORTE
    // =========================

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

        TocarSom(somMorte, volumeMorte);

        if (CompareTag("Player"))
        {
            if (penalizar && GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.Morrer();

            mostrarTelaMorte();

            StartCoroutine(reiniciarNoCheckpoint());
        }
        else
        {
            // ESCONDE A BARRA E O TEXTO DE VIDA DO INIMIGO
            if (canvasVida != null)
                canvasVida.SetActive(false);

            if (textoVida != null)
                textoVida.gameObject.SetActive(false);

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.Adicionar(pontosAoDerrotar);

            StartCoroutine(destruirInimigo());
        }
    }

    // =========================
    // TELA DE MORTE
    // =========================

    void mostrarTelaMorte()
    {
        if (painelMorte != null)
            painelMorte.SetActive(true);

        if (textoMorte != null)
            textoMorte.text = "VOCÊ MORREU";
    }

    // =========================
    // RENASCIMENTO NO CHECKPOINT
    // =========================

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

        // DEVOLVE OS CORAÇÕES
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

        TocarSom(somRenascer, volumeRenascer);

        Log("GINA RENASCEU!");
    }

    // =========================
    // DESTRUIR INIMIGO
    // =========================

    IEnumerator destruirInimigo()
    {
        yield return new WaitForSeconds(1.5f);

        Destroy(gameObject);
    }

    // =========================
    // SONS
    // =========================

    void TocarSom(AudioClip clip, float volume)
    {
        if (clip == null)
            return;

        Vector3 pos = Camera.main != null
            ? Camera.main.transform.position
            : transform.position;

        AudioSource.PlayClipAtPoint(clip, pos, volume);
    }

    // =========================
    // DEBUG
    // =========================

    void Log(string msg)
    {
        if (mostrarLogs)
            Debug.Log("[Saude:" + gameObject.name + "] " + msg, gameObject);
    }
}