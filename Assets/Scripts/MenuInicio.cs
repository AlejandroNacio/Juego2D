using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Juego"); // Cambia por el nombre exacto de tu escena
    }

    public void Creditos()
    {
        SceneManager.LoadScene("Creditos"); // Si vas a crear una escena aparte para créditos
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}