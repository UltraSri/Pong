using System.Collections;
using UnityEngine;

public class PaddleBoost : MonoBehaviour
{
    [Header("Boost Settings")]
    [SerializeField] private float boostMultiplier = 2f;
    [SerializeField] private float boostDuration = 2f;
    [SerializeField] private float energyCost = 20f;

    [Header("References")]
    [SerializeField] private int playerNumber;
    [SerializeField] private PaddleMovement paddle;
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private AbilityNotification notification;

    private bool isBoosting = false;

    private void Update()
    {
        KeyCode boostKey = playerNumber ==1 ? KeyCode.LeftShift : KeyCode.RightShift;

        if(Input.GetKeyDown(boostKey))
        {
            ActivateBoost();
        }
    }

    private void ActivateBoost()
    {
        if(isBoosting)
        return;

       if(!energyManager.SpendEnergy(playerNumber, energyCost))
        {
            notification.ShowMessage("NOT ENOUGH ENERGY!", Color.white);
            return;
        }

        notification.ShowMessage(
            "PLAYER " + playerNumber + ": PADDLE BOOST ACTIVATED!",
            playerNumber == 1 ? Color.cyan : new Color(1f, 0.5f, 0f));

            StartCoroutine(BoostRoutine());
    }

    private IEnumerator BoostRoutine()
    {
        isBoosting = true;
        paddle.SetSpeedMultiplier(boostMultiplier);
        yield return new WaitForSeconds(boostDuration);
        paddle.SetSpeedMultiplier(1f);
        isBoosting = false;
    }
}
