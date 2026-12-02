using UnityEngine;
using UnityEngine.SceneManagement;

public class TelaInicial : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject painelOpcoes; // Arraste o seu PainelOpcoes aqui no Inspector

    public void inicarJogo()
    {
        Debug.Log("Botão de iniciar foi clicado!");
        SceneManager.LoadScene("CutSceneInicial");
    }

    public void AbrirFecharOpcoes()
    {
        if (painelOpcoes != null)
        {
            bool statusAtual = painelOpcoes.activeSelf;
            painelOpcoes.SetActive(!statusAtual);
        }
    }

    public void fecharJogo()
    {
        Application.Quit();
    }
}