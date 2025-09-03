using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
[BurstCompile]
public partial struct CubeSpawnerJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter ecb;
    public uint seed;

    void Execute([ChunkIndexInQuery] int sortKey, Entity entity, in CubeSpawner spawner)
    {
        var random = new Unity.Mathematics.Random(seed + (uint)(sortKey * 7919u + 1u));

        for (int i = 0; i < spawner.count; i++)
        {
            var cube = ecb.Instantiate(sortKey, spawner.prefab);

            // Set vị trí + scale
            ecb.SetComponent(sortKey, cube, LocalTransform.FromPositionRotationScale(
                new float3(random.NextFloat(-8f, 8f), random.NextFloat(-4.5f, 4.5f), 0f),
                quaternion.identity,
                0.05f
            ));

            // Thêm CubeData để MovementJob có thể đọc
            float2 dir = math.normalize(new float2(random.NextFloat(-1f,1f), random.NextFloat(-1f,1f)));
            float speed = random.NextFloat(0.05f, 0.1f);
            ecb.AddComponent(sortKey, cube, new CubeData { velocity = dir * speed });
        }


        // chỉ xóa spawner entity, không đụng tới cube
        ecb.DestroyEntity(sortKey, entity);
    }
}
