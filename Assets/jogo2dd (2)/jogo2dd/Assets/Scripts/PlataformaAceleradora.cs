using UnityEngine;

public class PlataformaAceleradora : MonoBehaviour
{
    public float forcaImpulso = 25f;

    // true = direita | false = esquerda
    public bool direita = true;

    public float duracaoImpulso = 0.6f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Controle jogador = collision.gameObject.GetComponent<Controle>();

            if (jogador == null)
                jogador = collision.gameObject.GetComponentInParent<Controle>();

            if (jogador != null)
            {
                float direcao = direita ? 1f : -1f;

                jogador.AplicarImpulso(
                    forcaImpulso * direcao,
                    duracaoImpulso
                );
            }
            else
            {
                Debug.LogError("Não foi encontrado o Controle da Gina!");
            }
        }
    }
}