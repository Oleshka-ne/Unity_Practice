using UnityEngine;
using Unity.Entities;
public class CollisionTriggerAuthoring : MonoBehaviour
{
    public EntityTag TargetTags = EntityTag.Player;
    public CollisionEffectType Effect = CollisionEffectType.Heal;
    public float Value = 25f;
    public float Radius = 1.0f;
    public bool DestroyOnTrigger = true;
    class Baker : Baker<CollisionTriggerAuthoring>
    {
        public override void Bake(CollisionTriggerAuthoring authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new CollisionTriggerData
            {
                TargetTags = authoring.TargetTags,
                Effect = authoring.Effect,
                Radius = authoring.Radius,
                Value = authoring.Value,
                DestroyOnTrigger = authoring.DestroyOnTrigger   
            });
        }
    }

}
