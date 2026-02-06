using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;



public class GameManager : MonoBehaviour
{
    public static int Score { get; private set; } = 0;
    public static int Lives { get; private set; } = 5;

    public static int[] totalBricks = new int[] { 0, 16, 16 };

    public static void UpdateScore(int points)
    {
        Score += points;
    }

    public static void UpdateLives() { Lives--; }

    public static void ResetGame()
    {
        Score = 0;

        Lives = 5;

        SceneManager.LoadScene(0);
    }
}