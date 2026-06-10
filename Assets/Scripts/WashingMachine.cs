using UnityEngine;

public class DepositoCanasta : MonoBehaviour
{
    [Header("Configuración del Depósito")]
    public string objetoAceptado = "Canasta";
    
    [Header("Referencias")]
    public Mision misionManager; // Arrastra el objeto MisionManager aquí en el Inspector
    
    private bool canastaEstaEnZona = false;
    private GameObject canastaActual;

    void OnTriggerEnter(Collider objetoQueEntro)
    {
        if (objetoQueEntro.CompareTag(objetoAceptado))
        {
            canastaEstaEnZona = true;
            canastaActual = objetoQueEntro.gameObject;
        }
    }

    void OnTriggerExit(Collider objetoQueSalio)
    {
        if (objetoQueSalio.CompareTag(objetoAceptado))
        {
            canastaEstaEnZona = false;
            canastaActual = null;
        }
    }

    public void ConfirmarQueElNinoSolto()
    {
        if (canastaEstaEnZona && canastaActual != null)
        {
            // LE AVISAMOS AL MANAGER ANTES DE DESTRUIRLA:
            if (misionManager != null)
            {
                misionManager.RegistrarCanastaDepositada();
            }
            
            Destroy(canastaActual);
        }
    }
}