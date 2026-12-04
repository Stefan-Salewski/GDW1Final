using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance { get; private set; }

    [Header("Power Ups")]
    [SerializeField] private List<PowerUpData> availablePowerUps;
    private PowerUpData[] selectedPowerUps = new PowerUpData[2];

    [Header("UI")]
    [SerializeField] private GameObject selectionPanel;
    [SerializeField] private Button[] powerUpButtons;
    [SerializeField] private TextMeshProUGUI[] powerUpNames;
    [SerializeField] private TextMeshProUGUI[] powerUpDescriptions;
    [SerializeField] private Image[] powerUpBG;

    public float AttackSpeedBonus, DamageBonus, CooldownBonus, regenValue;
    public bool Splash = false;

    private Action onSelectionComplete;
    private int applicationCount;

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < powerUpButtons.Length; i++)
        {
            int index = i;
            powerUpButtons[i].onClick.AddListener(() => SelectPowerUp(index));
        }
    }

    public void StartPowerUpSelection(Action callback)
    {
        onSelectionComplete = callback;

        List<PowerUpData> remaining = new List<PowerUpData>(availablePowerUps);
        if (CooldownBonus >= 1)
        {
            //if we have 100% or more cdr we dont want the player to be able to have more since theres no point
            foreach (PowerUpData powerup in availablePowerUps)
            {
                if (powerup.type == PowerUpType.CooldownReduction)
                {
                    remaining.Remove(powerup);
                }

                //if the power up is the splash one and we already have it we dont want to see it again its a one of
                if (powerup.type == PowerUpType.Splash && Splash)
                {
                    remaining.Remove(powerup);
                }
            }
        }
        for (int i = 0; i < 2; i++)
        {
            selectedPowerUps[i] = getRandomPowerup(remaining);
            remaining.Remove(selectedPowerUps[i]);

            powerUpNames[i].text = selectedPowerUps[i].powerUpName;
            powerUpDescriptions[i].text = selectedPowerUps[i].description;
            powerUpBG[i].color = selectedPowerUps[i].color;
        }

        selectionPanel.SetActive(true);
    }

    public void SelectPowerUp(int index)
    {
        if (index < 0 || index >= selectedPowerUps.Length)
            return;

        PowerUpData selected = selectedPowerUps[index];

        ApplyPowerUp(selected);

        selectionPanel.SetActive(false);

        onSelectionComplete?.Invoke();
        onSelectionComplete = null;
    }

    private void ApplyPowerUp(PowerUpData powerUp)
    {
        switch (powerUp.type)
        {
            case PowerUpType.AttackSpeed:
                AttackSpeedBonus += powerUp.value / 100;
                break;
            
            case PowerUpType.Damage:
                DamageBonus += powerUp.value / 100;
                break;

            case PowerUpType.CooldownReduction:
                CooldownBonus += Mathf.Clamp(powerUp.value / 100, 0,1f);
                break;
            
            case PowerUpType.Regen:
                regenValue += powerUp.value / 100;
                break;
            
            case PowerUpType.Splash:
                Splash = true;
                break;
        }

        Debug.Log("Selected power up: " + powerUp.powerUpName);
    }
    
    PowerUpData getRandomPowerup(List<PowerUpData> _powerups)
    {
        int totalWeight = 0;
        for (int i = 0; i < _powerups.Count; i++)
        {
            totalWeight += _powerups[i].pickWeight;
        }
        int randomNumber = Random.Range(0, totalWeight);

        foreach (PowerUpData powerUp in _powerups)
        {
            if (randomNumber < powerUp.pickWeight)
            {
                return powerUp;
            }
            randomNumber -= powerUp.pickWeight;
        }
        //shouldnt happen
        return null;
    }
}