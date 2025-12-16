using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWaterTanksHUDManager : MonoBehaviour
{
    private Dictionary<WaterTanksComponent, FillingBarUIScript> componentToUIWaterTanks = new Dictionary<WaterTanksComponent, FillingBarUIScript>();
    public GameObject waterTankBarPrefab;
    public Transform waterTanksContainer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateNewWaterTankBar(WaterTanksComponent ownerComponent)
    {
        if (waterTanksContainer != null && false == componentToUIWaterTanks.ContainsKey(ownerComponent))
        {
            GameObject waterTankUI = GameObject.Instantiate(waterTankBarPrefab, waterTanksContainer);
            FillingBarUIScript waterTankFillingBarScript = waterTankUI.GetComponent<FillingBarUIScript>();
            if(waterTankFillingBarScript != null)
            {
                ownerComponent.SetUIElement(waterTankFillingBarScript);
            }
        }
    }
}
