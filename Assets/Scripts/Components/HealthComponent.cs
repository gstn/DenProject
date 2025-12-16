using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthComponent : ResourcesTankComponent
{
    public HealthComponent(BaseCharacter owner) : base(owner)
    {
    }

    public HealthComponent(BaseCharacter owner, int durabilityMax) : base(owner, durabilityMax)
    {
    }

}
