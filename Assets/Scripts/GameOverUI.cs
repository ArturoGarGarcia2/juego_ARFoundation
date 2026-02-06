using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI txtResultado;

    void Start()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void MostrarDerrota()
    {
        panel.SetActive(true);
        txtResultado.text = "GAME OVER";
        Time.timeScale = 0f;
    }

    public void MostrarVictoria(int vidas, int puntos)
    {
        panel.SetActive(true);
        txtResultado.text = "¡GANASTE!\n" + "VIDAS: " + vidas + "\nPUNTOS: "+ puntos;
        Time.timeScale = 0f;
    }

    public void IrAlMenu()
    {
        // Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene");
    }
}
