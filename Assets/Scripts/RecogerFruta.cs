using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RecogerFruta : MonoBehaviour
{
    private int contador = 0;

    
    [Header("UI y Objetivo")]
    public TextMeshProUGUI textoContador;
    public int objetivoFruta = 4; 
    
    [Header("Transición de Nivel")]
    public string siguienteEscena; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("recolectable"))
        {
            contador++;
            
            Destroy(other.gameObject); 
            
            ActualizarTexto();

            if (contador >= objetivoFruta)
            {
                SceneManager.LoadScene("Victoria");
            }
        }
    }
    
    void Start()
    {
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (textoContador != null)
        {
            textoContador.text = "Frutas: " + contador + " / " + objetivoFruta;
        }
    }

}
