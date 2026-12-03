using UnityEngine;

public class PlataformaGangorra : MonoBehaviour
{
    [Header("Configuração da gangorra")]
    public float anguloMaximo = 25f;

    private Rigidbody2D rb;
    private HingeJoint2D articulacao;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        articulacao = GetComponent<HingeJoint2D>();

        if (rb == null)
        {
            Debug.LogError("A gangorra precisa de Rigidbody2D!");
            return;
        }

        if (articulacao == null)
        {
            Debug.LogError("A gangorra precisa de HingeJoint2D!");
            return;
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;

        articulacao.connectedBody = null;
        articulacao.useLimits = true;

        JointAngleLimits2D limites = articulacao.limits;

        limites.min = -anguloMaximo;
        limites.max = anguloMaximo;

        articulacao.limits = limites;
    }
}