using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;

public class ControleVolume : MonoBehaviour
{
    public AudioSource musicaFundo; // Arraste o MusicManager aqui
    public Slider sliderVolume;     // Arraste o Slider aqui

    void Start()
    {
        // Carrega o volume salvo anteriormente (ou deixa no 0.5 se for a primeira vez)
        float volumeSalvo = PlayerPrefs.GetFloat("VolumeMusica", 0.5f);

        musicaFundo.volume = volumeSalvo;
        sliderVolume.value = volumeSalvo;

        // Faz o slider avisar o script toda vez que o jogador mexer nele
        sliderVolume.onValueChanged.AddListener(MudarVolume);
    }

    public void MudarVolume(float novoVolume)
    {
        musicaFundo.volume = novoVolume;
        // Salva a escolha do jogador para a próxima vez que abrir o jogo
        PlayerPrefs.SetFloat("VolumeMusica", novoVolume);
    }
}