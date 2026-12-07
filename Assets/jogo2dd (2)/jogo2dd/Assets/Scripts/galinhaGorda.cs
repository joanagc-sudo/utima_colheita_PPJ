using UnityEngine;

public class galinhaGorda : MonoBehaviour
{
    public Transform player;

    public float distanciaDetectar = 1.5f;
    public float tempoEntreAtaques = 1f;
    public int dano = 10;

    private float proximoAtaque;

    void Update()
    {
        if (player == null)
            return;

        float distancia = Vector2.Distance(
            transform.position,
            player.position
        );

        // Verifica se o jogador está na frente
        float direcao = player.position.x - transform.position.x;

        bool naFrente =
            (transform.localScale.x > 0 && direcao > 0) ||
            (transform.localScale.x < 0 && direcao < 0);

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

        Saude saude = player.GetComponent<Saude>();

        if (saude != null && player.CompareTag("Player"))
        {
            saude.dano(dano);
        }
    }
}