using UnityEngine;
using TMPro;

public class GameMananger : MonoBehaviour
{
    public static GameMananger Instance { get; private set; }

    private int player1Score;
    private int player2Score;
    [Header("Score Display")]
    [SerializeField] private TMP_Text player1ScoreText;
    [SerializeField] private TMP_Text player2ScoreText;

    private void Awake()
    {
        Instance = this;
        UpdateScoreDisplay();  
    }

    public void AddPoint(int playerNumber)
    {
        if(playerNumber == 1)
        {
            player1Score++;
        }
        else if(playerNumber ==2)
        {
            player2Score++;
        }
        UpdateScoreDisplay();
        Debug.Log($"Score — Player 1: {player1Score} | Player 2: {player2Score}");
    }

    private void UpdateScoreDisplay()
    {
        player1ScoreText.text = player1Score.ToString();
        player2ScoreText.text = player2Score.ToString();
    }
}
