using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.UI;

public class EnergyManager : MonoBehaviour
{
    [Header("Energy Settings")]
    [SerializeField] private float maximumEnergy = 100f;
    [SerializeField] private float startingEnergy = 50f;
    [SerializeField] private float regenerationRate = 5f;
    public float Player1Energy { get; private set; }
    public float Player2Energy { get; private set; }
    [Header("Energy UI")]
    [SerializeField] private Slider player1EnergySlider;
    [SerializeField] private Slider player2EnergySlider;

    private void Start()
    {
        Player1Energy = startingEnergy;
        Player2Energy = startingEnergy;
    }

    private void Update()
    {
        Player1Energy = Mathf.Min(Player1Energy + regenerationRate * Time.deltaTime, maximumEnergy);
        Player2Energy = Mathf.Min(Player2Energy + regenerationRate * Time.deltaTime, maximumEnergy);
        player1EnergySlider.value = Player1Energy;
        player2EnergySlider.value = Player2Energy;
    }

    public bool SpendEnergy(int playerNumber, float amount)
    {
        if (playerNumber == 1)
        {
            if (Player1Energy < amount)
                return false;

            Player1Energy -= amount;
            player1EnergySlider.value = Player1Energy;
            return true;
        }

        if (playerNumber == 2)
        {
            if (Player2Energy < amount)
                return false;

            Player2Energy -= amount;
            player2EnergySlider.value = Player2Energy;
            return true;
        }

        return false;
    }



}
