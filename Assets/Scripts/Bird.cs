using UnityEngine;
using UnityEngine.InputSystem;

public class Bird : MonoBehaviour {
    [SerializeField] private float flyPower = 7f;

    private Rigidbody2D rigidbody2D;

    private void Awake() {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void Update() {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            rigidbody2D.linearVelocity = Vector2.up * flyPower;
            //rigidbody2D.AddForceY(flyPower, ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log("Gameover!");
    }
}
