using UnityEngine;
using TMPro;

public class VictoryUI : MonoBehaviour
{
   [SerializeField] private GameObject victoryPanel;
   [SerializeField] private TMP_Text winnerText;

   public void ShowWinner(int playerNumber)
    {
        victoryPanel.SetActive(true);

        winnerText.text = "PLAYER" + playerNumber + " WINS!";

        winnerText.color = playerNumber == 1 ? Color.cyan : new Color(1f, 0.5f, 0f); // Orange color for Player 2
    }
}
