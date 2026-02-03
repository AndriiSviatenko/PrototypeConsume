using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    [SerializeField] private CharacterContext originalContext;
    [SerializeField] private CapsuleCollider capsuleCollider;

    [SerializeField] private Transform parentView;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private TriggerObserver triggerObserver;

    private GameInput _gameInput;
    private ComponentRepository _repo = new();

    public MoverComponent Mover => _repo.Get<MoverComponent>();
    public RotateComponent Rotate => _repo.Get<RotateComponent>();
    public ConsumeComponent Consume => _repo.Get<ConsumeComponent>();
    public MaskComponent Mask => _repo.Get<MaskComponent>();
    public CharacterSwitcher Switcher => _repo.Get<CharacterSwitcher>();

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _gameInput = new();
        _gameInput.Enable();

        var move = new MoverComponent(transform, characterController);
        move.UpdateConfig(originalContext.MoveConfig);

        var rotate = new RotateComponent(transform, cameraPivot);
        rotate.UpdateConfig(originalContext.RotateConfig);

        var mask = new MaskComponent();
        mask.SetOriginalCharacter(originalContext);

        var consume = new ConsumeComponent(triggerObserver);

        var colliderSetup = new ColliderSetup(capsuleCollider, characterController);

        var characterSwitcher = new CharacterSwitcher(parentView, _repo);

        colliderSetup.Apply(originalContext.ColliderConfig);

        _repo.Add(mask);
        _repo.Add(consume);
        _repo.Add(move);
        _repo.Add(rotate);
        _repo.Add(characterSwitcher);


        _repo.Play();
    }

    private void Update()
    {
        if (_gameInput.Interact.Consume.WasPerformedThisFrame())
        {
            Switcher.ConsumeCharacter();
        }

        if (_gameInput.Interact.ChangeCharacter.WasPerformedThisFrame())
        {
            Switcher.SwitchCharacter();
        }

        Mover.Move(_gameInput.Movement.Movement.ReadValue<Vector3>(), Time.deltaTime);

        _repo.Tick();
    }

    private void FixedUpdate() => _repo.FixedTick();

    private void LateUpdate()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        var input = new Vector2(
        mouse.delta.x.ReadValue(),
            mouse.delta.y.ReadValue()
        );

        Rotate.UpdateRotation(input, Time.deltaTime);

        _repo.LateTick();
    }

    private void OnDisable() => _gameInput.Disable();
    private void OnDestroy() => _repo.Stop();
}
