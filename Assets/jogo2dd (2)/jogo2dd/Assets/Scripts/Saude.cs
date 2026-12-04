using System.Collections;
using UnityEngine;
using TMPro;

public class Saude : MonoBehaviour
{
    public bool morto;
    public int saude = 100;

    [Header("Tela de morte")]
    public GameObject painelMorte;
    public TextMeshProUGUI textoMorte;

    [Header("Invulnerabilidade (só Player)")]
    public float tempoInvulneravel = 1f;
    private bool invulneravel;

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

        // PLAYER: cada golpe = 1 coração
        if (CompareTag("Player"))
        {
            if (invulneravel)
                return;

            bool aindaTemVidas = PerderCoracao();

            if (aindaTemVidas)
                StartCoroutine(Invulnerabilidade());
            else
                morrer();

            return;
        }

        // INIMIGOS: saúde normal
        saude -= x;
        Debug.Log(gameObject.name + " Vida: " + saude);

        if (saude <= 0)
            morrer();
    }

    // DANO INSTANTÂNEO (abismo, espinho...)
    // DANO INSTANTÂNEO (zona mortal, abismo, espinho mortal)
    public void danoMax()
    {
        if (morto)
            return;

        if (CompareTag("Player"))
        {
            if (GerenciadorVidas.instancia != null)
                GerenciadorVidas.instancia.ZerarVidas();

            morrer();
            return;
        }

        saude = 0;
        morrer();
    }

    // Retorna true se ainda restam corações
    bool PerderCoracao()
    {
        if (GerenciadorVidas.instancia == null)
        {
            Debug.LogError("GerenciadorVidas não está na cena!");
            return true;
        }

        return GerenciadorVidas.instancia.PerderVida();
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
    void morrer()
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
            mostrarTelaMorte();
            StartCoroutine(reiniciarNoCheckpoint());
        }
        else
        {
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

    // RENASCIMENTO NO CHECKPOINT (sem corações)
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
        if (GerenciadorVidas.instancia != null)
            GerenciadorVidas.instancia.ResetarVidas();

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

        Debug.Log("GINA RENASCEU!");
    }

    IEnumerator destruirInimigo()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}