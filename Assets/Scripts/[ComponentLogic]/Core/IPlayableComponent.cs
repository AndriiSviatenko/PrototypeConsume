public interface IPlayableComponent : IComponent
{
    bool IsStop { get; }
    void Play();
    void Stop();
}
