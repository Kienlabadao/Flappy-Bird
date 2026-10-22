using UnityEngine;

public class LoopingSprite : MonoBehaviour {
    [SerializeField] private float scrollSpeed;

    private SpriteRenderer spriteRenderer;
    private float spriteWidth;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteWidth = spriteRenderer.size.x;
    }

    private void Update() {
        float movePositionX = transform.position.x - (Time.deltaTime * scrollSpeed);
        if (movePositionX <= -spriteWidth) {
            movePositionX = spriteWidth;
        }

        transform.position = new Vector2(movePositionX, transform.position.y);
    }
}
