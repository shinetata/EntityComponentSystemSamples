using UnityEngine;
using UnityEngine.EventSystems;

namespace Tutorials.Kickball.Integrated
{
    /// <summary>
    /// 简易虚拟摇杆，负责计算归一化输入并推送给 KickballInputBridge。
    /// </summary>
    public class KickballVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] RectTransform background;
        [SerializeField] RectTransform handle;
        [SerializeField] float handleRange = 80f;
        [SerializeField] bool resetOnDisable = true;

        Vector2 currentInput;

        void Awake()
        {
            if (background == null)
            {
                background = transform as RectTransform;
            }
        }

        void OnEnable()
        {
            ApplyInput(currentInput);
        }

        void OnDisable()
        {
            if (!resetOnDisable)
            {
                return;
            }

            currentInput = Vector2.zero;
            ApplyInput(currentInput);
            KickballInputBridge.SetVirtualMove(Vector2.zero);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            UpdateInput(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateInput(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            currentInput = Vector2.zero;
            ApplyInput(currentInput);
            KickballInputBridge.SetVirtualMove(Vector2.zero);
        }

        void UpdateInput(PointerEventData eventData)
        {
            if (background == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position,
                    eventData.pressEventCamera, out var localPoint))
            {
                return;
            }

            var size = background.rect.size;
            if (size.sqrMagnitude <= 0f)
            {
                return;
            }

            var normalized = new Vector2(
                Mathf.Clamp(localPoint.x / (size.x * 0.5f), -1f, 1f),
                Mathf.Clamp(localPoint.y / (size.y * 0.5f), -1f, 1f));

            currentInput = Vector2.ClampMagnitude(normalized, 1f);
            ApplyInput(currentInput);
            KickballInputBridge.SetVirtualMove(currentInput);
        }

        void ApplyInput(Vector2 value)
        {
            if (handle != null)
            {
                handle.anchoredPosition = value * handleRange;
            }
        }
    }
}
