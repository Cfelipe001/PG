using UnityEngine;

public class PintarADistancia : MonoBehaviour
{
    [Header("Arrastra aquí tu Pincel Mágico")]
    public GameObject pincel; 
    
    private TrailRenderer trail;

    void Start()
    {
        trail = pincel.GetComponent<TrailRenderer>();
        trail.emitting = false;
    }

    void Update()
    {
        // Detecta si se mantiene presionado el botón Grip (Agarre) del mando DERECHO de Meta Quest
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch))
        {
            RaycastHit hit;
            
            // Dispara un láser invisible hacia adelante desde el mando. (Llega hasta 10 metros)
            if (Physics.Raycast(transform.position, transform.forward, out hit, 10f))
            {
                // Si el láser golpea la pizarra
                if (hit.collider.CompareTag("Pizarra"))
                {
                    // Teletransporta el pincel exactamente a donde pega el láser
                    pincel.transform.position = hit.point;
                    
                    // Empieza a dibujar el rastro
                    trail.emitting = true; 
                }
            }
        }
        else
        {
            // Si el niño suelta el botón Grip o el láser sale de la pizarra, corta el trazo
            trail.emitting = false;
        }
    }
}