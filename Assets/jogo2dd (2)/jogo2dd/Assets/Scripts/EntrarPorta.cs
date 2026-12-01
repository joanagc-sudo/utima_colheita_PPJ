using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class EntrarPorta : MonoBehaviour
{
    public string nomeDaProximaFase = "Fase2";
    private bool portaEstaAberta = false;

    // Essa função pode ser chamada quando a porta abrir, ou você pode checar direto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           
            SceneManager.LoadScene(nomeDaProximaFase);
        }
    }
}