using System;
using System.Collections;
using UnityEngine;

public class EnergyShield : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] private float energyCost = 4f;
    [SerializeField] private float shieldDuration = 5f;

    [Header("References")]
    [SerializeField] private int playerNumber;
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private GameObject sheildVisual;

    private bool isActive;

    private void Start()
    {
        if(sheildVisual != null)
        {
            sheildVisual.SetActive(false);
        }
    }

    private void Update()
    {
        KeyCode shieldKey = playerNumber == 1 ? KeyCode.E: KeyCode.RightControl;

        if(Input.GetKeyDown(shieldKey))
        {
            ActivateShield();
        }
    }

    private void ActivateShield()
    {
        if(isActive)
        return;

        if(!energyManager.SpendEnergy(playerNumber, energyCost))
        return;

        StartCoroutine(ShieldRoutine());
        Debug.Log("Energy Shield Activated!");
    }

    private IEnumerator ShieldRoutine()
    {
        isActive = true;

        if(sheildVisual != null)
        {
            sheildVisual.SetActive(true);
        }

        yield return new WaitForSeconds(shieldDuration);

        DeactivateShield();
    }

    public void DeactivateShield()
    {
        isActive = false;

        if(sheildVisual != null)
        {
            sheildVisual.SetActive(false);
        }
    }

    public bool IsActive => isActive;
}
