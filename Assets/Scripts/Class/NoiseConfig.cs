using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ENoiseType : int { BasicNoise, SharpNoise };

public interface INoiseLayer
{
    float Evaluate(Vector3 coord);
    bool IsMaskLayer();
    bool IsEnabled();
}

[System.Serializable]
public class NoiseConfig
{
    public ENoiseType noiseType;
    public Vector3 offset;
    [Range(1, 8)]
    public int iterations = 1;
    [Range(0.0f, 5.0f)]
    public float amplitude;
    [Min(0.0f)]
    public float minValue;
    public float frenquency = 1.0f;
    [Range(0.0f, 1.0f)]
    public float opacity = 1.0f;
    public bool enabled = true;
    public bool isMask = false;

}

[System.Serializable]
public class BasicNoiseLayer : INoiseLayer
{
    protected Noise noise = new Noise(15);
    protected NoiseConfig noiseConfig;

    public BasicNoiseLayer(NoiseConfig noiseConfig)
    {
        this.noiseConfig = noiseConfig;
    }

    public bool IsMaskLayer() { return noiseConfig.isMask; }
    public bool IsEnabled() { return noiseConfig.enabled; }

    public virtual float Evaluate(Vector3 coord)
    {
        float noiseValue = 0;
        float frequency = noiseConfig.frenquency;
        float amplitude = 1;

        for (int i = 0; i < noiseConfig.iterations; i++)
        {
            float v = noise.Evaluate(coord * frequency + noiseConfig.offset);
            noiseValue += (v + 1) / 2.0f * amplitude; //noise between 0 and 1
            frequency *= noiseConfig.frenquency;
            amplitude *= noiseConfig.amplitude;
        }
        noiseValue = Mathf.Max(0.0f, noiseValue - noiseConfig.minValue);
        
        return noiseValue * noiseConfig.opacity;
    }
}

[System.Serializable]
public class SharpNoiseLayer : INoiseLayer
{
    protected Noise noise = new Noise();
    protected NoiseConfig noiseConfig;
    public SharpNoiseLayer(NoiseConfig noiseConfig) 
    {
        this.noiseConfig = noiseConfig;
    }

    public bool IsMaskLayer() { return noiseConfig.isMask; }
    public bool IsEnabled() { return noiseConfig.enabled; }


    public float Evaluate(Vector3 coord)
    {
        float noiseValue = 0;
        float frequency = noiseConfig.frenquency;
        float amplitude = 1;

        for (int i = 0; i < noiseConfig.iterations; i++)
        {
            float v = 1 - Mathf.Abs(noise.Evaluate(coord * noiseConfig.frenquency + noiseConfig.offset));
            noiseValue += (v + 1) / 2.0f * amplitude; //noise between 0 and 1
            frequency *= noiseConfig.frenquency;
            amplitude *= noiseConfig.amplitude;
        }

        noiseValue = Mathf.Max(0.0f, noiseValue - noiseConfig.minValue);
        
        return noiseValue * noiseConfig.opacity;
    }
}