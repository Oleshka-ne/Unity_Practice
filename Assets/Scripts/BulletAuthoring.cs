using UnityEngine;
using Unity.Entities;
public class BulletAuthoring : MonoBehaviour
{
    public float Speed = 15f;
    public float LifeTime = 3f;
    class Baker : Baker<BulletAuthoring>
    {
        public override void Bake(BulletAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new BulletData
            {
                Speed = authoring.Speed,
                LifeTime = authoring.LifeTime
            });
        }
    }

}
