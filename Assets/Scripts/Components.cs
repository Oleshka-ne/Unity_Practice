using Unity.Entities;
using Unity.Mathematics;
public struct PlayerData : IComponentData
{
    public float MoveSpeed;
    public Entity BulletPrefab;
    public float DashSpeed;
    public float DashDuration;
    public float DashCooldown;
}
public struct PlayerDashState : IComponentData
{
    public float DashTimer; 
    public float CooldownTimer;  
    public float3 DashDirection;
}
public struct BulletData : IComponentData
{
    public float Speed;
    public float LifeTime;
}
public struct PlayerInputData : IComponentData
{
    public float2 MoveDirection;
    public bool IsShooting;
    public bool IsDashing;
}
