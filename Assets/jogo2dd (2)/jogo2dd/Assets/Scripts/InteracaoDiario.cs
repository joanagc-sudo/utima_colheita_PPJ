using UnityEngine;
using UnityEngine.SceneManagement;

public class InteracaoDiario : MonoBehaviour
{
    [Header("Diário")]
    public GameObject diarioAmpliado;

    [Header("Próxima fase")]
    public string nomeDaCena = "Fase3";

    public void IrParaFase3()
    {
        // Verifica se o diário está aparecendo
        if (!diarioAmpliado.activeInHierarchy)
        {
            Debug.Log("O diário ainda não está disponível!");
            return;
        }

        Debug.Log("DIARIO CLICADO! CARREGANDO FASE 3");

        SceneManager.LoadScene(nomeDaCena);
    }
}