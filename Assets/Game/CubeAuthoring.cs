using Unity.Entities;
using UnityEngine;
using Unity.Mathematics;

public class CubeAuthoring : MonoBehaviour
{
    public float2 initialVelocity = new float2(1f, 1f);

    class Baker : Baker<CubeAuthoring>
    {
        public override void Bake(CubeAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Renderable);

            AddComponent(entity, new CubeData
            {
                velocity = authoring.initialVelocity
            });
        }
    }
}

public struct CubeData : IComponentData
{
    public float2 velocity;
}