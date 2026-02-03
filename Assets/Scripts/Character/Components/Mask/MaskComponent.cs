using UnityEngine;

public class MaskComponent : IPlayableComponent
{
    private CharacterContext _originalMask;
    private CharacterContext _fakeMask;
    private bool _isOriginalCharacter = true;

    public bool IsStop { get; private set; }
    public bool IsOriginalCharacter => _isOriginalCharacter;

    public void Play() => IsStop = false;
    public void Stop() => IsStop = true;

    public void SetOriginalCharacter(CharacterContext character)
    {
        _originalMask = character;
    }

    public void SetFakeCharacter(CharacterContext character)
    {
        _fakeMask = character;
    }

    public CharacterContext SwitchCharacter()
    {
        if (IsStop) return null;

        _isOriginalCharacter = !_isOriginalCharacter;
        return _isOriginalCharacter ? _originalMask : _fakeMask;
    }

    public CharacterContext GetCurrentContext()
    {
        if (IsOriginalCharacter)
            return _originalMask;
        else
            return _fakeMask;
    }
    public CharacterContext GetOriginalContext() => _originalMask;
    public CharacterContext GetFakeContext() => _fakeMask;
}