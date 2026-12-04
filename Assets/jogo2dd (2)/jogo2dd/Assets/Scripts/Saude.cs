
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Saude : MonoBehaviour
{
    public bool morto;
    public int saude = 100;

    [Header("Tela de morte")]
    public GameObject painelMorte;
    public TextMeshProUGUI textoMorte;

    private Animator animator;
    private Rigidbody2D rb;
    private Controle controle;

    private Vector3 posicaoInicial;

    void Start()
    {
        morto = false;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        controle = GetComponent<Controle>();

        // Salva a posição inicial da Gina
        posicaoInicial = transform.position;
    }

    // DANO NORMAL
    public void dano(int x)
    {
        if (morto)
            return;

        saude -= x;

        Debug.Log(gameObject.name + " Vida: " + saude);

        if (saude <= 0)
        {
            morrer();
        }
    }

    // DANO INSTANTÂNEO
    public void danoMax()
    {
        if (morto)
            return;

        saude = 0;
        morrer();
    }

    // MORTE
    void morrer()
    {
        morto = true;

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        // ANIMAÇÃO
        if (animator != null)
        {
            animator.SetTrigger("Morte");
        }

        // PLAYER
        if (CompareTag("Player"))
        {
            mostrarTelaMorte();

            StartCoroutine(reiniciarNoCheckpoint());
        }
        else
        {
            StartCoroutine(destruirInimigo());
        }
    }

    // TELA DE MORTE
    void mostrarTelaMorte()
    {
        if (painelMorte != null)
            painelMorte.SetActive(true);

        if (textoMorte != null)
            textoMorte.text = "VOCÊ MORREU";
    }

    // RENASCIMENTO NO CHECKPOINT

    IEnumerator reiniciarNoCheckpoint()
    {
        yield return new WaitForSeconds(2f);

        Vector3 destino;

        if (Checkpoint.TemCheckpoint)
        {
            destino = Checkpoint.PosicaoRespawn;
        }
        else
        {
            destino = posicaoInicial;
        }

        // Reposiciona Gina
        if (rb != null)
        {
            rb.simulated = true;
            rb.position = new Vector2(destino.x, destino.y);
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        transform.position = destino;

        // Recupera a vida
        saude = 100;
        morto = false;

        // REINICIA A ANIMAÇÃO
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);

            animator.ResetTrigger("Morte");

            animator.Play("Idle", 0, 0f);
            animator.Update(0f);
        }

        // Reinicia controles
        if (controle != null)
        {
            controle.enabled = true;
        }

        // Esconde painel de morte
        if (painelMorte != null)
        {
            painelMorte.SetActive(false);
        }

        Debug.Log("GINA RENASCEU E A ANIMAÇÃO FOI REINICIADA!");
    }


    // DESTRUIR INIMIGO
    IEnumerator destruirInimigo()
    {
        yield return new WaitForSeconds(1.5f);

        Destroy(gameObject);
    }
}
