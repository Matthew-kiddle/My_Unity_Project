using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    void Update()
    {
        // --- Movement ---
        float verticalInput = Keyboard.current.wKey.isPressed ? 1 :
                              Keyboard.current.sKey.isPressed ? -1 : 0;

        float horizontalInput = Keyboard.current.dKey.isPressed ? 1 :
                                Keyboard.current.aKey.isPressed ? -1 : 0;

        //transform.Translate(Vector3.up * verticalInput * Time.deltaTime * moveSpeed, Camera.main.transform);
        //transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * moveSpeed, Camera.main.transform);

        Vector2 input = new Vector2(horizontalInput, verticalInput);
        Vector2 moveDir = Camera.main.transform.TransformDirection(input);
        //moveDir.z = 0; // remove depth

        rb.MovePosition(rb.position + (Vector2)moveDir * moveSpeed * Time.fixedDeltaTime);

        // --- Rotation toward mouse ---
        Vector2 positionOnScreen = Camera.main.WorldToViewportPoint(transform.position);
        Vector2 mouseOnScreen = Camera.main.ScreenToViewportPoint(Mouse.current.position.ReadValue());

        float angle = AngleBetweenTwoPoints(positionOnScreen, mouseOnScreen);
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    float AngleBetweenTwoPoints(Vector2 a, Vector2 b)
    {
        return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
    }
}
