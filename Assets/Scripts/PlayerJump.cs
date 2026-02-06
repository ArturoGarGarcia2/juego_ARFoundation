using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerJump : MonoBehaviour
{
    public TextMeshProUGUI txtVidas;
    public GameOverUI gmUI;

    public int vidas = 3;
    public int puntos = 0;

    public float tiempoMaximo = 40f;
    private float tiempoActual;

    void Start()
    {
        tiempoActual = tiempoMaximo;
    }

    void Update()
    {
        tiempoActual -= Time.deltaTime;

        txtVidas.text =
            "VIDAS: " + vidas + "\n" +
            "PUNTOS: " + puntos + "\n" +
            "TIEMPO: " + Mathf.Ceil(tiempoActual);

        if (tiempoActual <= 0f)
            gmUI.MostrarVictoria(vidas,puntos);

        if(vidas == 0)
            gmUI.MostrarDerrota();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
            if (other.GetComponent<Renderer>().sharedMaterial != GetComponent<Renderer>().sharedMaterial)
                vidas--;

        if (other.CompareTag("Collectible"))
        {
            puntos++;
            Destroy(other.gameObject);
        }
    }
}
