using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFacingFillingBarScript : FillingBarUIScript
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Camera.main != null)
        {
            Vector3 forward2D = Camera.main.transform.forward;
            Vector3 up2D = Camera.main.transform.up;
            this.transform.rotation = Quaternion.LookRotation(forward2D.normalized, up2D.normalized);
        }

    }
}
