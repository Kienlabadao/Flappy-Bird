using System;
using UnityEngine;

public class Pipe : MonoBehaviour {
    [SerializeField] private float moveSpeed = 5f;

    public event EventHandler<OnHeightChangedEventArgs> OnHeightChanged;
    public class OnHeightChangedEventArgs : EventArgs {
        public float height;
    }

    private BoxCollider2D boxCollider2D;

    private void Awake() {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }

    private void Update() {
        float moveDistance = moveSpeed * Time.deltaTime;

        transform.position = new Vector2(transform.position.x - moveDistance, transform.position.y);
    }

    private void OnCollisionEnter2D(Collision2D collision2D) {
        Debug.Log(collision2D);
        if (collision2D.gameObject.TryGetComponent(out Border border)) {
            Destroy(gameObject);
        }
    }

    public void SetHeight(float height) {
        boxCollider2D.size = new Vector2(boxCollider2D.size.x, height);

        OnHeightChanged?.Invoke(this, new OnHeightChangedEventArgs {
            height = height
        });
    }
}
