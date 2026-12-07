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
        // Referência ao filho inimigo
        if (inimigo == null)
        {
            Debug.LogError("Inimigo não configurado!");
            enabled = false;
            return;
        }

        // IMPORTANTE: movimenta somente a galinha
        inimigoTransform = inimigo.transform;

        sr = inimigo.GetComponent<SpriteRenderer>();

        if (sr == null)
            sr = inimigo.GetComponentInChildren<SpriteRenderer>();

        animator = inimigo.GetComponent<Animator>();

        if (animator == null)
            animator = inimigo.GetComponentInChildren<Animator>();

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
        // Verifica se a galinha ainda existe
        if (inimigoTransform == null)
            return;

        // Verifica os pontos
        if (pontos == null || pontos.Length == 0)
            return;

        // Verifica o índice
        if (i >= pontos.Length)
            return;

        // Espera antes de continuar
        if (Time.time >= proxTempo)
            seMovendo = true;

        Movimenta();
    }

    // =========================
    // MOVIMENTAÇÃO
    // =========================

    void Movimenta()
    {
        // Verifica se o inimigo ainda existe
        if (inimigoTransform == null || inimigo == null)
            return;

        // Verifica se existem pontos
        if (pontos == null || pontos.Length == 0)
            return;

        // Verifica se o índice é válido
        if (i >= pontos.Length)
            return;

        // Verifica se o ponto atual ainda existe
        if (pontos[i] == null)
            return;

        // Verifica se está se movimentando
        if (!seMovendo)
            return;

        Vector3 alvo = pontos[i].transform.position;

        // VIRA A GALINHA
        if (sr != null)
            sr.flipX = alvo.x < inimigoTransform.position.x;

        // MOVIMENTA SOMENTE A GALINHA
        inimigoTransform.position = Vector3.MoveTowards(
            inimigoTransform.position,
            alvo,
            velocidade * Time.deltaTime
        );

        // ANIMAÇÃO DE ANDAR
        if (animator != null)
            animator.SetBool("Andando", true);

        // VERIFICA SE CHEGOU AO PONTO
        if (Vector3.Distance(
            inimigoTransform.position,
            alvo
        ) <= 0.5f)
        {
            i++;

            proxTempo = Time.time + espera;
            seMovendo = false;

            if (animator != null)
                animator.SetBool("Andando", false);

            // VERIFICA O FINAL DA PATRULHA
            if (i >= pontos.Length)
            {
                if (loop)
                {
                    i = 0;
                }
                else
                {
                    seMovendo = false;
                }
            }
        }
    }
}