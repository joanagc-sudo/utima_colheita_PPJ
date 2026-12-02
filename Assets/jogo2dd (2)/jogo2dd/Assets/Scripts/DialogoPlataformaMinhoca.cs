using System.Collections;
using UnityEngine;
using TMPro;

public class DialogoPlataformaMinhoca : MonoBehaviour
{
    [Header("Componentes de UI")]
    public GameObject painelDialogo;
    public TMP_Text textoDialogo;

    [Header("Falas desta Plataforma")]
    [TextArea(2, 5)]
    public string[] falas;

    [Header("Configurações do Player")]
    public MonoBehaviour scriptMovimentoPlayer;
    [Tooltip("Nome exato do parâmetro no Animator (ex: Speed, Velocidade, Andando)")]
    public string parametroAnimacao = "Speed";
    [Tooltip("Marque se o parâmetro no Animator for Bool (verdadeiro/falso) em vez de Float (número)")]
    public bool parametroEhBool = false;

    private int indiceFala = 0;
    private bool digitando = false;
    private bool dialogoAtivo = false;
    private bool jaAtivou = false;

    private Coroutine efeitoDigitacao;
    private Rigidbody2D rbPlayer;
    private Animator animPlayer;

    void Update()
    {
        // Avança o diálogo ao clicar na tela enquanto estiver ativo
        if (dialogoAtivo && Input.GetMouseButtonDown(0))
        {
            AvancarDialogo();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !jaAtivou)
        {
            jaAtivou = true;
            rbPlayer = collision.GetComponent<Rigidbody2D>();
            animPlayer = collision.GetComponentInChildren<Animator>();
            IniciarDialogo();
        }
    }

    void IniciarDialogo()
    {
        dialogoAtivo = true;
        indiceFala = 0;

        // 1. Força a ativação do painel visualmente na tela
        if (painelDialogo != null)
        {
            painelDialogo.SetActive(true);
        }

        // 2. Trava o movimento do player
        if (scriptMovimentoPlayer != null)
            scriptMovimentoPlayer.enabled = false;

        // 3. Zera a velocidade física para ele não deslizar
        if (rbPlayer != null)
            rbPlayer.velocity = Vector2.zero;

        // 4. Força o Animator do player a voltar para a pose parada (Idle)
        if (animPlayer != null && !string.IsNullOrEmpty(parametroAnimacao))
        {
            if (parametroEhBool)
                animPlayer.SetBool(parametroAnimacao, false);
            else
                animPlayer.SetFloat(parametroAnimacao, 0f);
        }

        MostrarFala();
    }

    void MostrarFala()
    {
        if (indiceFala >= falas.Length)
        {
            FinalizarDialogo();
            return;
        }

        if (efeitoDigitacao != null)
            StopCoroutine(efeitoDigitacao);

        efeitoDigitacao = StartCoroutine(DigitarTexto(falas[indiceFala]));
    }

    IEnumerator DigitarTexto(string fala)
    {
        digitando = true;
        textoDialogo.text = "";

        foreach (char letra in fala)
        {
            textoDialogo.text += letra;
            yield return new WaitForSeconds(0.04f);
        }

        digitando = false;
    }

    void AvancarDialogo()
    {
        if (digitando)
        {
            // Se clicar enquanto digita, completa a frase na mesma hora
            if (efeitoDigitacao != null)
                StopCoroutine(efeitoDigitacao);

            textoDialogo.text = falas[indiceFala];
            digitando = false;
        }
        else
        {
            // Vai para a próxima fala
            indiceFala++;
            MostrarFala();
        }
    }

    void FinalizarDialogo()
    {
        dialogoAtivo = false;

        // Esconde o painel de diálogo
        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        // Libera o movimento do player novamente
        if (scriptMovimentoPlayer != null)
            scriptMovimentoPlayer.enabled = true;
    }
}