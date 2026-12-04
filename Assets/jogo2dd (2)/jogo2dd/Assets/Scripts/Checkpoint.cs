
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Animação")]
    public Animator animator;

    [Header("Renascimento")]
    public Vector2 deslocamentoRespawn = new Vector2(0f, 1f);

    // Posição do último checkpoint ativado
    public static Vector3 PosicaoRespawn;
    public static bool TemCheckpoint = false;

    private bool ativado = false;
    private bool jaAtivado;


void Start()
    {
        Debug.Log("Checkpoint iniciado!");

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError("ERRO: Animator não encontrado!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("COLISÃO DETECTADA COM: " + collision.name);

        Controle jogador = collision.GetComponentInParent<Controle>();

        if (jogador == null)
            return;

        Debug.Log("GINA ENCONTROU O CHECKPOINT!");

        if (ativado)
            return;

        ativado = true;

        // SALVA A POSIÇÃO DO CHECKPOINT
        PosicaoRespawn = transform.position +
                         (Vector3)deslocamentoRespawn;

        TemCheckpoint = true;

        Debug.Log("POSIÇÃO DO CHECKPOINT SALVA: " + PosicaoRespawn);

        // EXECUTA A ANIMAÇÃO
        if (animator != null)
        {
            animator.SetTrigger("AtivarCheckpoint");

            Debug.Log("ANIMAÇÃO DO CHECKPOINT ATIVADA!");
        }

        // dentro do OnTriggerEnter2D, depois de verificar o Player:
        if (!jaAtivado)
        {
            jaAtivado = true;

            if (GerenciadorPontuacao.instancia != null)
                GerenciadorPontuacao.instancia.AtivarCheckpoint();
        }
    }
}
