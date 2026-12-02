using UnityEngine;

public class InimigoAtacador : MonoBehaviour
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

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia <= distanciaDetectar)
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