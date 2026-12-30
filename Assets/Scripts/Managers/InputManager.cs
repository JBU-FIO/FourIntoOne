using System;
using UnityEngine;
using UnityEngine.InputSystem;
using FourIntoOne.Core;

namespace FourIntoOne.Managers
{
    /// <summary>
    /// InputSystem_Actions 에셋의 "UI" 액션맵(Navigate/Submit/Cancel/Point/Click)을 감싸서
    /// 전투 메뉴 조작 이벤트로 중계한다.
    /// </summary>
    public class InputManager : Singleton<InputManager>
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputAction _navigateAction;
        private InputAction _submitAction;
        private InputAction _cancelAction;
        private InputAction _pointAction;
        private InputAction _clickAction;

        public event Action<Vector2> OnNavigate;
        public event Action OnSubmit;
        public event Action OnCancel;
        public event Action<Vector2> OnPoint;
        public event Action OnClick;

        public bool InputEnabled { get; set; } = true;

        protected override void Awake()
        {
            base.Awake();

            if (inputActions == null)
            {
                Debug.LogError($"{nameof(InputManager)}: InputActionAsset이 할당되지 않았습니다.");
                return;
            }

            var uiMap = inputActions.FindActionMap("UI", throwIfNotFound: true);
            _navigateAction = uiMap.FindAction("Navigate");
            _submitAction = uiMap.FindAction("Submit");
            _cancelAction = uiMap.FindAction("Cancel");
            _pointAction = uiMap.FindAction("Point");
            _clickAction = uiMap.FindAction("Click");
        }

        private void OnEnable()
        {
            if (inputActions == null) return;

            _navigateAction.performed += HandleNavigate;
            _submitAction.performed += HandleSubmit;
            _cancelAction.performed += HandleCancel;
            _pointAction.performed += HandlePoint;
            _clickAction.performed += HandleClick;

            inputActions.FindActionMap("UI").Enable();
        }

        private void OnDisable()
        {
            if (inputActions == null) return;

            _navigateAction.performed -= HandleNavigate;
            _submitAction.performed -= HandleSubmit;
            _cancelAction.performed -= HandleCancel;
            _pointAction.performed -= HandlePoint;
            _clickAction.performed -= HandleClick;

            inputActions.FindActionMap("UI").Disable();
        }

        private void HandleNavigate(InputAction.CallbackContext ctx)
        {
            if (!InputEnabled) return;
            OnNavigate?.Invoke(ctx.ReadValue<Vector2>());
        }

        private void HandleSubmit(InputAction.CallbackContext ctx)
        {
            if (!InputEnabled) return;
            OnSubmit?.Invoke();
        }

        private void HandleCancel(InputAction.CallbackContext ctx)
        {
            if (!InputEnabled) return;
            OnCancel?.Invoke();
        }

        private void HandlePoint(InputAction.CallbackContext ctx)
        {
            OnPoint?.Invoke(ctx.ReadValue<Vector2>());
        }

        private void HandleClick(InputAction.CallbackContext ctx)
        {
            if (!InputEnabled) return;
            OnClick?.Invoke();
        }
    }
}
