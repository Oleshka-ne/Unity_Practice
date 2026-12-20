using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
[BurstCompile]
public partial struct CollisionTriggerSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbSingletion = SystemAPI.GetSingleton < EndSimulationEntityCommandBufferSystem.Singleton>();
        var ecb = ecbSingletion.CreateCommandBuffer(state.WorldUnmanaged);
        foreach (var (triggerTransform, trigger, triggerEntity) in SystemAPI.Query<RefRO<LocalTransform>, RefRO<CollisionTriggerData>>().WithEntityAccess())
        {
            float radiusSq = trigger.ValueRO.Radius * trigger.ValueRO.Radius;
            bool triggered = false;
            foreach ( var(targetTransform, targetTag, targetHealth, targetEntity) in SystemAPI.Query<RefRO<LocalTransform>, RefRO<TagComponent>, RefRW<HealthData>>().WithEntityAccess())
            {
                if (triggerEntity == targetEntity) continue;
                if ((trigger.ValueRO.TargetTags & targetTag.ValueRO.Tag) == 0) continue;
                float distsq = math.distancesq(triggerTransform.ValueRO.Position, targetTransform.ValueRO.Position);
                if (distsq <= radiusSq)
                {
                    switch (trigger.ValueRO.Effect)
                    {
                        case CollisionEffectType.Heal:
                            targetHealth.ValueRW.Current = math.min(
                                targetHealth.ValueRO.Max,
                                targetHealth.ValueRO.Current + trigger.ValueRO.Value);
                            break;
                        case CollisionEffectType.Damage:
                            targetHealth.ValueRW.Current = math.max(
                                0f, targetHealth.ValueRO.Current - trigger.ValueRO.Value);
                            break;
                    }
                    triggered = true;
                    if (trigger.ValueRO.DestroyOnTrigger)
                        break;
                }
            }
            if (triggered && trigger.ValueRO.DestroyOnTrigger)
            {
                ecb.DestroyEntity(triggerEntity);
            }
        }
    }
}
