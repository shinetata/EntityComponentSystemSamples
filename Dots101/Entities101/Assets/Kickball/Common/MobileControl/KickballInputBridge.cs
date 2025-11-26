using System;
using UnityEngine;

namespace Tutorials.Kickball.Integrated
{
    public enum KickballAction
    {
        SpawnBall = 0,
        CarryOrDropBall = 1,
        KickBall = 2
    }

    /// <summary>
    /// 统一处理键鼠与虚拟摇杆/按钮输入，供 DOTS 系统查询。
    /// </summary>
    public static class KickballInputBridge
    {
        const string HorizontalAxis = "Horizontal";
        const string VerticalAxis = "Vertical";

        static readonly bool[] ActionQueue = new bool[Enum.GetValues(typeof(KickballAction)).Length];
        static Vector2 virtualMoveInput;
        static bool useVirtualInput;

        public static bool VirtualInputEnabled => useVirtualInput;

        public static void SetVirtualInputEnabled(bool enabled)
        {
            if (useVirtualInput == enabled)
            {
                return;
            }

            useVirtualInput = enabled;

            if (!enabled)
            {
                ResetVirtualState();
            }
        }

        public static void SetVirtualMove(Vector2 move)
        {
            if (!useVirtualInput)
            {
                return;
            }

            virtualMoveInput = Vector2.ClampMagnitude(move, 1f);
        }

        public static void QueueAction(KickballAction action)
        {
            if (!useVirtualInput)
            {
                return;
            }

            var index = (int)action;
            if (index < 0 || index >= ActionQueue.Length)
            {
                return;
            }

            ActionQueue[index] = true;
        }

        public static float GetAxis(string axisName)
        {
            if (!useVirtualInput)
            {
                return Input.GetAxis(axisName);
            }

            if (axisName == HorizontalAxis)
            {
                return virtualMoveInput.x;
            }

            if (axisName == VerticalAxis)
            {
                return virtualMoveInput.y;
            }

            return Input.GetAxis(axisName);
        }

        public static bool GetActionDown(KickballAction action)
        {
            if (!useVirtualInput)
            {
                return Input.GetKeyDown(GetDefaultKey(action));
            }

            var index = (int)action;
            if (index < 0 || index >= ActionQueue.Length)
            {
                return false;
            }

            if (!ActionQueue[index])
            {
                return false;
            }

            ActionQueue[index] = false;
            return true;
        }

        public static void ResetVirtualState()
        {
            virtualMoveInput = Vector2.zero;
            for (var i = 0; i < ActionQueue.Length; i++)
            {
                ActionQueue[i] = false;
            }
        }

        static KeyCode GetDefaultKey(KickballAction action)
        {
            switch (action)
            {
                case KickballAction.SpawnBall:
                    return KeyCode.Return;
                case KickballAction.CarryOrDropBall:
                    return KeyCode.C;
                case KickballAction.KickBall:
                    return KeyCode.Space;
                default:
                    return KeyCode.None;
            }
        }
    }
}
