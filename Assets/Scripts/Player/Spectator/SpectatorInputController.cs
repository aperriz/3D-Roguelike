using NUnit.Framework;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpectatorInputController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset spectatorControls;

    [SerializeField] private SpectatorCamera activeCamera;
    private GameObject activeCameraObject;


    private InputAction nextCameraAction;
    private InputAction prevCameraAction;
    private InputAction zoomAction;
    private InputAction lookAction;

    private List<SpectatorCamera> cameras;

    private bool tick = false;

    float yaw = 0, pitch = 0;


    void Awake()
    {
        nextCameraAction = spectatorControls.FindActionMap("Player").FindAction("Next Spectator Camera");
        prevCameraAction = spectatorControls.FindActionMap("Player").FindAction("Previous Spectator Camera");
        zoomAction = spectatorControls.FindActionMap("Player").FindAction("Spectator Zoom");
        lookAction = spectatorControls.FindActionMap("Player").FindAction("Look");
    }

    public void Enable()
    {
        tick = true;

        cameras = new List<SpectatorCamera>(FindObjectsByType<SpectatorCamera>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID));

        ActivateCamera();

        nextCameraAction.Enable();
        prevCameraAction.Enable();
        zoomAction.Enable();
    }

    public void Disable()
    {
        tick = false;
        if (activeCameraObject != null)
        {
            activeCameraObject.SetActive(false);
        }

        nextCameraAction.Disable();
        prevCameraAction.Disable();
        zoomAction.Disable();
    }

    private void Update()
    {
        if(!tick) return;

        HandleCameraSwitch();
        HandleZoom();
        HandleLook();
    }

    public void ActivateCamera()
    {
        if (activeCamera == null)
        {
            Debug.LogError("No active camera found.");
        }

        if (activeCameraObject != null)
        {
            activeCameraObject.SetActive(false);
        }

        activeCameraObject = activeCamera.gameObject;
        activeCameraObject.SetActive(true);

        Vector3 currentRotation = activeCameraObject.transform.rotation.eulerAngles;
        yaw = currentRotation.y;
        pitch = currentRotation.x;
    }

    private void HandleCameraSwitch()
    {
        if (cameras.Count == 0) return;

        if (nextCameraAction.triggered)
        {
            int currentIndex = cameras.IndexOf(activeCamera);
            int nextIndex = (currentIndex + 1) % cameras.Count;
            activeCamera = cameras[nextIndex];
            ActivateCamera();
        }

        if (prevCameraAction.triggered)
        {
            int currentIndex = cameras.IndexOf(activeCamera);
            int prevIndex = (currentIndex - 1 + cameras.Count) % cameras.Count;
            activeCamera = cameras[prevIndex];
            ActivateCamera();
        }
    }

    private void HandleZoom()
    {
        Vector2 zoomInput = zoomAction.ReadValue<Vector2>();
        if (zoomInput.y != 0)
        {
            float zoomValue = zoomInput.y * Time.deltaTime * 10f;

            activeCamera.cam.fieldOfView -= zoomValue;
            activeCamera.cam.fieldOfView = Mathf.Clamp(activeCamera.cam.fieldOfView, 10f, 120f);

        }

    }

    private void HandleLook()
    {
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float sensitivity = 0.5f;


        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;

        pitch = Mathf.Clamp(pitch, -80f, 80f);

        activeCamera.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);

    }
}