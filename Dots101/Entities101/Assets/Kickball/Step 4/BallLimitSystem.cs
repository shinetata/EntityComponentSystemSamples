// using System.Linq;
// using Tutorials.Kickball.Step1;
// using Tutorials.Kickball.Step3;
// using Unity.Burst;
// using Unity.Collections;
// using Unity.Entities;
// using Unity.Mathematics;
//
// namespace Tutorials.Kickball.Step4
// {
//     /// <summary>
//     /// 防止场景中的球体数量超过配置阈值，通过 BeginSimulation ECB 自动销毁多余球。
//     /// </summary>
//     public partial struct BallLimitSystem : ISystem
//     {
//         private EntityQuery ballQuery;
//         
//         public void OnCreate(ref SystemState state)
//         {
//             state.RequireForUpdate<Config>();
//             ballQuery = SystemAPI.QueryBuilder()
//                 .WithAll<Ball>()
//                 .Build();
//         }
//
//
//         public void OnUpdate(ref SystemState state)
//         {
//             var config = SystemAPI.GetSingleton<Config>();
//             if (config.MaxBallCount <= 0)
//             {
//                 return;
//             }
//
//             var maxBallCount = math.max(1, config.MaxBallCount);
//             var currentCount = ballQuery.CalculateEntityCount();
//             if (currentCount <= maxBallCount)
//             {
//                 return;
//             }
//
//             var removeCount = currentCount - maxBallCount;
//             var ballEntities = ballQuery.ToEntityArray(state.WorldUpdateAllocator);
//             var ecbSystem = state.World.GetExistingSystemManaged<BeginSimulationEntityCommandBufferSystem>();
//             var ecb = ecbSystem.CreateCommandBuffer();
//
//             for (int i = 0; i < removeCount && i < ballEntities.Length; i++)
//             {
//                 ecb.DestroyEntity(ballEntities[i]);
//             }
//
//         }
//     }
// }