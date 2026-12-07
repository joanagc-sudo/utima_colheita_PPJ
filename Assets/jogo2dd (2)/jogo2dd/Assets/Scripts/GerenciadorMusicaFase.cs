using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

public class GerenciadorMusicaFase : MonoBehaviour
{
    private static GerenciadorMusicaFase instancia;
    private AudioSource audioSource;

    [Header("Músicas das Fases")]
    public AudioClip musicaMenuOuCutscene; // A música da floresta/fazenda
    public AudioClip musicaFase1;          // A música nova da fase 1

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        // Se inscreve para avisar quando mudar de cena
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Fase1")
        {
            if (audioSource.clip != musicaFase1)
            {
                audioSource.Stop();
                audioSource.clip = musicaFase1;
                audioSource.Play();
            }
        }
        else if (scene.name == "TelaInicial" || scene.name == "CutSceneInicial")
        {
            if (audioSource.clip != musicaMenuOuCutscene)
            {
                audioSource.Stop();
                audioSource.clip = musicaMenuOuCutscene;
                audioSource.Play();
            }
        }
        else if (scene.name == "Fase2")
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
    }
}