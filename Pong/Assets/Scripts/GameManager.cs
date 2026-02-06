using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    int p1Score;
    int p2Score;

    int p3Score;

    bool running = true;

    [SerializeField] TMP_Text txtP1Score;
    [SerializeField] TMP_Text txtP2Score;
    [SerializeField] TMP_Text txtP3Score;
    [SerializeField] GameObject pelota;

    public void AddPointP1()
    {
        p3Score = 0;
        txtP3Score.text = p3Score.ToString();
        p1Score++;
        txtP1Score.text = p1Score.ToString();
    }
    public void AddPointP2()
    {
        p3Score = 0;
        txtP3Score.text = p3Score.ToString();
        p2Score++;
        txtP2Score.text = p2Score.ToString();
    }

    public void addScore()
    {
        p3Score++;
        txtP3Score.text = p3Score.ToString();
    }

    void Start()
    {
        Cursor.visible = false;
        pelota.SetActive(true);
    }

    void Update()
    {
        if (!running && Input.GetKeyDown(KeyCode.Space))
        {
            // Activamos la pelota 
            pelota.SetActive(true);
            // Indicamos que el juego ha comenzado
            running = true;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}