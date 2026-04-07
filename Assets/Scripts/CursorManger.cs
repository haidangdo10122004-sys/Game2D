using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CursorManager : MonoBehaviour
{
    public Texture2D cursorNormal;
    public Texture2D cursorShot;
    public Texture2D cursorReload;
    private Vector2 hotpot = new Vector2(16, 48);

    public float reloadTime = 2f;
    private bool isReloading = false;

    void Start()
    {
        Cursor.SetCursor(cursorNormal, hotpot, CursorMode.Auto);
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Nếu đang nạp đạn thì luôn hiển thị cursorReload
        if (isReloading)
        {
            Cursor.SetCursor(cursorReload, hotpot, CursorMode.Auto);
            return;
        }

        // Chuột trái bắn
        if (Mouse.current.leftButton.isPressed)
        {
            Cursor.SetCursor(cursorShot, hotpot, CursorMode.Auto);
        }
        // Chuột phải reload
        else if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            StartCoroutine(ReloadCoroutine());
        }
        else
        {
            Cursor.SetCursor(cursorNormal, hotpot, CursorMode.Auto);
        }
    }

    IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        Cursor.SetCursor(cursorReload, hotpot, CursorMode.Auto);

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        isReloading = false;
        Cursor.SetCursor(cursorNormal, hotpot, CursorMode.Auto);

        Debug.Log("Reloaded!");
    }
}