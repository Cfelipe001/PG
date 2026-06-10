using UnityEngine;

public class PintarTexturaADistancia : MonoBehaviour
{
    public int tamanoPincel = 10;
    public Color colorMarcador = Color.black;
    public GameObject pincelColisionador;

    private Texture2D texturaPizarra;

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch))
        {
            RaycastHit toque;
            
            if (Physics.Raycast(transform.position, transform.forward, out toque, 10f))
            {
                if (toque.collider.CompareTag("Pizarra"))
                {
                    // --- NUEVO: Validar el candado ---
                    AdministradorPizarra admin = toque.collider.GetComponent<AdministradorPizarra>();
                    if (admin != null && !admin.sePuedePintar) 
                    {
                        // Si el candado está cerrado (ej. la pizarra está en blanco), no hacemos nada
                        return; 
                    }

                    if (pincelColisionador != null)
                    {
                        pincelColisionador.transform.position = toque.point;
                    }

                    Renderer renderer = toque.collider.GetComponent<Renderer>();
                    MeshCollider meshCollider = toque.collider as MeshCollider;

                    if (renderer == null || renderer.sharedMaterial == null || renderer.sharedMaterial.mainTexture == null || meshCollider == null)
                        return;

                    Texture2D texOriginal = renderer.material.mainTexture as Texture2D;

                    if (texturaPizarra == null || !texOriginal.name.EndsWith("_clon"))
                    {
                        texturaPizarra = new Texture2D(texOriginal.width, texOriginal.height);
                        texturaPizarra.name = texOriginal.name + "_clon"; 
                        texturaPizarra.SetPixels(texOriginal.GetPixels());
                        texturaPizarra.Apply();
                        renderer.material.mainTexture = texturaPizarra;
                    }

                    Vector2 uv = toque.textureCoord;
                    int x = (int)(uv.x * texturaPizarra.width);
                    int y = (int)(uv.y * texturaPizarra.height);

                    for (int i = -tamanoPincel; i < tamanoPincel; i++)
                    {
                        for (int j = -tamanoPincel; j < tamanoPincel; j++)
                        {
                            if (i * i + j * j < tamanoPincel * tamanoPincel) 
                            {
                                texturaPizarra.SetPixel(x + i, y + j, colorMarcador);
                            }
                        }
                    }
                    texturaPizarra.Apply(); 
                }
            }
        }
    }
}