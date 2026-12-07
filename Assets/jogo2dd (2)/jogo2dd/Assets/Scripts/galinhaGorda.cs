using UnityEngine;

public class galinhaGorda : MonoBehaviour
{
    public Transform player;

    public float distanciaDetectar = 1.5f;
    public float tempoEntreAtaques = 1f;
    public int dano = 10;

    private float proximoAtaque;

    private NewBehaviourScript patrulha;

    void Start()
    {
        patrulha = GetComponentInParent<NewBehaviourScript>();
    }

    void Update()
    {
        if (player == null)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            player.position
        );

        float direcaoX = player.position.x - transform.position.x;

        // Verifica se Gina está na frente da galinha
        bool naFrente = patrulha.OlhandoEsquerda
            ? direcaoX < 0
            : direcaoX > 0;

        if (distancia <= distanciaDetectar && naFrente)
        {
            Atacar();
        }
    }

    void Atacar()
    {
        if (Time.time < proximoAtaque)
            return;

        proximoAtaque = Time.time + tempoEntreAtaques;

        // MESMA LÓGICA DO SEU PRIMEIRO CÓDIGO
        Saude saude = player.GetComponent<Saude>();

        if (saude != null && player.CompareTag("Player"))
        {
            saude.dano(dano);

            Debug.Log("GALINHA CAUSOU DANO!");
        }
        else
        {
            Debug.LogWarning("Saude não encontrado ou Gina sem Tag Player!");
        }
    }
}