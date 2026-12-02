using UnityEngine;

public class ControleAtaqueLanca : MonoBehaviour
{
    public LancaDano lanca;

    // CHAMADO NO INÍCIO DO GOLPE
    public void ativarLanca()
    {
        if (lanca != null)
        {
            lanca.iniciarAtaque();
        }
    }

    // CHAMADO NO FINAL DO GOLPE
    public void desativarLanca()
    {
        if (lanca != null)
        {
            lanca.finalizarAtaque();
        }
    }
}