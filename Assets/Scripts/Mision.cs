using UnityEngine;

public class Mision : MonoBehaviour
{
    [Header("Objetivos de Ropa")]
    public int totalCamisas = 3;
    public int totalPantalones = 2;
    
    [Header("Objetivos de Canastas")]
    public int totalCanastas = 2; // Una de camisas y una de pantalones

    // Contadores internos
    private int camisasRecogidas = 0;
    private int pantalonesRecogidos = 0;
    private int canastasDepositadas = 0;

    private bool ropaCompletada = false;

    void Start()
    {
        ImprimirProgreso();
    }

    // Función que llamarán las canastas cuando les caiga ropa
    public void RegistrarRopaRecogida(string tipoRopa)
    {
        if (tipoRopa == "Camisa")
        {
            camisasRecogidas++;
        }
        else if (tipoRopa == "Pants")
        {
            pantalonesRecogidos++;
        }

        ImprimirProgreso();
        VerificarProgresoRopa();
    }

    // Función que llamará el depósito final
    public void RegistrarCanastaDepositada()
    {
        canastasDepositadas++;
        Debug.Log($"Canastas en el depósito: {canastasDepositadas} / {totalCanastas}");

        VerificarMisionCompletada();
    }

    void VerificarProgresoRopa()
    {
        if (camisasRecogidas >= totalCamisas && pantalonesRecogidos >= totalPantalones && !ropaCompletada)
        {
            ropaCompletada = true;
            Debug.Log("¡Excelente! Has recogido toda la ropa. Ahora lleva las canastas al depósito.");
        }
    }

    void VerificarMisionCompletada()
    {
        // La misión termina si ya recogió la ropa necesaria Y dejó todas las canastas
        if (ropaCompletada && canastasDepositadas >= totalCanastas)
        {
            Debug.Log("¡MISIÓN COMPLETADA! Toda la ropa está limpia y en su sitio. ¡Felicidades!");
            // Aquí puedes activar efectos visuales grandes, confeti o cambiar de escena
        }
    }

    void ImprimirProgreso()
    {
        Debug.Log($"Progreso Lavandería -> Camisas: {camisasRecogidas}/{totalCamisas} | Pantalones: {pantalonesRecogidos}/{totalPantalones}");
    }
}