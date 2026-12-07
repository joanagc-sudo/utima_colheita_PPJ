using UnityEngine;

public class InimigoAtacador : MonoBehaviour
{
    public Transform player;

    public float distanciaDetectar = 1.5f;
    public float tempoEntreAtaques = 1f;
    public int dano = 10;

    private float proximoAtaque;
    private Saude minhaSaude;

    void Start()
    {
        // PROCURA O SAUDE DESTE INIMIGO (neste objeto, no pai ou nos filhos)
        minhaSaude = GetComponentInParent<Saude>();

        if (minhaSaude == null)
            minhaSaude = GetComponentInChildren<Saude>();

        if (minhaSaude == null)
            Debug.LogWarning("Saude não encontrado: o ataque não vai parar ao morrer!");
    }

    void Update()
    {
        // PARA O ATAQUE SE O INIMIGO MORREU
        if (minhaSaude != null && minhaSaude.morto)
            return;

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

        Saude saudePlayer = player.GetComponent<Saude>();

        if (saudePlayer != null && player.CompareTag("Player"))
        {
            saudePlayer.dano(dano);
        }
    }
}