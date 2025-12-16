using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHUDManager : MonoBehaviour
{

    public PlayerHealthHUDManager healthHUDManager;
    public PlayerWaterTanksHUDManager waterTanksHUDManager;
    // Start is called before the first frame update
    void Awake()
    {
        //trying to get HUD managers if not set through inspector
        if(healthHUDManager == null)
        {
            healthHUDManager = GameObject.FindObjectOfType<PlayerHealthHUDManager>();
        }

        if(waterTanksHUDManager == null)
        {
            waterTanksHUDManager = GameObject.FindObjectOfType<PlayerWaterTanksHUDManager>();
        }
    }

    public void AddWaterTankUI(WaterTanksComponent waterTankComponent)
    {
        if (waterTanksHUDManager == null)
        {
            waterTanksHUDManager = GameObject.FindObjectOfType<PlayerWaterTanksHUDManager>();
        }

        if (waterTanksHUDManager != null)
        {
            waterTanksHUDManager.CreateNewWaterTankBar(waterTankComponent);
        }
        else
        {
            Debug.LogWarning("PlayerWaterTanksHUDManager is missing, not present in the scene !");
        }
    }

    public void InitHealthHUD(HealthComponent playerHealthComponent)
    {
        if (healthHUDManager == null)
        {
            healthHUDManager = GameObject.FindObjectOfType<PlayerHealthHUDManager>();
        }

        if (healthHUDManager != null)
        {
            healthHUDManager.InitFromHealthComponent(playerHealthComponent);
        }
        else
        {
            Debug.LogWarning("PlayerHealthHUDManager is missing, not present in the scene !");
        }

    }
}
