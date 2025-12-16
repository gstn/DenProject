using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneratePlanetScript : MonoBehaviour {

    [Range(2,256)]
    public int res = 10;
    public Material facesMat;
    public PlanetConfig planetConfig;


    MeshFilter[] meshFilters = new MeshFilter[6];
    public PlanetFaceMesh[] faces = new PlanetFaceMesh[6];
    Vector3[] faceNormals =
    {
        new Vector3(0,0,1),
        new Vector3(0,1,0),
        new Vector3(1,0,0),
        new Vector3(0,0,-1),
        new Vector3(0,-1,0),
        new Vector3(-1,0,0)
    };

    public void GeneratePlanet ()
    {
        
        //foreach faces of the planet cube
        for (int i = 0; i < 6; i++)
        {
            GameObject faceGO = GameObject.Find(planetConfig.name+"_face_" + i);

            if (faceGO == null || faceGO.transform.parent != this.transform)
            {
                faceGO = new GameObject(planetConfig.name+ "_face_" + i);
            }

            faceGO.transform.localPosition = Vector3.zero;
            faceGO.transform.localRotation = Quaternion.identity;
            faceGO.layer = LayerMask.NameToLayer("Walkable");
            faceGO.transform.SetParent(gameObject.transform, false);

            if (meshFilters[i] == null)
            {
                meshFilters[i] = faceGO.GetComponent<MeshFilter>();
                if(meshFilters[i] == null)
                {
                    meshFilters[i] = faceGO.AddComponent<MeshFilter>();
                }

                if (facesMat != null)
                {
                    MeshRenderer meshRenderer = faceGO.GetComponent<MeshRenderer>();
                    if(meshRenderer == null)
                    {
                        meshRenderer = faceGO.AddComponent<MeshRenderer>();
                    }

                    meshRenderer.sharedMaterial = facesMat;
                }
                else
                {
                    Debug.LogWarning("GeneratePlanetScript: No faces material specified");
                }
                meshFilters[i].sharedMesh = new Mesh();
                meshFilters[i].sharedMesh.name = planetConfig.name+"_mesh_" +i;

                MeshCollider meshCollider = faceGO.GetComponent<MeshCollider>();
                if(meshCollider == null)
                {
                    meshCollider = faceGO.AddComponent<MeshCollider>();
                }

                meshCollider.sharedMesh = meshFilters[i].sharedMesh;

            }
            faces[i] = new PlanetFaceMesh(planetConfig, meshFilters[i].sharedMesh, faceNormals[i], res);
            faces[i].GeneratePlaneMesh();
        }


    }
}
