
using UnityEngine;
using UnityEngine.SceneManagement;

public class EntrarCeleiro : MonoBehaviour
{
    private bool entrou = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se quem entrou foi o jogador
        if (other.CompareTag("Player") && !entrou)
        {
            entrou = true;

            // Carrega a cena do interior do celeiro
            SceneManager.LoadScene("CutSceneCeleiro");
        }
    }
}
