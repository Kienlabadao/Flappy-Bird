using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Gap : MonoBehaviour {
    private BoxCollider2D boxCollider2D;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    public void Initialize(Vector2 position, float height) {
        transform.position = position;
        boxCollider2D.size = new Vector2(boxCollider2D.size.x, height);
    }
}
