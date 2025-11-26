using UnityEngine;
using UnityEngine.UI;

namespace Tutorials.Kickball.Integrated
{
    [RequireComponent(typeof(Button))]
    public class KickballActionButton : MonoBehaviour
    {
        [SerializeField] KickballAction action = KickballAction.SpawnBall;
        [SerializeField] Button button;

        void Awake()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
            }
        }

        void OnEnable()
        {
            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }
        }

        void OnDisable()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }

        void OnButtonClicked()
        {
            KickballInputBridge.QueueAction(action);
        }
    }
}
