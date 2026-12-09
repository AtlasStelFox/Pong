using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[RequireComponent(typeof(Rigidbody2D))]
public class PaddleController : MonoBehaviour
{
    public enum ControlType
    {
        Player1,   // W / S
        Player2    // Freccia su / Freccia giù
    }

    [Header("Controllo")]
    [SerializeField] private ControlType controlType = ControlType.Player1;
    [SerializeField] private float speed = 8f;

    [Header("Limiti verticali (posizione massima del centro)")]
    [Tooltip("Con camera ortografica size 5 e racchetta alta 2, il valore giusto è 4.")]
    [SerializeField] private float limitY = 4f;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private float input;

  
    public bool InputEnabled { get; set; } = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        startPosition = transform.position;
    }

    private void Update()
    {
        input = InputEnabled ? ReadInput() : 0f;
    }

    private void FixedUpdate()
    {
        float newY = rb.position.y + input * speed * Time.fixedDeltaTime;
        newY = Mathf.Clamp(newY, -limitY, limitY);

        rb.MovePosition(new Vector2(rb.position.x, newY));
    }

   
    public void SetControl(ControlType type)
    {
        controlType = type;
    }

    
    public void ResetPosition()
    {
        input = 0f;
        transform.position = startPosition;
        rb.position = startPosition;
    }

    private float ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return 0f;

        return controlType == ControlType.Player1
            ? Axis(keyboard.wKey, keyboard.sKey)
            : Axis(keyboard.upArrowKey, keyboard.downArrowKey);
    }

    private static float Axis(KeyControl up, KeyControl down)
    {
        float value = 0f;
        if (up.isPressed) value += 1f;
        if (down.isPressed) value -= 1f;
        return value;
    }
}


