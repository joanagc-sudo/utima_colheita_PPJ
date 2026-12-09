
using System.Collections;
using UnityEngine;

public class Controle : MonoBehaviour
{
    [Header("Movimento")]
    public int velocidade = 10;
    public int forcaDoPulo = 250;

    [Header("Chão")]
    public Transform terra;
    public LayerMask chao;
    public float raioChecagemChao = 0.2f;

    [Header("Sons")]
    public AudioClip somPulo;
    public AudioClip somAtaque;
    public AudioClip somColetar;
    public AudioClip somImpulso;
    public AudioClip somRenascer;
    [Range(0f, 1f)] public float volumeSons = 1f;

    [Header("Impulso")]
    private bool recebendoImpulso;
    private Coroutine rotinaImpulso;

    private float MoveX;
    private bool noChao;
    private bool direita = true;
    private bool puloAnterior;
    private bool tiroAnterior;

    [Header("Renascimento")]
    private Vector3 posicaoInicial;
    private bool renascendo = false;

    public int coins;
    private Pontos gcPlayer;

    private Animator animator;
    private Rigidbody2D rb;
    private Saude saude;
    private AudioSource fonteSom;

    // START
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        saude = GetComponent<Saude>();

        // Reinicia os controles ao entrar na fase
        MoveX = 0f;

        ControleMobile.esquerda = false;
        ControleMobile.direita = false;
        ControleMobile.pulo = false;
        ControleMobile.tiro = false;

        puloAnterior = false;
        tiroAnterior = false;
        recebendoImpulso = false;
        renascendo = false;

        // Para o movimento horizontal inicial
        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            rb.angularVelocity = 0f;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        }

        // Reinicia a animação de movimento
        if (animator != null)
        {
            animator.SetBool("Correndo", false);
        }

        // AudioSource próprio para os efeitos
        fonteSom = GetComponent<AudioSource>();

        if (fonteSom == null)
            fonteSom = gameObject.AddComponent<AudioSource>();

        fonteSom.playOnAwake = false;
        fonteSom.loop = false;
        fonteSom.spatialBlend = 0f;

        // Salva a posição inicial da Gina
        posicaoInicial = transform.position;

        if (animator == null)
            Debug.LogError("Falta Animator no personagem!");

        if (rb == null)
            Debug.LogError("Falta Rigidbody2D no personagem!");

        if (terra == null)
            Debug.LogError("Arraste o objeto Terra no Inspector!");

        gcPlayer = Pontos.gc;

        if (gcPlayer == null)
        {
            Debug.LogError("Objeto Pontos não encontrado na cena!");
            return;
        }

        if (gcPlayer.coinsText == null)
        {
            Debug.LogError("O campo Coins Text está vazio no Inspector!");
            return;
        }

        gcPlayer.coins = 0;
        gcPlayer.coinsText.text = "0";
    }

    // UPDATE
    void Update()
    {
        if (saude != null && saude.morto)
            return;

        moveJogador();
        viraJogador();

        if (Input.GetKeyDown(KeyCode.LeftShift) ||
            (ControleMobile.tiro && !tiroAnterior))
        {
            ataca();
        }

        tiroAnterior = ControleMobile.tiro;
    }

    // TOCAR SOM
    void TocarSom(AudioClip clip)
    {
        if (clip == null || fonteSom == null)
            return;

        fonteSom.PlayOneShot(clip, volumeSons);
    }

    // MOVIMENTO DO JOGADOR
    void moveJogador()
    {
        if (terra == null || rb == null)
            return;

        noChao = Physics2D.OverlapCircle(
            terra.position,
            raioChecagemChao,
            chao
        );

        MoveX = Input.GetAxisRaw("Horizontal");

        if (ControleMobile.esquerda)
            MoveX = -1;

        if (ControleMobile.direita)
            MoveX = 1;

        // PULO
        if ((Input.GetButtonDown("Jump") ||
            (ControleMobile.pulo && !puloAnterior)) && noChao)
        {
            pula();
        }

        puloAnterior = ControleMobile.pulo;

        // FÍSICA
        if (!recebendoImpulso)
        {
            rb.velocity = new Vector2(
                MoveX * velocidade,
                rb.velocity.y
            );
        }

        // IGNORAR COLISÃO AO SUBIR
        int layerChao = LayerMask.NameToLayer("chao");

        if (layerChao != -1)
        {
            Physics2D.IgnoreLayerCollision(
                gameObject.layer,
                layerChao,
                rb.velocity.y > 0f
            );
        }

        // ANIMAÇÕES
        if (animator != null)
        {
            animator.SetBool("NoChao", noChao);
            animator.SetBool("Correndo", MoveX != 0);
        }
    }

    // ATAQUE
    void ataca()
    {
        if (animator != null)
            animator.SetTrigger("Ataque");

        TocarSom(somAtaque);
    }

    // PULO
    void pula()
    {
        rb.AddForce(Vector2.up * forcaDoPulo);

        TocarSom(somPulo);
    }

    // IMPULSO DA PLATAFORMA
    public void AplicarImpulso(float forca, float duracao)
    {
        if (rb == null || renascendo)
            return;

        if (rotinaImpulso != null)
            StopCoroutine(rotinaImpulso);

        recebendoImpulso = true;

        rb.velocity = new Vector2(0f, rb.velocity.y);

        rb.AddForce(
            Vector2.right * forca,
            ForceMode2D.Impulse
        );

        TocarSom(somImpulso);

        rotinaImpulso = StartCoroutine(
            FinalizarImpulso(duracao)
        );

        Debug.Log("Gina recebeu impulso!");
    }

    IEnumerator FinalizarImpulso(float duracao)
    {
        yield return new WaitForSeconds(duracao);

        recebendoImpulso = false;
        rotinaImpulso = null;
    }

    // VIRAR PERSONAGEM
    void viraJogador()
    {
        if (recebendoImpulso)
            return;

        if (MoveX > 0)
            direita = true;
        else if (MoveX < 0)
            direita = false;

        Vector2 escala = transform.localScale;

        if ((escala.x > 0 && !direita) ||
            (escala.x < 0 && direita))
        {
            escala.x *= -1;
            transform.localScale = escala;
        }
    }

    // PLATAFORMA MÓVEL
    void OnCollisionEnter2D(Collision2D outro)
    {
        if (outro.gameObject.CompareTag("PlataformaMovel"))
        {
            // Gina permanece independente da plataforma.
        }
    }

    void OnCollisionExit2D(Collision2D outro)
    {
        if (outro.gameObject.CompareTag("PlataformaMovel"))
        {
            // Não precisa remover parent.
        }
    }

    // COLETAR MOEDAS
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("coins"))
        {
            if (gcPlayer != null && gcPlayer.coinsText != null)
            {
                gcPlayer.coins++;
                gcPlayer.coinsText.text = gcPlayer.coins.ToString();
            }

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.ColetarItem();

            TocarSom(somColetar);

            Destroy(collision.gameObject);
        }
    }

    // DANO E MORTE
    public void LevarDano()
    {
        if (saude != null)
            saude.dano(1);
    }

    public void Morrer()
    {
        if (saude != null)
            saude.danoMax();
        else
            Renascer();
    }

    // RENASCER
    public void Renascer()
    {
        if (rb == null)
            return;

        renascendo = true;

        if (rotinaImpulso != null)
        {
            StopCoroutine(rotinaImpulso);
            rotinaImpulso = null;
        }

        recebendoImpulso = false;

        Vector3 destino = Checkpoint.TemCheckpoint
            ? Checkpoint.PosicaoRespawn
            : posicaoInicial;

        Debug.Log("Posição inicial: " + posicaoInicial);
        Debug.Log("Checkpoint ativo: " + Checkpoint.TemCheckpoint);
        Debug.Log("Destino do renascimento: " + destino);

        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.position = new Vector2(destino.x, destino.y);
        transform.position = destino;

        MoveX = 0;
        puloAnterior = false;
        tiroAnterior = false;

        ControleMobile.esquerda = false;
        ControleMobile.direita = false;
        ControleMobile.pulo = false;
        ControleMobile.tiro = false;

        if (animator != null)
        {
            animator.SetBool("Correndo", false);
            animator.SetBool("NoChao", false);
        }

        TocarSom(somRenascer);

        renascendo = false;

        Debug.Log("GINA RENASCEU!");
    }

    // DESENHA ESFERA NOS PÉS
    void OnDrawGizmosSelected()
    {
        if (terra != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                terra.position,
                raioChecagemChao
            );
        }
    }
}
