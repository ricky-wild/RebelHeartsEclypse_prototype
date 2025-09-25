
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;


namespace RebelHeartEclipse
{
    public enum MouseStateID
    {
        Default_Blade_Cursor = 0,
        Zoom_Blade_Cursor = 1,
    };

    public class CursorObj : MonoBehaviour
    {
        [Header("Cursor Sprites")]
        [Tooltip("Order of MouseStateID enum")]
        public Sprite[] _cursorSprites;
        private MouseStateID _prevMouseStateID;

        private CameraController _cameraController;

        private RectTransform _cursorRectTrans;
        private Image _cursorImage;
        private float _cursorImgWidth, _cursorImgHeight;
        private bool _process;

        private PlayerInput _playerInput;
        private InputAction _leftClickAction;
        private InputAction _rightClickAction;
        private InputAction _middleClickAction;
        private InputAction _mousePositionAction;
        private InputAction _scrollAction;

        private bool _isCamPanning, _isCamZooming;
        private const float _zoomSpeed = 2.5f;
        private const float _minZoomDistance = 8.0f;//12.0f;
        private const float _maxZoomDistance = 24.0f;//32.0f;
        private Vector3 _mousePositionCached, _currentMousePosition;


        private void Awake() => Setup();
        private void Start()
        {

        }
        private void Setup()
        {
            _process = false;

            if (_cameraController == null) _cameraController = Camera.main.GetComponent<CameraController>();
            if (_cursorRectTrans == null) _cursorRectTrans = this.gameObject.GetComponent<RectTransform>();
            if (_cursorImage == null) _cursorImage = this.gameObject.GetComponent<Image>();

            float imgSizeScale = 128.0f;// 24.0f;//0.25
            _cursorImgWidth = imgSizeScale / 4;// _cursorImage.minWidth;
            _cursorImgHeight = imgSizeScale / 4;// / 2;// _cursorImage.minHeight;

            //Cursor.visible = false;

            SetupInputActions();

            InputMousePosition();
        }
        private void SetupInputActions()
        {
            //Get PlayerInput component (should be on same GameObject or parent)
            _playerInput = GetComponent<PlayerInput>();
            if (_playerInput == null)
            {
                _playerInput = GetComponentInParent<PlayerInput>();
            }

            if (_playerInput != null)
            {
                //Get input actions from the PlayerInput
                _leftClickAction = _playerInput.actions["LeftClick"];
                _rightClickAction = _playerInput.actions["RightClick"];
                _middleClickAction = _playerInput.actions["MiddleClick"];
                _mousePositionAction = _playerInput.actions["MousePosition"];
                _scrollAction = _playerInput.actions["Scroll"];

            }
            else
            {
                //Alternative, Create input actions directly (if no PlayerInput component)
                var inputActions = new InputActionAsset();
                var actionMap = inputActions.AddActionMap("CursorControl");

                _leftClickAction = actionMap.AddAction("LeftClick", InputActionType.Button);
                _leftClickAction.AddBinding("<Mouse>/leftButton");
                _leftClickAction.AddBinding("<Touchscreen>/primaryTouch/press");

                _rightClickAction = actionMap.AddAction("RightClick", InputActionType.Button);
                _rightClickAction.AddBinding("<Mouse>/rightButton");

                _middleClickAction = actionMap.AddAction("MiddleClick", InputActionType.Button);
                _middleClickAction.AddBinding("<Mouse>/middleButton");

                _mousePositionAction = actionMap.AddAction("MousePosition", InputActionType.Value);
                _mousePositionAction.AddBinding("<Mouse>/position");
                _mousePositionAction.AddBinding("<Touchscreen>/primaryTouch/position");

                _scrollAction = actionMap.AddAction("Scroll", InputActionType.Value);
                _scrollAction.AddBinding("<Mouse>/scroll");



                actionMap.Enable();
            }
        }
        private void Update()
        {
            if (!_process) return;

            InputMousePosition();
            //InputCameraPanning();
            //InputCameraRotation();
            InputCameraZooming();
        }
        private void InputMousePosition()
        {
            if (_isCamZooming) return;

            if (_mousePositionAction != null)
            {
                _currentMousePosition = _mousePositionAction.ReadValue<Vector2>();
                _mousePositionCached = new Vector3(_currentMousePosition.x, _currentMousePosition.y, 0);
            }
            else
            {
                //Fallback to legacy Input
                _mousePositionCached = Input.mousePosition;
            }

            _mousePositionCached.x += _cursorImgWidth;// / 4;// 0.1f;
            _mousePositionCached.y -= _cursorImgHeight;// / 2;// 0.1f;
            _cursorRectTrans.position = _mousePositionCached;

            SetSpriteToCursor(MouseStateID.Default_Blade_Cursor);
            //_prevMouseStateID = MouseStateID.Default_Blade_Cursor;
        }
        private void InputCameraPanning()
        {


            bool leftClickPressed = false;
            bool leftClickReleased = false;

            if (_leftClickAction != null)
            {
                leftClickPressed = _leftClickAction.WasPressedThisFrame();
                leftClickReleased = _leftClickAction.WasReleasedThisFrame();
            }
            else
            {
                //fALLBACK TO Legacy Input
                leftClickPressed = Input.GetMouseButtonDown(0);
                leftClickReleased = Input.GetMouseButtonUp(0);
            }

            if (leftClickPressed)
            {
                _isCamPanning = true;
                //SetSpriteToCursor(MouseStateID.Default_Blade_Cursor);
                _mousePositionCached = new Vector3(_currentMousePosition.x, _currentMousePosition.y, 0);
            }

            if (leftClickReleased)
            {
                if (_isCamPanning)
                {
                    _isCamPanning = false;
                   // SetSpriteToCursor(_prevMouseStateID);
                }
            }

            if (_isCamPanning)
            {
                //MouseDownRotate(ref _mousePositionCached, _mouseDownRoationSpeed);
                ////MouseDownRotateAround(ref _mousePositionCached, _cameraManager.GetPivotPoint(), _mouseDownRoationSpeed);
            }

        }
        private void InputCameraRotation()
        {

        }
        private void InputCameraZooming()
        {
            float scrollInput = 0f;

            if (_scrollAction != null)
            {
                Vector2 scrollValue = _scrollAction.ReadValue<Vector2>();
                scrollInput = scrollValue.y;
            }
            else
            {
                //Fallback onto the legacy Input
                scrollInput = Input.mouseScrollDelta.y;
            }

            //print("\nzoom = " + scrollInput.ToString());

            if (Mathf.Abs(scrollInput) > 0.01f)
            {
                _isCamZooming = true;
                SetSpriteToCursor(MouseStateID.Zoom_Blade_Cursor);
            }
            else
            {
                if (_isCamZooming)
                {
                    _isCamZooming = false;
                    //SetSpriteToCursor(MouseStateID.Default_Blade_Cursor);
                }
            }
            if (_isCamZooming)
            {
                ApplyZoomUpdate(scrollInput);
            }
        }
        private void SetSpriteToCursor(MouseStateID stateID)// => _cursorImage.sprite = _cursorSprites[(int)stateID];
        {
            if (_cursorImage == null) _cursorImage = this.gameObject.GetComponent<Image>();
            _cursorImage.sprite = _cursorSprites[(int)stateID];
        }
        private void ApplyZoomUpdate(float scrollInput)
        {
            if (_cameraController == null) return;

            Vector3 direction = Camera.main.transform.forward;
            float distance = Vector3.Distance(Camera.main.transform.position, _cameraController.GetPivotPoint());

            Vector3 newPosition = Camera.main.transform.position + direction * scrollInput * _zoomSpeed * Time.deltaTime;

            float newDistance = Vector3.Distance(newPosition, _cameraController.GetPivotPoint());

            if (newDistance > _minZoomDistance && newDistance < _maxZoomDistance)
            {
                Camera.main.transform.position = newPosition;
            }
            //Camera.main.transform.LookAt(_cameraController.GetPivotPoint());
        }



        public void EnableCursor() => _process = true;
        public Vector3 GetMousePosition() => _mousePositionCached;
        public bool GetMouseMiddleClick()
        {
            if (_middleClickAction != null && _middleClickAction.WasPressedThisFrame())
                return true;

            return false;
        }

        public bool GetMouseFirstClick()
        {
            if (_leftClickAction != null && _leftClickAction.WasReleasedThisFrame())
                return true;

            return false;
        }
    }
}
