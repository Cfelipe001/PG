using UnityEngine;
using UnityEngine.Events;

public class BotonCubo : MonoBehaviour
{
    public UnityEvent accionAlPresionar;
    private MeshRenderer meshRenderer;
    private Color colorOriginal;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            colorOriginal = meshRenderer.material.color;
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        // Quitamos la restricción de capa. ¡Si algo entra, se presiona!
        accionAlPresionar.Invoke();

        if (meshRenderer != null)
        {
            meshRenderer.material.color = Color.gray;
            Invoke("RestaurarColor", 0.2f); 
        }
    }

    void RestaurarColor()
    {
        if (meshRenderer != null)
        {
            meshRenderer.material.color = colorOriginal;
        }
    }
}