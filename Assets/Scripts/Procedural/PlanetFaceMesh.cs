using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlanetFaceMesh {

    public Mesh _mesh;
    private PlanetConfig _planetConfig;
    private Vector3 _faceNormal;
    private Vector3 _axisA, _axisB;
    private int _resolution = 10;

    private Vector3[] vertices;
    private int[] triangles;
    private Vector2[] uvs;
    public Texture2D heightMap;

    private INoiseLayer[] noiseLayers;

    public PlanetFaceMesh(PlanetConfig _planetConfig, Mesh _mesh, Vector3 _faceNormal, int _resolution)
    {
        this._planetConfig = _planetConfig;
        this._mesh = _mesh;
        this._faceNormal = _faceNormal;
        this._resolution = _resolution;
        _axisA = new Vector3(this._faceNormal.y, this._faceNormal.z, this._faceNormal.x);
        _axisB = Vector3.Cross(this._faceNormal, _axisA);

        noiseLayers = new INoiseLayer[_planetConfig.noiseConfigs.Length];

        for(int i = 0; i < _planetConfig.noiseConfigs.Length; i++)
        {
            switch (_planetConfig.noiseConfigs[i].noiseType)
            {
                case ENoiseType.BasicNoise:
                    noiseLayers[i] = new BasicNoiseLayer(_planetConfig.noiseConfigs[i]);
                    break;
                case ENoiseType.SharpNoise:
                    noiseLayers[i] = new SharpNoiseLayer(_planetConfig.noiseConfigs[i]);
                    break;
                default:
                    noiseLayers[i] = new BasicNoiseLayer(_planetConfig.noiseConfigs[i]);
                    break;
            }
        }
    }

    public void GeneratePlaneMesh()
    {
        if (_planetConfig == null)
        {
            Debug.LogError("No planetconfig attached to this script");
            return;
        }

        vertices = new Vector3[_resolution * _resolution];
        triangles = new int[(_resolution-1) * (_resolution-1) * 6];
        uvs = new Vector2[vertices.Length];
        heightMap = new Texture2D(_resolution, _resolution);
        //create vertices positions
        Vector3 unitPoint = new Vector3(
            1.0f / (float)(_resolution - 1),
            1.0f / (float)(_resolution - 1),
            0
            );
        for (int y = 0, verticeIndex = 0, triangleIndex = 0; y < _resolution; y++)
        {
            for (int x = 0; x < _resolution; x++, verticeIndex++)
            {
                vertices[verticeIndex] = new Vector3(x, y); // x and y between [0; _resoltion]

                vertices[verticeIndex].Scale(unitPoint); // x and y  bewtween [0;1]
                uvs[verticeIndex] = new Vector2(vertices[verticeIndex].x, vertices[verticeIndex].y);

                vertices[verticeIndex] *= 2.0f; // x and y  between [0;2]
                vertices[verticeIndex] -= Vector3.one; // x and y between [-1;1]
                vertices[verticeIndex] = vertices[verticeIndex].x * _axisA + vertices[verticeIndex].y * _axisB;
                vertices[verticeIndex] += _faceNormal;

                //transform cube into sphere by normalizing vertices's coordinates
                vertices[verticeIndex].Normalize();

                //calculate noise
                float noiseValue = 0.0f;
                float maskValue = 1.0f;
                if (noiseLayers.Length > 0)
                {    
                    for (int i = 0; i < noiseLayers.Length; i++)
                    {
                        if (noiseLayers[i].IsEnabled())
                        {
                            if (noiseLayers[i].IsMaskLayer())
                            {
                                maskValue = noiseLayers[i].Evaluate(vertices[verticeIndex]);
                            }
                            else
                            {
                                //add noise
                                noiseValue += noiseLayers[i].Evaluate(vertices[verticeIndex]) * maskValue;
                            }
                        }
                    }
                }


               
                vertices[verticeIndex]*= this._planetConfig.radius + (this._planetConfig.heightMax * noiseValue);

                heightMap.SetPixel(x, y, new Color(noiseValue, noiseValue, noiseValue, 1.0f));


                //create quad
                if (x != _resolution - 1 &&  y != _resolution - 1)
                {
                    triangles[triangleIndex+0] = verticeIndex;
                    triangles[triangleIndex+1] = verticeIndex + _resolution + 1;
                    triangles[triangleIndex+2] = verticeIndex + _resolution;

                    triangles[triangleIndex+3] = verticeIndex;
                    triangles[triangleIndex+4] = verticeIndex + 1;
                    triangles[triangleIndex+5] = verticeIndex + _resolution + 1;
                    triangleIndex += 6;
                }
            }
        }

        _mesh.Clear();
        _mesh.vertices = vertices;
        _mesh.uv = uvs;
        _mesh.triangles = triangles;
        //_mesh.Optimize();
        _mesh.RecalculateNormals();

        //_mesh.RecalculateTangents();
        heightMap.Apply();
        /*byte[] _bytes = heightMap.EncodeToPNG();
        var dirPath = Application.dataPath;
        System.IO.File.WriteAllBytes(Application.dataPath+"/"+ _mesh.name+"_heighmap.png", _bytes);*/
    }

}
