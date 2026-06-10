using UnityEngine;

public class RopaSpawnerZonas : MonoBehaviour
{
    [Header("Prefabs de Ropa")]
    public GameObject prefabCamisa;
    public GameObject prefabPants;

    [Header("Configuración de Cantidad")]
    public int numCamisas = 3;
    public int numPantalones = 2;

    [Header("Zonas de Aparición")]
    [Tooltip("Arrastra aquí todos los BoxColliders que usarás como zonas seguras")]
    public BoxCollider[] zonasSeguras;

    [Header("Ajuste Fino")]
    [Tooltip("Aumenta este valor si la ropa aparece un poco hundida en el suelo")]
    public float ajusteAltura = 0.1f; 

    void Start()
    {
        if (zonasSeguras == null || zonasSeguras.Length == 0)
        {
            Debug.LogError("Error: No has asignado ninguna zona segura en el Spawner.");
            return;
        }

        GenerarPrendas(prefabCamisa, numCamisas, "Camisa");
        GenerarPrendas(prefabPants, numPantalones, "Pants");
    }

    void GenerarPrendas(GameObject prefab, int cantidad, string tagAAsignar)
    {
        if (prefab == null) return;

        for (int i = 0; i < cantidad; i++)
        {
            // 1. Elegir una zona segura al azar de la lista
            int zonaAleatoriaIndex = Random.Range(0, zonasSeguras.Length);
            BoxCollider zonaElegida = zonasSeguras[zonaAleatoriaIndex];
            Bounds bounds = zonaElegida.bounds;

            // 2. Calcular X y Z aleatorios dentro de esa zona específica
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            // 3. Fijar la altura (Y) en la parte más baja del collider + el ajuste
            float alturaSuelo = bounds.min.y + ajusteAltura;

            Vector3 posicionSuelo = new Vector3(randomX, alturaSuelo, randomZ);

            // 4. Rotación aleatoria en el eje Y para que se vea natural
            Quaternion rotacionAleatoria = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

            // 5. Instanciar y asignar Tag
            GameObject nuevaPrenda = Instantiate(prefab, posicionSuelo, rotacionAleatoria);
            nuevaPrenda.tag = tagAAsignar;
        }
    }
}