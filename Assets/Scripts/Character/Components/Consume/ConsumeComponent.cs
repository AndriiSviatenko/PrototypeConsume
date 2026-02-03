using UnityEngine;

public class ConsumeComponent : IPlayableComponent
{
    public bool IsStop { get; private set; }

    private TriggerObserver _triggerObserver;
    private CharacterContext _characterMaskable;
    public CharacterContext GetConsumeCharacter => _characterMaskable;

    public ConsumeComponent(TriggerObserver triggerObserver) => 
        _triggerObserver = triggerObserver;

    public void Play()
    {
        IsStop = false;
        _triggerObserver.TriggerEnter += OnEnter;
    }

    private void OnEnter(Collider collider)
    {
        if(collider.TryGetComponent(out CharacterContext character))
        {
            if(character.CharacterType != CharacterType.Prototype)
                _characterMaskable = character;
        }
    }

    public void Stop()
    {
        IsStop = true;
        _triggerObserver.TriggerEnter -= OnEnter;
    }
}
