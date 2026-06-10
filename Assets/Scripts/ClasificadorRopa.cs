using UnityEngine;

public class ClasificadorRopa : MonoBehaviour
{
    [Header("Configuración de la Canasta")]
    [Tooltip("Escribe aquí la etiqueta exacta de la ropa que acepta (ej. Camisa o Pantalon)")]
    public string ropaAceptada;
    public Mision misionManager;
    void OnTriggerEnter(Collider prenda)
    {
        // 1. Verificamos si el objeto que acaba de entrar es la ropa CORRECTA
        if (prenda.CompareTag(ropaAceptada))
        {
            Debug.Log("¡Correcto! Ropa guardada en la canasta indicada.");

            // LE AVISAMOS AL MANAGER:
            if (misionManager != null)
            {
                misionManager.RegistrarRopaRecogida(ropaAceptada);
            }
            // Aquí simulamos que la canasta "se traga" la ropa eliminándola de la escena
            Destroy(prenda.gameObject);

            // TIP: A futuro, aquí puedes poner un código para sumar puntos o reproducir un sonido alegre
        }
        // 2. Si entró un objeto que es ropa, pero NO es la correcta para esta canasta
        else if (prenda.CompareTag("Camisa") || prenda.CompareTag("Pants"))
        {
            Debug.Log("Error: Esa ropa no va en esta canasta.");
            
            // Opcional: Podrías hacer que la ropa rebote, reproducir un sonido de error 
            // o simplemente no hacer nada para obligar a sacarla y ponerla en la correcta.
        }
    }
}