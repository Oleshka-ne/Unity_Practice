using UnityEngine;
using Unity.Entities;
public class PlayerAuthoring : MonoBehaviour
{
    public float MoveSpeed = 5f;
    public GameObject BulletPrefab;
    public float DashSpeed = 20f;
    public float DashDuration = 0.2f;
    public float DashCooldown = 1.5f;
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
        }
    }

}
