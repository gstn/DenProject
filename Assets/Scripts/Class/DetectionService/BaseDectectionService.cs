using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IServiceDectection
{
    void OnStart();
    void Update();
}

public abstract class BaseDectectionService 
{
    public void OnStart()
    {
    }

    public void Update()
    {

    }
}
