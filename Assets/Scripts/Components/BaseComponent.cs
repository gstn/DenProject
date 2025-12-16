
public class BaseComponent
{
    protected BaseCharacter owner;
    public BaseComponent(BaseCharacter owner)
    {
        this.owner = owner;
    }

    public BaseCharacter GetOwner()
    {
        return owner;
    }


    public virtual void OnComponentUpdate(float deltaTime)
    {

    }
}
