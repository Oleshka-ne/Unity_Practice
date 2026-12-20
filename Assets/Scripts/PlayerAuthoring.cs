using UnityEngine;
using Unity.Entities;
public class PlayerAuthoring : MonoBehaviour
{
    public float MoveSpeed = 5f;
    public GameObject BulletPrefab;
    public float DashSpeed = 20f;
    public float DashDuration = 0.2f;
    public float DashCooldown = 1.5f;
    public float MaxHealth = 100f;
    public float StartHealth = 50f;
    class Baker : Baker<PlayerAuthoring>
    {
        public override void Bake(PlayerAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            Entity bulletEntity = GetEntity(authoring.BulletPrefab, TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerData
            {
                MoveSpeed = authoring.MoveSpeed,
                BulletPrefab = bulletEntity,
                DashSpeed = authoring.DashSpeed,
                DashDuration = authoring.DashDuration,
                DashCooldown = authoring.DashCooldown
            });
            AddComponent(entity, new PlayerDashState());
            AddComponent(entity, new HealthData
            { Current = authoring.StartHealth, Max = authoring.MaxHealth});
            AddComponent(entity, new TagComponent { Tag = EntityTag.Player });

        }
    }

}
