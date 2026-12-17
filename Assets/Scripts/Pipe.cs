using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Pipe : MonoBehaviour {
    public event EventHandler<OnHeightChangedEventArgs> OnHeightChanged;
    public class OnHeightChangedEventArgs : EventArgs {
        public float height;
    }

    private BoxCollider2D boxCollider2D;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void SetHeight(float height) {
        boxCollider2D.size = new Vector2(boxCollider2D.size.x, height);

        OnHeightChanged?.Invoke(this, new OnHeightChangedEventArgs {
            height = height
        });
    }

    private void FlipPipe() {
        transform.rotation = Quaternion.Euler(180f, 0f, 0f);
    }

    public void Initialize(Vector2 spawnPosition, float pipeHeight, bool isTopPipe) {
        transform.position = spawnPosition;

        SetHeight(pipeHeight);
        if (isTopPipe) {
            FlipPipe();
        }
    }

    public void DisableCollider() {
        boxCollider2D.enabled = false;
    }
}
