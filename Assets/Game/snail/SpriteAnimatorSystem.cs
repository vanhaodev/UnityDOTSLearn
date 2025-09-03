using Unity.Entities;
using Unity.Rendering;
using UnityEngine;

namespace Game.snail
{
    public partial struct SpriteAnimationSystem : ISystem
    {
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            foreach (var (anim, renderMeshArray) in
                     SystemAPI.Query<RefRW<SpriteAnimation>, RefRO<RenderMeshArray>>())
            {
                ref var animation = ref anim.ValueRW;

                // Cập nhật timer
                animation.Timer += deltaTime;
                float interval = 1f / animation.FrameRate;

                if (animation.Timer >= interval)
                {
                    animation.CurrentFrame = (animation.CurrentFrame + 1) % animation.TotalFrames;
                    animation.Timer -= interval;
                }

                // Update MaterialPropertyBlock cho frame riêng
                var mpb = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(mpb);          // lấy các property hiện tại
                mpb.SetFloat("_Frame", animation.CurrentFrame); // set frame riêng
                renderer.SetPropertyBlock(mpb);          // áp dụng cho renderer
            }
        }
    }
}