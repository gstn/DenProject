using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerVolumeScript : MonoBehaviour
{
    public Collider _Trigger;
    public CharacterOverlapEvent onTriggerEventCallBack;
    // Start is called before the first frame update
    void Start()
    {
        if(this._Trigger == null) 
        {
            this._Trigger = this.GetComponent<Collider>();
        }
        this._Trigger.isTrigger = true;
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        CharacterControllerScript characterController = other.gameObject.GetComponent<CharacterControllerScript>();
        if (characterController != null)
        {
            onTriggerEventCallBack.Invoke(this, true /*isEntering*/);
            characterController.OnCharacterOverlapEvent.Invoke(this, true /*enter*/);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CharacterControllerScript characterController = other.gameObject.GetComponent<CharacterControllerScript>();
        if (characterController != null)
        {
            onTriggerEventCallBack.Invoke(this, false /*isEntering*/);

            characterController.OnCharacterOverlapEvent.Invoke(this, false /*enter*/);
        }
    }

}
