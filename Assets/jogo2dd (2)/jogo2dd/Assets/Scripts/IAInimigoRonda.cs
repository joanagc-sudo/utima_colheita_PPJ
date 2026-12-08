
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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

    [Header("Final do jogo")]
    public float tempoAntesDosCreditos = 3f;

    private Transform inimigoTransform;
    private SpriteRenderer sr;
    private Animator animator;
    private Saude saudeInimigo;

    private int i = 0;
    private float proxTempo;
    private bool seMovendo = true;
    private bool iniciouCreditos = false;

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
        // VERIFICA SE O INIMIGO FOI CONFIGURADO
        if (inimigo == null)
        {
            Debug.LogError("Inimigo não configurado em: " + gameObject.name, gameObject);
            enabled = false;
            return;
        }

        // VERIFICA SE OS PONTOS FORAM CONFIGURADOS
        if (pontos == null || pontos.Length == 0)
        {
            Debug.LogError("Pontos de patrulha não configurados em: " + gameObject.name, gameObject);
            enabled = false;
            return;
        }

        // VERIFICA SE ALGUM PONTO ESTÁ VAZIO
        for (int p = 0; p < pontos.Length; p++)
        {
            if (pontos[p] == null)
            {
                Debug.LogError("Ponto " + p + " está vazio em: " + gameObject.name, gameObject);
                enabled = false;
                return;
            }
        }

        // IMPORTANTE: movimenta somente o inimigo (filho)
        inimigoTransform = inimigo.transform;

        sr = inimigo.GetComponent<SpriteRenderer>();

        if (sr == null)
            sr = inimigo.GetComponentInChildren<SpriteRenderer>();

        animator = inimigo.GetComponent<Animator>();

        if (animator == null)
            animator = inimigo.GetComponentInChildren<Animator>();

        // PROCURA O SCRIPT DE SAÚDE
        saudeInimigo = inimigo.GetComponentInParent<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = inimigo.GetComponentInChildren<Saude>();

        if (saudeInimigo == null)
            saudeInimigo = GetComponent<Saude>();

        if (saudeInimigo == null)
            Debug.LogWarning("Saude não encontrado em: " + gameObject.name + " (a ronda não vai parar ao morrer)", gameObject);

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

        // PARA A RONDA SE O INIMIGO MORREU
        if (saudeInimigo != null && saudeInimigo.morto)
        {
            if (animator != null)
                animator.SetBool("Andando", false);

            if (!iniciouCreditos)
            {
                iniciouCreditos = true;
                StartCoroutine(AbrirCreditos());
            }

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

            // VERIFICA O FINAL DA PATRULHA
            if (i >= pontos.Length)
            {
                if (loop)
                    i = 0;
                else
                    seMovendo = false;
            }
        }
    }

    // =========================
    // FINAL DO JOGO
    // =========================

    IEnumerator AbrirCreditos()
    {
        // Aguarda a animação de morte do chefão
        yield return new WaitForSeconds(tempoAntesDosCreditos);

        // Carrega a tela de créditos
        SceneManager.LoadScene("Creditos");
    }
}
