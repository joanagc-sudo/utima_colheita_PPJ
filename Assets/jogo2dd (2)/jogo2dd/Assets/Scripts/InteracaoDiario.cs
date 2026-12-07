
using UnityEngine;
using UnityEngine.SceneManagement;

public class InteracaoDiario : MonoBehaviour
{
    public GameObject diarioAmpliado;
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