using System;
using Project.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Project.Village
{
    [RequireComponent(typeof(Camera))]
    public sealed class VillageCameraController : MonoBehaviour
    {
        private Camera _camera;
        private Vector2 _halfBounds = new Vector2(10f, 10f);
        private float _minZoom = 3f;
        private float _maxZoom = 10f;
        private float _panThresholdSq = 144f;

        private bool _isPointerDown;
        private bool _hasDragged;
        private bool _wasPinching;
        private Vector2 _pressScreenPos;
        private Vector3 _dragOriginWorld;
        private float _lastPinchDistance;

        public event Action<Vector2> OnWorldTapped;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
        }

        public void Configure(VillageConfig config, Vector2 halfWorldBounds)
        {
            _minZoom = Mathf.Max(1f, config.cameraMinZoom);
            _maxZoom = Mathf.Max(_minZoom, config.cameraMaxZoom);
            _camera.orthographicSize = Mathf.Clamp(config.cameraDefaultZoom, _minZoom, _maxZoom);
            _panThresholdSq = config.cameraPanThresholdPixels * config.cameraPanThresholdPixels;
            _halfBounds = halfWorldBounds;

            ClampCameraPosition();
        }

        private void Update()
        {
            if (HandlePinchZoom())
            {
                return;
            }

            HandleMouseScrollZoom();
            HandlePointerPanAndTap();
        }

        private bool HandlePinchZoom()
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null) return false;

            int activeCount = 0;
            TouchControl t0 = null;
            TouchControl t1 = null;

            for (int i = 0; i < touchscreen.touches.Count; i++)
            {
                TouchControl touch = touchscreen.touches[i];
                if (!touch.press.isPressed) continue;

                if (activeCount == 0) t0 = touch;
                else if (activeCount == 1) t1 = touch;
                activeCount++;
            }

            if (activeCount < 2)
            {
                _lastPinchDistance = 0f;
                return false;
            }

            float distance = Vector2.Distance(t0.position.ReadValue(), t1.position.ReadValue());
            if (_lastPinchDistance > 0f && distance > 1f)
            {
                float deltaRatio = _lastPinchDistance / distance;
                _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize * deltaRatio, _minZoom, _maxZoom);
                ClampCameraPosition();
            }

            _lastPinchDistance = distance;
            _wasPinching = true;
            _isPointerDown = false;
            _hasDragged = true;
            return true;
        }

        private void HandleMouseScrollZoom()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            float scrollY = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scrollY) < 0.01f) return;

            float zoomDelta = -Mathf.Sign(scrollY) * 0.6f;
            _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize + zoomDelta, _minZoom, _maxZoom);
            ClampCameraPosition();
        }

        private void HandlePointerPanAndTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null) return;

            Vector2 screenPos = pointer.position.ReadValue();

            if (pointer.press.wasPressedThisFrame)
            {
                if (IsPointerOverUi(pointer))
                {
                    _isPointerDown = false;
                    return;
                }

                _isPointerDown = true;
                _hasDragged = false;
                _wasPinching = false;
                _pressScreenPos = screenPos;
                _dragOriginWorld = ScreenToWorld(screenPos);
            }
            else if (pointer.press.isPressed && _isPointerDown)
            {
                if (!_hasDragged && (screenPos - _pressScreenPos).sqrMagnitude >= _panThresholdSq)
                {
                    _hasDragged = true;
                    _dragOriginWorld = ScreenToWorld(screenPos);
                }

                if (_hasDragged)
                {
                    Vector3 currentWorld = ScreenToWorld(screenPos);
                    Vector3 delta = _dragOriginWorld - currentWorld;
                    transform.position += new Vector3(delta.x, delta.y, 0f);
                    ClampCameraPosition();
                    _dragOriginWorld = ScreenToWorld(screenPos);
                }
            }
            else if (pointer.press.wasReleasedThisFrame)
            {
                if (_isPointerDown && !_hasDragged && !_wasPinching)
                {
                    Vector3 tapWorld = ScreenToWorld(screenPos);
                    OnWorldTapped?.Invoke(new Vector2(tapWorld.x, tapWorld.y));
                }

                _isPointerDown = false;
                _hasDragged = false;
                _wasPinching = false;
            }
        }

        private Vector3 ScreenToWorld(Vector2 screenPos)
        {
            float zDepth = -transform.position.z;
            return _camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDepth));
        }

        private void ClampCameraPosition()
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -_halfBounds.x, _halfBounds.x);
            pos.y = Mathf.Clamp(pos.y, -_halfBounds.y, _halfBounds.y);
            transform.position = pos;
        }

        private static bool IsPointerOverUi(Pointer pointer)
        {
            if (EventSystem.current == null) return false;

            if (pointer is Touchscreen touchscreen)
            {
                return EventSystem.current.IsPointerOverGameObject(touchscreen.primaryTouch.touchId.ReadValue());
            }

            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}