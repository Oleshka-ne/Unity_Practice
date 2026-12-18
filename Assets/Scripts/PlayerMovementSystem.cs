using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct PlayerMovementSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.TryGetSingleton<PlayerInputData>(out var input))
            return;

        float deltaTime = SystemAPI.Time.DeltaTime;

        foreach (var (transform, player, dashState) in
                 SystemAPI.Query<RefRW<LocalTransform>, RefRO<PlayerData>, RefRW<PlayerDashState>>())
        {
            if (dashState.ValueRO.CooldownTimer > 0f)
            {
                dashState.ValueRW.CooldownTimer -= deltaTime;
            }
            if (input.IsDashing && dashState.ValueRO.CooldownTimer <= 0f && dashState.ValueRO.DashTimer <= 0f)
            {
                dashState.ValueRW.DashTimer = player.ValueRO.DashDuration;
                dashState.ValueRW.CooldownTimer = player.ValueRO.DashCooldown;

                float3 inputDir = new float3(input.MoveDirection.x, 0f, input.MoveDirection.y);
                if (math.lengthsq(inputDir) > 0.01f)
                {
                    dashState.ValueRW.DashDirection = math.normalize(inputDir);
                }
                else
                {
                    dashState.ValueRW.DashDirection = transform.ValueRO.Forward();
                }
            }
            if (dashState.ValueRO.DashTimer > 0f)
            {
                dashState.ValueRW.DashTimer -= deltaTime;
                transform.ValueRW.Position += dashState.ValueRO.DashDirection * player.ValueRO.DashSpeed * deltaTime;
                transform.ValueRW.Rotation = quaternion.LookRotationSafe(dashState.ValueRO.DashDirection, math.up());
            }
            else
            {
                float3 moveVector = new float3(input.MoveDirection.x, 0f, input.MoveDirection.y);
                if (math.lengthsq(moveVector) > 1f)
                {
                    moveVector = math.normalize(moveVector);
                }

                transform.ValueRW.Position += moveVector * player.ValueRO.MoveSpeed * deltaTime;

                if (math.lengthsq(moveVector) > 0.01f)
                {
                    transform.ValueRW.Rotation = quaternion.LookRotationSafe(moveVector, math.up());
                }
            }
        }
    }
}
