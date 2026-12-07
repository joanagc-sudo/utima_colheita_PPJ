using UnityEngine;
using UnityEngine.UI;

public class VidaInimigo : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 100;
    public int vidaAtual = 100;

    [Header("Barra de Vida")]
    public Slider barraVida;
    public GameObject canvasVida;

    void Start()
    {
        vidaAtual = vidaMaxima;

        AtualizarBarra();
    }

    public void ReceberDano(int dano)
    {
        vidaAtual -= dano;

        vidaAtual = Mathf.Clamp(
            vidaAtual,
            0,
            vidaMaxima
        );

        AtualizarBarra();

        if (vidaAtual <= 0)
        {
            Destroy(gameObject);
        }
    }

    void AtualizarBarra()
    {
        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaAtual;
        }
    }
}