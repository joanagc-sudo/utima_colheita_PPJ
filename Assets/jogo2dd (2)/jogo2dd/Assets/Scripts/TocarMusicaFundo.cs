using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TocarMusicaFundo : MonoBehaviour
{
    // Garante que só existe um objeto de música tocando no jogo inteiro
    private static TocarMusicaFundo instancia;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            // Impede que o objeto seja destruído ao mudar de cena
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Se já existir outro tocando (caso volte para o menu), destroi o duplicado
            Destroy(gameObject);
        }
    }
}
