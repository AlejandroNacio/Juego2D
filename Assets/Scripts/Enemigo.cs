using UnityEngine;
using UnityEngine.SceneManagement;

public class Enimigo : MonoBehaviour
{
    // Asegúrate de que esta etiqueta coincida con la de tu personaje principal ("Player")
    public string playerTag = "Player"; 

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica si el objeto con el que colisionamos tiene la etiqueta del jugador
        if (other.CompareTag(playerTag))
        {
            // Obtiene el índice de la escena activa
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            
            // Recarga la escena para reiniciar el nivel
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}
