using UnityEngine;

public class CoracaoColetavel : MonoBehaviour
{
    public int quantidade = 1;

    [Header("Efeito visual (opcional)")]
    public float velocidadeFlutuar = 2f;
    public float alturaFlutuar = 0.15f;

    private Vector3 posicaoBase;

    void Start()
    {
        posicaoBase = transform.position;
    }

    void Update()
    {
        // Flutua suavemente para cima e para baixo
        float y = Mathf.Sin(Time.time * velocidadeFlutuar) * alturaFlutuar;
        transform.position = posicaoBase + new Vector3(0f, y, 0f);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Player"))
            return;

        if (GerenciadorVidas.instancia == null)
            return;

        // Só coleta se realmente recuperou vida
        bool recuperou = GerenciadorVidas.instancia.GanharVida(quantidade);

        if (recuperou)
            Destroy(gameObject);
    }
}