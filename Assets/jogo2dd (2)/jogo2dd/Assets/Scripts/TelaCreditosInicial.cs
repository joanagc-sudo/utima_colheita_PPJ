
using UnityEngine;

public class TelaCreditosInicial : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject painelCreditos;
    public GameObject painelMenu;

    void Start()
    {
        // Mostra os créditos ao iniciar o jogo
        painelCreditos.SetActive(true);

        // Esconde o menu inicial
        painelMenu.SetActive(false);
    }

    void Update()
    {
        // Verifica se o jogador clicou ou apertou uma tecla
        if (Input.GetMouseButtonDown(0) || Input.anyKeyDown)
        {
            MostrarMenu();
        }
    }

    public void MostrarMenu()
    {
        // Esconde os créditos
        painelCreditos.SetActive(false);

        // Mostra o menu inicial
        painelMenu.SetActive(true);
    }
}

