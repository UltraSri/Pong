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
    [SerializeField] private int winningScore = 7;
    [SerializeField] private VictoryUI victoryUI;
    private bool gameOver = false;
    public bool IsGameOver => gameOver;

    private void Awake()
    {
        Instance = this;
        UpdateScoreDisplay();  
    }

    public void AddPoint(int playerNumber)
    {
        if(gameOver) return;
        if(playerNumber == 1)
        {
            player1Score++;
        }
        else if(playerNumber ==2)
        {
            player2Score++;
        }
        UpdateScoreDisplay();
        if(player1Score >= winningScore || player2Score >= winningScore)
        {
            gameOver = true;
            Time.timeScale = 0f;
            victoryUI.ShowWinner(player1Score >= winningScore ? 1 : 2);
            Debug.Log(player1Score >= winningScore? "Player 1 Wins!" : "Player 2 Wins!");
        }
        Debug.Log($"Score — Player 1: {player1Score} | Player 2: {player2Score}");
    }

    private void UpdateScoreDisplay()
    {
        player1ScoreText.text = player1Score.ToString();
        player2ScoreText.text = player2Score.ToString();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        player1Score = 0;
        player2Score = 0;
        gameOver = false;

        UpdateScoreDisplay();
        victoryUI.HideWinner();
        BallMovement ball = FindAnyObjectByType<BallMovement>();

        if(ball != null)
        {
            ball.transform.position = Vector3.zero;
            ball.RestartBall();
        }
    }
}
