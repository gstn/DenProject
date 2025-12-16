using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class WaterTanksComponent : ResourcesTankComponent
{

    //we are not using bool, since safe zone can probably overlap each other
    private int iInSafeZoneCount = 0;
    private float fWaterDecreaseRatio = 1.0f;
    private float fWaterRefillRatio = 2.0f;
    private float fPendingWater = 0.0f;
    private FillingBarUIScript ui;


    public WaterTanksComponent(BaseCharacter owner) : base(owner)
    {
        owner.RegisterComponentUpdate(this);
    }

    public WaterTanksComponent(BaseCharacter owner, int iTankMaxCapacity) : base(owner, iTankMaxCapacity)
    {
        owner.RegisterComponentUpdate(this);
    }

    public void SetUIElement(FillingBarUIScript uiScript)
    {
        ui = uiScript;
        OnAmountChangedEvent.AddListener((a, b) => { uiScript.SetBarFillingRatio(GetResourcesAmountRatio()); });
    }

    public override void OnComponentUpdate(float fDeltaTime)
    {
        //we are not in a safe zone
       if(iInSafeZoneCount < 1)
       {
            //since WaterTanksComponent inherit from ResourceComponent, who is using INT type resources
            // we have to wait until we have enough resource to deplete, in that case one unit of water
            if( Mathf.Abs(fPendingWater)  > 1)
            {
                fPendingWater -= 1.0f; // keeping the leftover for the next depletion (when we have enough to deplete)
                ChangeResourcesAmount(-1); // remove one water unit from the tank
            }
            //accumulate water to deplete aver time
            fPendingWater += fDeltaTime * fWaterDecreaseRatio;
       }
    }

    public void OnSafeZoneOverlappingEventChanged(bool isEntering/*isEntering*/)
    {
        if(isEntering)
        {
            iInSafeZoneCount++;
        }
        else
        {
            iInSafeZoneCount--;
        }

        iInSafeZoneCount = Mathf.Max(0, iInSafeZoneCount);
    }
}
