using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions input;

    [SerializeField] int moveSpeed;
    [SerializeField] float lookSensitivity = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        var move = input.Player.Move.ReadValue<Vector2>();
        transform.Translate(new Vector3(move.x, 0, move.y) * Time.deltaTime * moveSpeed);
    }

    void LateUpdate()
    {
        Vector2 look = input.Player.Look.ReadValue<Vector2>();
        transform.Rotate(Vector3.up, look.x * lookSensitivity, Space.World);
    }
}
