using UnityEngine;

public class AdministradorPizarra : MonoBehaviour
{
    [Header("La Pizarra Visual")]
    public MeshRenderer rendererPizarra;
    public Material materialBlanco; 

    [Header("Punto de Aparición")]
    public Transform puntoAparicionCanasta;

    [Header("Modo Camisas (Círculo)")]
    public Material guiaCirculo;
    public GameObject grupoCirculo;
    public GameObject canastaCilindro;
    public int puntosCirculo = 4; 

    [Header("Modo Pantalones (Cuadrado)")]
    public Material guiaCuadrado;
    public GameObject grupoCuadrado;
    public GameObject canastaPrisma;
    public int puntosCuadrado = 4; 

    [Header("Iluminación de Checkpoints")]
    public Material materialEsferaApagada;
    public Material materialEsferaEncendida;

    // --- NUEVO: El candado de pintura ---
    [HideInInspector] public bool sePuedePintar = false;

    private GameObject canastaPendiente; 
    private int puntosNecesarios = 0;
    private int puntosTocados = 0;
    private EsferaCheckpoint primeraEsferaTocada = null;
    private bool listoParaCerrar = false;

    void Start()
    {
        LimpiarPizarra(); 
    }

    public void LimpiarPizarra()
    {
        sePuedePintar = false; // Bloqueamos la pintura
        rendererPizarra.material = materialBlanco;
        
        if(grupoCirculo != null) grupoCirculo.SetActive(false); 
        if(grupoCuadrado != null) grupoCuadrado.SetActive(false); 
        
        // ¡OJO! Aquí eliminé las líneas que apagaban las canastas
        
        canastaPendiente = null; 
        puntosTocados = 0;
        primeraEsferaTocada = null;
        listoParaCerrar = false;
    }

    public void ActivarModoCamisas()
    {
        LimpiarPizarra();
        rendererPizarra.material = guiaCirculo;
        grupoCirculo.SetActive(true); 
        PrepararEsferasGuia(grupoCirculo);

        canastaPendiente = canastaCilindro; 
        puntosNecesarios = puntosCirculo;
        sePuedePintar = true; // Abrimos el candado
    }

    public void ActivarModoPantalones()
    {
        LimpiarPizarra();
        rendererPizarra.material = guiaCuadrado;
        grupoCuadrado.SetActive(true); 
        PrepararEsferasGuia(grupoCuadrado);

        canastaPendiente = canastaPrisma; 
        puntosNecesarios = puntosCuadrado;
        sePuedePintar = true; // Abrimos el candado
    }

    public void IntentarTocarEsfera(EsferaCheckpoint checkpoint)
    {
        MeshRenderer rendererEsfera = checkpoint.GetComponent<MeshRenderer>();

        if (puntosTocados == 0)
        {
            primeraEsferaTocada = checkpoint;
            checkpoint.MarcarComoTocada(true);
            puntosTocados++;
            IluminarEsfera(rendererEsfera);
            return;
        }

        if (!checkpoint.EsYaTocada())
        {
            checkpoint.MarcarComoTocada(true);
            puntosTocados++;
            IluminarEsfera(rendererEsfera);

            if (puntosTocados >= puntosNecesarios)
            {
                listoParaCerrar = true;
            }
            return;
        }

        if (listoParaCerrar && checkpoint == primeraEsferaTocada)
        {
            MostrarCanastaGanadora();
        }
    }

    private void IluminarEsfera(MeshRenderer rendererEsfera)
    {
        if(rendererEsfera != null && materialEsferaEncendida != null)
        {
            rendererEsfera.material = materialEsferaEncendida;
        }
    }

    public void MostrarCanastaGanadora()
    {
        if (canastaPendiente != null)
        {
            if (puntoAparicionCanasta != null)
            {
                canastaPendiente.transform.position = puntoAparicionCanasta.position;
                canastaPendiente.transform.rotation = puntoAparicionCanasta.rotation;
            }
            canastaPendiente.SetActive(true);
            
            // Al limpiar la pizarra internamente, el candado de pintura se cerrará automáticamente
            LimpiarPizarra();
        }
    }

    private void PrepararEsferasGuia(GameObject grupo)
    {
        EsferaCheckpoint[] checkpointsHijos = grupo.GetComponentsInChildren<EsferaCheckpoint>();
        foreach(EsferaCheckpoint cp in checkpointsHijos)
        {
            cp.MarcarComoTocada(false);
            MeshRenderer mr = cp.GetComponent<MeshRenderer>();
            if(mr != null && materialEsferaApagada != null)
            {
                mr.material = materialEsferaApagada;
            }
        }
    }
}