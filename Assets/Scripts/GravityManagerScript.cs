using System.Collections;
using System.Collections.Generic;
using UnityEngine;

enum GravityDataType { Location, Vector, Transform};

public class GravityManagerScript : MonoBehaviour {

    private static GravityManagerScript _instance = null;
    public static GravityManagerScript Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<GravityManagerScript>();
                if (_instance == null)
                {
                    var gravityManagerObject = new GameObject("_GravityManager");
                    _instance = gravityManagerObject.AddComponent<GravityManagerScript>();
                }
            }

            return _instance;
        }
        protected set { _instance = value; }
    }

    protected GravityManagerScript()
    {

    }

    [SerializeField]
    private GravityDataType gravityDataType = GravityDataType.Location;
    [SerializeField]
    private Vector3 gravityVectorData;
    #pragma warning disable 0649
    [SerializeField]
    private Transform gravityCenterTransform;
    #pragma warning restore 0649


    // Use this for initialization
    void Start ()
    {
		if(GravityManagerScript.Instance == null)
        {
            GravityManagerScript.Instance = this;
        }
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public Vector3 GetGravityDirection(Transform querierTransform)
    {
        switch (gravityDataType)
        {
            case GravityDataType.Vector:
                return gravityVectorData.normalized;
                //break;
            case GravityDataType.Location:
                return (gravityVectorData - querierTransform.position).normalized;
                //break;
            case GravityDataType.Transform:
                return gravityCenterTransform == null ? Physics.gravity.normalized : (gravityCenterTransform.position - querierTransform.position).normalized;
            //break;
            default:
                return Physics.gravity.normalized;

        }

    }

}
