using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FillingBarUIScript : MonoBehaviour
{

    public Image fillingBarImage;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void SetBarFillingRatio(float _ratio)
    {
        if (fillingBarImage != null)
        {
            fillingBarImage.fillAmount = _ratio;
        }
    }
}
