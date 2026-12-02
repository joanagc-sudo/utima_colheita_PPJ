using System.Collections.Generic;
using UnityEngine;

public class LancaDano : MonoBehaviour
{
    public int dano = 20;

    [Header("Personagem que utiliza a lança")]
    public Saude dono;

    private Collider2D colisor;

    private HashSet<Saude> inimigosAtingidos =
        new HashSet<Saude>();

    void Awake()
    {
        colisor = GetComponent<Collider2D>();

        if (colisor == null)
        {
            Debug.LogError("A lança precisa de um Collider2D!");
            return;
        }

        colisor.enabled = false;
    }

    public void iniciarAtaque()
    {
        if (colisor == null)
            return;

        inimigosAtingidos.Clear();
        colisor.enabled = true;
    }

    public void finalizarAtaque()
    {
        if (colisor == null)
            return;

        colisor.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (colisor == null || !colisor.enabled)
            return;

        // IGNORA QUALQUER COLISOR DA PRÓPRIA GINA
        if (dono != null)
        {
            if (outro.transform == dono.transform ||
                outro.transform.IsChildOf(dono.transform) ||
                dono.transform.IsChildOf(outro.transform))
            {
                Debug.Log("Colisão da própria Gina ignorada!");
                return;
            }
        }

        Saude vida = outro.GetComponentInParent<Saude>();

        if (vida == null)
            return;

        // PROTEÇÃO ADICIONAL
        if (vida == dono ||
            vida.transform.root == dono.transform.root)
        {
            Debug.Log("Dano próprio bloqueado!");
            return;
        }

        if (inimigosAtingidos.Contains(vida))
            return;

        inimigosAtingidos.Add(vida);

        vida.dano(dano);

        Debug.Log("Inimigo atingido pela lança!");
    }
}