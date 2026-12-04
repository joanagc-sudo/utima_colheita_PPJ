using UnityEngine;

public class PistaHistoria : MonoBehaviour
{
    private bool coletada;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (coletada || !col.CompareTag("Player"))
            return;

        coletada = true;

        if (GerenciadorPontuacao.instancia != null)
            GerenciadorPontuacao.instancia.EncontrarPista();

    }
}