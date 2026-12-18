using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputBridge : MonoBehaviour
{
    public InputActionReference MoveAction;
    public InputActionReference FireAction;
    public InputActionReference DashAction;

    private EntityManager _entityManager;
    private Entity _inputEntity;

    void OnEnable()
    {
        if (MoveAction != null) MoveAction.action.Enable();
        if (FireAction != null) FireAction.action.Enable();
        if (DashAction != null) DashAction.action.Enable();
    }

    void Start()
    {
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _inputEntity = _entityManager.CreateEntity(typeof(PlayerInputData));
    }

    void Update()
    {
        if (!_entityManager.Exists(_inputEntity)) return;

        Vector2 move = MoveAction != null ? MoveAction.action.ReadValue<Vector2>() : Vector2.zero;
        bool shoot = FireAction != null && FireAction.action.WasPressedThisFrame();
        bool dash = DashAction != null && DashAction.action.WasPressedThisFrame();

        _entityManager.SetComponentData(_inputEntity, new PlayerInputData
        {
            MoveDirection = new float2(move.x, move.y),
            IsShooting = shoot,
            IsDashing = dash
        });
    }
}
