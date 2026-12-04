using UnityEngine;

public class FimDeFase : MonoBehaviour
{
    private bool concluida;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (concluida || !col.CompareTag("Player"))
            return;

        concluida = true;
        Debug.Log("Fim de fase disparado por: " + gameObject.name, gameObject);

        if (GerenciadorPontuacao.instancia != null)
            GerenciadorPontuacao.instancia.ConcluirFase();

        // Aqui carregue a próxima fase ou mostre a tela de vitória
    }
}