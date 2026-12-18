using UnityEngine;
using Unity.Entities;
using Unity.VisualScripting;
public struct EnemyData : IComponentData
{
    public float MoveSpeed;
    public int Health;
}
public class EnemyAuthoring : MonoBehaviour
{
    public float MoveSpeed = 3f;
    class Baker : Baker<EnemyAuthoring>
    {
        public override void Bake(EnemyAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EnemyData
            { MoveSpeed = authoring.MoveSpeed});

        }
    }

}
