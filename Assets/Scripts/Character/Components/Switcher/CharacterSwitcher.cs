using UnityEngine;

public class CharacterSwitcher : IPlayableComponent
{
    private readonly Transform _parentView;
    private readonly ComponentRepository _repo;

    public bool IsStop { get; private set; }

    private MaskComponent _mask;
    private ConsumeComponent _consume;
    private ColliderSetup _colliderSetup;

    private CharacterContext _fakeContext;

    public CharacterSwitcher(
        Transform parentView,
        ComponentRepository repo)
    {
        _parentView = parentView;
        _repo = repo;
    }


    public void Play()
    {
        IsStop = false;

        _mask = _repo.Get<MaskComponent>();
        _consume = _repo.Get<ConsumeComponent>();
        _colliderSetup = _repo.Get<ColliderSetup>();
    }

    public void Stop()
    {
        IsStop = true;
    }

    public void ConsumeCharacter()
    {
        var consumedCharacter = _consume.GetConsumeCharacter;
        if (consumedCharacter == null) return;

        DestroyOldView();
        CreateNewView(consumedCharacter);

        _fakeContext = consumedCharacter;
        _mask.SetFakeCharacter(_fakeContext);
    }

    public void SwitchCharacter()
    {
        _mask.SwitchCharacter();

        if (_mask.IsOriginalCharacter)
        {
            SwitchToOriginal();
        }
        else
        {
            SwitchToFake();
        }
    }

    private void SwitchToOriginal()
    {
        var context = _mask.GetOriginalContext();

        SetViewActive(context, true);
        SetViewActive(_fakeContext, false);

        context.CharacterType = CharacterType.Prototype;

        UpdateComponents(context);
    }

    private void SwitchToFake()
    {
        if (_fakeContext == null) return;

        var context = _mask.GetOriginalContext();

        SetViewActive(context, false);
        SetViewActive(_fakeContext, true);

        context.CharacterType = _fakeContext.CharacterType;
 
        UpdateComponents(_fakeContext);
    }

    private void UpdateComponents(CharacterContext context)
    {
        var rotate = _repo.Get<RotateComponent>();
        rotate.UpdateConfig(context.RotateConfig);

        var moverComponent = _repo.Get<MoverComponent>();
        moverComponent.UpdateConfig(context.MoveConfig);

        _colliderSetup.Apply(context.ColliderConfig);
    }

    private void DestroyOldView()
    {
        if (_fakeContext?.View != null)
        {
            Object.Destroy(_fakeContext.View);
        }
    }

    private void CreateNewView(CharacterContext context)
    {
        context.gameObject.SetActive(false);

        var newView = Object.Instantiate(context.View, _parentView);
        newView.SetActive(false);

        context.View = newView;
    }

    private void SetViewActive(CharacterContext context, bool active)
    {
        if (context?.View != null)
        {
            context.View.SetActive(active);
        }
    }
}
