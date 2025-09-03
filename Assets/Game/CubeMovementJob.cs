using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct CubeMovementJob : IJobEntity
{
    public float dt;
    public float2 min;
    public float2 max;

    void Execute(ref LocalTransform transform, ref CubeData cube)
    {
        float2 pos = transform.Position.xy + cube.velocity * dt;

        // Bounce trong phạm vi
        if (pos.x < min.x || pos.x > max.x) cube.velocity.x *= -1;
        if (pos.y < min.y || pos.y > max.y) cube.velocity.y *= -1;

        transform.Position = new float3(pos.x, pos.y, pos.y * 0.01f);

    }
}