public interface ILateTickableComponent : IComponent
{
    void LateTick(float delta);
}
