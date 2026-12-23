using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Camera playerCamera;

    public Camera activeSecondaryCamera;
    public void FocusOn(Camera camera)
    {
        if (camera == null) return;

        playerCamera.enabled = false;
        camera.enabled = true;
        activeSecondaryCamera = camera;
    }

    public void Release()
    {
        if (activeSecondaryCamera != null)
            activeSecondaryCamera.enabled = false;

        playerCamera.enabled = true;
    }
}
