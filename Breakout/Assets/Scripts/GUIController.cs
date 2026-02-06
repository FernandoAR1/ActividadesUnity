using UnityEngine;
using TMPro;

public class GUIController : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI txtlives;
    // Referencia al texto para mostrar la puntuación en la interfaz
    [SerializeField] TextMeshProUGUI txtScore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnGUI()
    {
        // Actualizamos el texto de la puntuación
        txtScore.text = string.Format("{0,3:D3}", GameManager.Score);  // Formateamos a 3 dígitos

        // Actualizamos el texto del marcador de vidas
        txtlives.text = GameManager.Lives.ToString();
    }
}
