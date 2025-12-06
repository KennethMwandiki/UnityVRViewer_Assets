using UnityEngine;
using UnityEngine.InputSystem;

namespace VRViewer
{
    public class GlobalVRInput : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Reference to the SimpleVideoController in the scene.")]
        public SimpleVideoController videoController;

        [Header("Input Configuration")]
        [Tooltip("Input Action Property for the primary button (e.g., 'A' on Quest).")]
        public InputActionProperty togglePlayPauseAction;

        void OnEnable()
        {
            togglePlayPauseAction.action.performed += OnTogglePlayPause;
            togglePlayPauseAction.action.Enable();
        }

        void OnDisable()
        {
            togglePlayPauseAction.action.performed -= OnTogglePlayPause;
            togglePlayPauseAction.action.Disable();
        }

        private void OnTogglePlayPause(InputAction.CallbackContext context)
        {
            if (videoController != null)
            {
                videoController.TogglePlayPause();
            }
        }
    }
}
