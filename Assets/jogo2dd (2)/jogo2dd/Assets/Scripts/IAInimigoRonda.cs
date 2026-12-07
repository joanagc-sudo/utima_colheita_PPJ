using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [Header("Referências")]
    public GameObject inimigo;
    public GameObject[] pontos;
    public Transform player;

    [Header("Movimento")]
    public float velocidade = 5f;
    public float espera = 2f;

    [Header("Configurações")]
    public bool loop = true;

    private Transform inimigoTransform;
    private SpriteRenderer sr;
    private Animator animator;
    private Saude saudeInimigo;

    private int i = 0;
    private float proxTempo;
    private bool seMovendo = true;

    // Informa a direção para o script de ataque
    public bool OlhandoEsquerda
    {
        get
        {
            return sr != null && sr.flipX;
        }
    }

    void Start()
    {
        if (inimigo == null)
        {
            Debug.LogError("Inimigo não configurado!");
            enabled = false;
            return;
        }

        inimigoTransform = inimigo.transform;

        sr = inimigo.GetComponent<SpriteRenderer>();

        if (sr == null)
            sr = inimigo.GetComponentInChildren<SpriteRenderer>();

        animator = inimigo.GetComponent<Animator>();

        if (animator == null)
            animator = inimigo.GetComponentInChildren<Animator>();

        // PROCURA O SCRIPT DE SAÚDE (no inimigo, no pai dele ou neste objeto)
        saudeInimigo = inimigo.GetComponentInParent<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = inimigo.GetComponentInChildren<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = GetComponent<Saude>();

        if (saudeInimigo == null)
            Debug.LogWarning("Saude não encontrado: a ronda não vai parar ao morrer!");

        if (sr == null)
            Debug.LogError("SpriteRenderer não encontrado!");

        if (animator == null)
            Debug.LogWarning("Animator não encontrado!");

        if (pontos == null || pontos.Length == 0)
        {
            Debug.LogError("Pontos de patrulha não configurados!");
            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (inimigoTransform == null)
            return;

        // PARA A RONDA SE O INIMIGO MORREU
        if (saudeInimigo != null && saudeInimigo.morto)
        {
            if (animator != null)
                animator.SetBool("Andando", false);

            return;
        }

        if (pontos == null || pontos.Length == 0)
            return;

        if (i >= pontos.Length)
            return;

        if (Time.time >= proxTempo)
            seMovendo = true;

        Movimenta();
    }

    // =========================
    // MOVIMENTAÇÃO
    // =========================

    void Movimenta()
    {
        if (inimigoTransform == null || inimigo == null)
            return;

        if (pontos == null || pontos.Length == 0)
            return;

        if (i >= pontos.Length)
            return;

        if (pontos[i] == null)
            return;

        if (!seMovendo)
            return;

        Vector3 alvo = pontos[i].transform.position;

        // VIRA O INIMIGO
        if (sr != null)
            sr.flipX = alvo.x < inimigoTransform.position.x;

        // MOVIMENTA
        inimigoTransform.position = Vector3.MoveTowards(
            inimigoTransform.position,
            alvo,
            velocidade * Time.deltaTime
        );

        if (animator != null)
            animator.SetBool("Andando", true);

        // VERIFICA SE CHEGOU AO PONTO
        if (Vector3.Distance(inimigoTransform.position, alvo) <= 0.5f)
        {
            i++;

            proxTempo = Time.time + espera;
            seMovendo = false;

            if (animator != null)
                animator.SetBool("Andando", false);

            if (i >= pontos.Length)
            {
                if (loop)
                    i = 0;
                else
                    seMovendo = false;
            }
        }
    }
}