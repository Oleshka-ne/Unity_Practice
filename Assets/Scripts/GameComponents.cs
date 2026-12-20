using System;
using Unity.Entities;
[Flags]
public enum EntityTag : byte
{
    None = 0,
    Player = 1 << 0, // 1
    Enemy = 1 << 1, // 2
    Bullet = 1 << 2, // 4
    Pickup = 1 << 3  // 8
}
public enum CollisionEffectType : byte
{
    Heal = 0,
    Damage = 1
}
public struct TagComponent : IComponentData
{
    public EntityTag Tag;
}
public struct HealthData : IComponentData
{
    public float Current;
    public float Max;
}
public struct CollisionTriggerData : IComponentData
{
    public EntityTag TargetTags;
    public CollisionEffectType Effect;
    public float Value;
    public float Radius;
    public bool DestroyOnTrigger;
}
