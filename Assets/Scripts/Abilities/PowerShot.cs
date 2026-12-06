using UnityEngine;

public class PowerShot : MonoBehaviour
{
    [Header("Power Shot Settings")]
    [SerializeField] private float energyCost = 30f;
    [SerializeField] private float speedMultiplier = 2f;

    [Header("References")]
    [SerializeField] private int PlayerNumber;
    [SerializeField] private EnergyManager energyManager;

    private bool isArmed;

    private void Update()
    {
        bool powerKeyPressed = PlayerNumber == 1
            ? Input.GetKeyDown(KeyCode.Q)
            : Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

        if (powerKeyPressed)
        {
            ActivatePowerShot();
        }
    }

    private void ActivatePowerShot()
    {
        if (isArmed)
        {
            Debug.Log("Power Shot is already activated!");
            return;
        }

        if (energyManager == null || !energyManager.SpendEnergy(PlayerNumber, energyCost))
        {
            return;
        }

        isArmed = true;
        Debug.Log("Player " + PlayerNumber + " Power Shot Activated!");
    }

    public float ConsumePowerShot()
    {
        if (!isArmed)
        {
            return 1f;
        }

        isArmed = false;
        Debug.Log("Player " + PlayerNumber + " Power Shot Consumed!");
        return speedMultiplier;
    }
}