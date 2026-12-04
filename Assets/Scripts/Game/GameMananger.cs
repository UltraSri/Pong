using UnityEngine;

public class GameMananger : MonoBehaviour
{
    public static GameMananger Instance { get; private set; }

    private int player1Score;
    private int player2Score;

    private void Awake()
    {
        Instance = this;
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

        Debug.Log("Player 1:" + player1Score + 
        "Player 2:" + player2Score);
    }
}
