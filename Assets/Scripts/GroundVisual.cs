using UnityEngine;

[RequireComponent(typeof(SpriteScroller))]
public class GroundVisual : MonoBehaviour {
    private SpriteScroller spriteScroller;

    private void Awake() {
        spriteScroller = GetComponent<SpriteScroller>();
    }

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;

        spriteScroller.enabled = false;
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsGamePlaying()) {
            spriteScroller.enabled = true;
        } else {
            spriteScroller.enabled = false;
        }
    }
}
