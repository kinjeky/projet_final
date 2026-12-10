using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLock : MonoBehaviour
{
    public bool locked = false;

    void Start()
    {
        SetLocked(locked);
    }

    void Update()
    {
        // Build Web : si le blocage a été perdu ou refusé, un clic dans le jeu le redemande
        if (locked && Time.timeScale > 0f && Cursor.lockState != CursorLockMode.Locked
            && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void SetLocked(bool value)
    {
        locked = value;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}