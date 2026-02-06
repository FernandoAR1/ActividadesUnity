using UnityEngine;
using TMPro;
using System.Collections;
public class GameManager : MonoBehaviour
{
    const int LIVES = 3;
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtMaxScore;
    [SerializeField] TextMeshProUGUI txtMessage;
    //Array paara las imágenes que marcan las vidas 
    [SerializeField] GameObject[] imgLives;

    int score;
    int maxScore;
    //Inicializamos las vidas a la constante 
    int lives = LIVES;
    static GameManager instance;

    // Método estático para obtener la instancia del GameManager
    public static GameManager GetInstance()
    {
        return instance;
    }

    // Función Awake se ejecuta cuando se instancia el objeto
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Evitar que el objeto se destruya al cambiar de escena
        }
        else if (instance != this)
        {
            // Si ya existe una instancia, destruimos el nuevo GameManager para mantener la singularidad
            Destroy(gameObject);
        }
    }
    private void OnGUI()
    {
        for (int i = 0; i < imgLives.Length; i++)
        {
            imgLives[i].SetActive(i < lives);
        }
        txtScore.text = string.Format("{0,4:D4}", score);
    }

    public void añadirPuntos(int puntos)
    {
        score += puntos;
        if (score % 200 == 0)
        {
            anadirVida();
        }
        if (score > maxScore)
        {
            maxScore = score;
            txtMaxScore.text = string.Format("{0,4:D4}", maxScore);
        }
    }

    public void perderVida()
    {
        lives--;
        if (lives > 0)
        {
            imgLives[lives].SetActive(false);
        }
        
        if (lives <= 0)
        {
            txtMessage.gameObject.SetActive(true);
            score = 0;
            lives = LIVES;
            txtScore.text = "0000";
            imgLives[0].SetActive(true);
            imgLives[1].SetActive(true);
            imgLives[2].SetActive(true);
        }

    }
    
    public void anadirVida()
    {
        if (lives < LIVES)
        {
            imgLives[lives].SetActive(true);
            lives++;
        }
    }

}