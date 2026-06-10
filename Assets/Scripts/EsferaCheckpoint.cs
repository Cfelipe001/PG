using UnityEngine;

public class EsferaCheckpoint : MonoBehaviour
{
    private AdministradorPizarra admin;
    private bool yaFueTocada = false;

    void Start()
    {
        admin = FindObjectOfType<AdministradorPizarra>();
    }

    void OnEnable()
    {
        yaFueTocada = false; 
    }

    void OnTriggerEnter(Collider otro)
    {
        // Si el puntero láser invisible la toca...
        if (otro.CompareTag("Dedo"))
        {
            if (admin != null)
            {
                // Le enviamos la esfera completa al administrador para que evalúe la regla
                admin.IntentarTocarEsfera(this);
            }
        }
    }

    public void MarcarComoTocada(bool estado)
    {
        yaFueTocada = estado;
    }

    public bool EsYaTocada()
    {
        return yaFueTocada;
    }
}