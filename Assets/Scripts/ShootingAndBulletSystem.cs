using UnityEngine;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
[BurstCompile]
public partial struct ShootingAndBulletSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);
        if (SystemAPI.TryGetSingleton<PlayerInputData>(out var input) && input.IsShooting)
        {
            foreach (var (transform, player) in SystemAPI.Query<RefRO<LocalTransform>, RefRO<PlayerData>>())
            {
                Entity newBullet = ecb.Instantiate(player.ValueRO.BulletPrefab);
                ecb.SetComponent(newBullet, LocalTransform.FromPositionRotation(
                    transform.ValueRO.Position,
                    transform.ValueRO.Rotation
                 ));
            }
        }
        foreach (var(transform, bullet, entity) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<BulletData>>().WithEntityAccess())
        {
            transform.ValueRW.Position += transform.ValueRO.Forward() * bullet.ValueRO.Speed * deltaTime;
            bullet.ValueRW.LifeTime -= deltaTime;
            if (bullet.ValueRO.LifeTime <= 0)
            {
                ecb.DestroyEntity(entity);
            }
        }
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}
