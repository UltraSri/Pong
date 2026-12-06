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
        KeyCode powerKey = PlayerNumber == 1 ? KeyCode.Q : KeyCode.KeypadEnter;

        if(Input.GetKeyDown(powerKey))
        {
            ActivatePowerShot();
        }
    }

    private void ActivatePowerShot()
    {
        if(isArmed)
        {
            return;
        }

        if(!energyManager.SpendEnergy(PlayerNumber, energyCost))
        {
            return;
        }

        isArmed = true;

        Debug.Log("Player " + PlayerNumber + " Power Shot Activated!");
    }

    public float ConsumePowerShot()
    {
        if(!isArmed)
        {
            return 1f;
        }
        
        isArmed = false;
        return speedMultiplier;
    }
}
