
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
        // Verifica se o inimigo foi configurado
        if (inimigo == null)
        {
            Debug.LogError("Inimigo não configurado em: " + gameObject.name, gameObject);
            enabled = false;
            return;
        }

        // Verifica se os pontos foram configurados
        if (pontos == null || pontos.Length == 0)
        {
            Debug.LogError("Pontos de patrulha não configurados em: " + gameObject.name, gameObject);
            enabled = false;
            return;
        }

        // Verifica se algum ponto está vazio
        for (int p = 0; p < pontos.Length; p++)
        {
            if (pontos[p] == null)
            {
                Debug.LogError("Ponto " + p + " está vazio em: " + gameObject.name, gameObject);
                enabled = false;
                return;
            }
        }

        // Referência do inimigo
        inimigoTransform = inimigo.transform;

        sr = inimigo.GetComponent<SpriteRenderer>();

        if (sr == null)
            sr = inimigo.GetComponentInChildren<SpriteRenderer>();

        animator = inimigo.GetComponent<Animator>();

        if (animator == null)
            animator = inimigo.GetComponentInChildren<Animator>();

        // Procura o script de saúde
        saudeInimigo = inimigo.GetComponentInParent<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = inimigo.GetComponentInChildren<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = GetComponent<Saude>();

        if (saudeInimigo == null)
            Debug.LogWarning("Saude não encontrado em: " + gameObject.name, gameObject);

        if (sr == null)
            Debug.LogError("SpriteRenderer não encontrado em: " + gameObject.name, gameObject);

        if (animator == null)
            Debug.LogWarning("Animator não encontrado em: " + gameObject.name, gameObject);
    }

    void Update()
    {
        // Verifica se o inimigo ainda existe
        if (inimigoTransform == null)
            return;

        // Para a movimentação se o inimigo morrer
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

        // Espera antes de continuar
        if (Time.time >= proxTempo)
            seMovendo = true;

        Movimenta();
    }

    // Movimentação do inimigo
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

        // Vira o inimigo na direção do movimento
        if (sr != null)
            sr.flipX = alvo.x < inimigoTransform.position.x;

        // Movimenta o inimigo
        inimigoTransform.position = Vector3.MoveTowards(
            inimigoTransform.position,
            alvo,
            velocidade * Time.deltaTime
        );

        if (animator != null)
            animator.SetBool("Andando", true);

        // Verifica se chegou ao ponto
        if (Vector3.Distance(inimigoTransform.position, alvo) <= 0.5f)
        {
            i++;

            proxTempo = Time.time + espera;
            seMovendo = false;

            if (animator != null)
                animator.SetBool("Andando", false);

            // Verifica o final da patrulha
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
