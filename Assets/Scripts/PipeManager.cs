using UnityEngine;

public class PipeManager : MonoBehaviour {
    [SerializeField] private Transform pipePrefab;
    [SerializeField] private float pipeMinHeight = 3f;
    [SerializeField] private float gapSize = 2f;
    [SerializeField] private float spawnOffsetX = 1f;
    [SerializeField] private float spawnPipeTimerMax = 5f;

    private Vector2 worldBottomRightPosition;
    private Vector2 worldTopRightPosition;
    private float totalPipeHeight;
    private float spawnPipeTimer;

    private void Awake() {
        worldBottomRightPosition = Camera.main.ViewportToWorldPoint(
            new Vector3(1f, 0f, Camera.main.nearClipPlane)
        );
        worldTopRightPosition = Camera.main.ViewportToWorldPoint(
            new Vector3(1f, 1f, Camera.main.nearClipPlane)
        );
        totalPipeHeight = Mathf.Abs(worldBottomRightPosition.y - worldTopRightPosition.y) - gapSize;
    }

    private void Update() {
        spawnPipeTimer -= Time.deltaTime;

        if (spawnPipeTimer <= 0) {
            spawnPipeTimer = spawnPipeTimerMax;

            SpawnPipes();
        }
    }

    private void SpawnPipes() {
        float pipeBottomHeight = Random.Range(pipeMinHeight, totalPipeHeight - pipeMinHeight);
        float pipeTopHeight = totalPipeHeight - pipeBottomHeight;

        SpawnPipeBottom(pipeBottomHeight);
        SpawnPipeTop(pipeTopHeight);
    }

    private Pipe SpawnPipeBottom(float pipeHeight) {
        float spawnPositionX = worldBottomRightPosition.x + spawnOffsetX;
        float spawnPositionY = worldBottomRightPosition.y + (pipeHeight / 2);
        Vector2 spawnPosition = new Vector2(spawnPositionX, spawnPositionY);

        return SpawnPipe(spawnPosition, pipeHeight);
    }

    private Pipe SpawnPipeTop(float pipeHeight) {
        float spawnPositionX = worldTopRightPosition.x + spawnOffsetX;
        float spawnPositionY = worldTopRightPosition.y - (pipeHeight / 2);
        Vector2 spawnPosition = new Vector2(spawnPositionX, spawnPositionY);

        Pipe pipe = SpawnPipe(spawnPosition, pipeHeight);
        pipe.transform.rotation = Quaternion.Euler(180f, 0f, 0f);

        return pipe;
    }

    private Pipe SpawnPipe(Vector2 spawnPosition, float pipeHeight) {
        Transform pipeTransform = Instantiate(pipePrefab, new Vector3(spawnPosition.x, spawnPosition.y), Quaternion.identity);
        Pipe pipe = pipeTransform.GetComponent<Pipe>();

        pipe.SetHeight(pipeHeight);

        return pipe;
    }
}
