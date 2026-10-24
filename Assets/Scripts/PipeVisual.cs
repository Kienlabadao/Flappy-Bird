using UnityEngine;

public class PipeVisual : MonoBehaviour {
    [SerializeField] private Pipe pipe;
    [SerializeField] private SpriteRenderer pipeSprite;

    private void Awake() {
        pipe.OnHeightChanged += Pipe_OnHeightChanged;
    }

    private void Pipe_OnHeightChanged(object sender, Pipe.OnHeightChangedEventArgs e) {
        pipeSprite.size = new Vector2(pipeSprite.size.x, e.height);
    }

    private void OnDestroy() {
        pipe.OnHeightChanged -= Pipe_OnHeightChanged;
    }
}
