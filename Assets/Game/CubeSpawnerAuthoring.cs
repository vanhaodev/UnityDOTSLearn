using Unity.Entities;
using UnityEngine;

public class CubeSpawnerAuthoring : MonoBehaviour
{
    public GameObject prefab;
    public int count = 10000;

    class Baker : Baker<CubeSpawnerAuthoring>
    {
        public override void Bake(CubeSpawnerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new CubeSpawner
            {
                prefab = GetEntity(authoring.prefab, TransformUsageFlags.Renderable),
                count = authoring.count
            });
        }
    }
}

public struct CubeSpawner : IComponentData
{
    public Entity prefab;
    public int count;
}