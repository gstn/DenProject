using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthHUDManager : MonoBehaviour
{
    public Transform healthContainer;
    public GameObject healthPointPrefab;
    private int _currentHealth = 0;
    public int _heathMax = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitFromHealthComponent(HealthComponent healthComponent)
    {
        healthComponent.OnAmountChangedEvent.AddListener((curr, prev) => { SetCurrentHealth(curr); });
        SetHealthMax(healthComponent.CurrentDurability);
    }

    public void SetHealthMax(int healthMax)
    {
        this._heathMax = healthMax;

        if (healthMax < healthContainer.childCount)
        {
            //too much life point, remove unecessary ones
            for (int i = healthMax; i < healthContainer.childCount; i++)
            {
                Transform child = healthContainer.GetChild(i);
                GameObject.Destroy(child);
            }
        }
        else if (healthMax > healthContainer.childCount)
        {
            //add health point sprite to container
            for (int i = healthContainer.childCount; i < healthMax; i++)
            {
                var healthPoint = GameObject.Instantiate(healthPointPrefab, healthContainer);
            }
        } 

    }

    public void SetCurrentHealth( int currentHealth)
    {
        this._currentHealth = currentHealth;
        for (int i = 0; i < healthContainer.childCount; i++)
        {
            Image childImage = healthContainer.GetChild(i).GetComponentInChildren<Image>();
            if(childImage != null)
            {
                Color childColor = childImage.color;
                childColor.a = i < currentHealth ? 1.0f : 0.5f;
                childImage.color = childColor;
            }
        }
    }
}
