using System;
using UnityEngine;

public class SpriteScroller : MonoBehaviour {
    private enum Direction {
        Left,
        Right,
    }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Direction direction;
    [SerializeField] private float scrollSpeed = 3f;

    private float spriteWidth;

    private void Awake() {
        spriteWidth = spriteRenderer.size.x;
    }

    private void Update() {
        float moveSpeed = Time.deltaTime * scrollSpeed;
        float movePositionX;
        switch (direction) {
            case Direction.Left:
                movePositionX = transform.position.x - moveSpeed;
                if (movePositionX <= -spriteWidth) {
                    movePositionX = spriteWidth;
                }

                break;
            case Direction.Right:
                movePositionX = transform.position.x + moveSpeed;
                if (movePositionX >= spriteWidth) {
                    movePositionX = -spriteWidth;
                }

                break;
            default:
                throw new NotImplementedException($"Direction ${direction} not implemented!");
        }

        transform.position = new Vector2(movePositionX, transform.position.y);
    }
}
