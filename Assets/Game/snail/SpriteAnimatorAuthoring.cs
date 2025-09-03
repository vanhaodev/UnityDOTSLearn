using Unity.Entities;
using Unity.Rendering;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Game.snail
{
    // Authoring component
    public class SpriteAnimationAuthoring : MonoBehaviour
    {
        public Material Material;   // Kéo trực tiếp material
        public float FrameRate = 6f;

        class Baker : Baker<SpriteAnimationAuthoring>
        {
            public override void Bake(SpriteAnimationAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Renderable);

                int totalFrames = 1;

#if UNITY_EDITOR
                if (authoring.Material != null && authoring.Material.mainTexture is Texture2DArray texArray)
                {
                    totalFrames = texArray.depth; // số layer trong Texture2D Array = tổng frame
                }
#endif

                AddComponent(entity, new SpriteAnimation
                {
                    TotalFrames = totalFrames,
                    FrameRate = authoring.FrameRate,
                    CurrentFrame = 0,
                    Timer = 0f
                });
            }
        }
    }

    public struct SpriteAnimation : IComponentData
    {
        public int TotalFrames;    // Tổng frame
        public float FrameRate;    // frame/sec
        public int CurrentFrame;   // frame đang hiển thị
        public float Timer;        // đếm thời gian giữa frame
    }
}
