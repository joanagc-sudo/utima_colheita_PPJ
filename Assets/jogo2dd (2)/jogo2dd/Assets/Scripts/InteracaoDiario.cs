
using UnityEngine;
using UnityEngine.SceneManagement;

public class InteracaoDiario : MonoBehaviour
{
    [Header("Elementos")]
    public GameObject diarioAmpliado;
    public GameObject telaPreta;

    [Header("Cena seguinte")]
    public string nomeDaCena = "Fase3";

    void Start()
    {
        diarioAmpliado.SetActive(false);
    }

    public void MostrarDiario()
    {
        diarioAmpliado.SetActive(true);
    }

    public void IrParaFase3()
    {
        SceneManager.LoadScene(nomeDaCena);
    }
}
