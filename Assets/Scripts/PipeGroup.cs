using System;
using UnityEngine;

public class PipeGroup : MonoBehaviour {
    [SerializeField] private Gap gap;
    [SerializeField] private float moveSpeed = 4.5f;

    private Action onDespawnAction;
    private Transform pipeDespawnPoint;
    private Transform pipePrefab;
    private bool isInitialized;
    private float totalPipeHeight;
    private float gapHeight;
    private float pipeMinHeight;
    private float pipeGroupBottomPositionY;
    private float pipeGroupTopPositionY;
    private Pipe pipeBottom;
    private Pipe pipeTop;

    private void Start() {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
    }

    private void Update() {
        if (GameManager.Instance.IsGamePlaying()) {
            if (!isInitialized) {
                return;
            }


            float moveDistance = moveSpeed * Time.deltaTime;

            transform.position = new Vector2(transform.position.x - moveDistance, transform.position.y);

            if (transform.position.x < pipeDespawnPoint.position.x) {
                onDespawnAction();
            }
        }
    }

    private void OnDestroy() {
        GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e) {
        if (!GameManager.Instance.IsGamePlaying()) {
            if (pipeBottom != null) {
                pipeBottom.DisableCollider();
            }

            if (pipeTop != null) {
                pipeTop.DisableCollider();
            }

        }
    }

    private void SpawnGroup() {
        float pipeBottomHeight = UnityEngine.Random.Range(pipeMinHeight, totalPipeHeight - pipeMinHeight);
        float pipeTopHeight = totalPipeHeight - pipeBottomHeight;

        float gapSpawnPositionX = transform.position.x;
        float gapSpawnPositionY = pipeGroupBottomPositionY + pipeBottomHeight + (gapHeight / 2);
        Vector2 gapPosition = new(gapSpawnPositionX, gapSpawnPositionY);

        SpawnPipeBottom(pipeBottomHeight);
        SpawnPipeTop(pipeTopHeight);

        gap.Initialize(gapPosition, gapHeight);
    }

    private void SpawnPipeBottom(float pipeHeight) {
        float spawnPositionX = transform.position.x;
        float spawnPositionY = pipeGroupBottomPositionY + (pipeHeight / 2);
        Vector2 spawnPosition = new(spawnPositionX, spawnPositionY);

        if (pipeBottom == null) {
            Transform pipeTransform = Instantiate(pipePrefab, transform);
            pipeBottom = pipeTransform.GetComponent<Pipe>();
        }
        pipeBottom.Initialize(spawnPosition, pipeHeight, false);
    }

    private void SpawnPipeTop(float pipeHeight) {
        float spawnPositionX = transform.position.x;
        float spawnPositionY = pipeGroupTopPositionY - (pipeHeight / 2);
        Vector2 spawnPosition = new(spawnPositionX, spawnPositionY);

        if (pipeTop == null) {
            Transform pipeTransform = Instantiate(pipePrefab, transform);
            pipeTop = pipeTransform.GetComponent<Pipe>();
        }
        pipeTop.Initialize(spawnPosition, pipeHeight, true);
    }

    public void Initialize(
        float spawnPositionX,
        float totalPipeHeight,
        float gapHeight,
        float pipeMinHeight,
        Transform pipeDespawnPoint,
        Transform pipePrefab,
        Action onDespawnAction
    ) {
        transform.position = new Vector2(spawnPositionX, 0f);
        this.onDespawnAction = onDespawnAction;
        this.pipeDespawnPoint = pipeDespawnPoint;
        this.totalPipeHeight = totalPipeHeight;
        this.gapHeight = gapHeight;
        this.pipeMinHeight = pipeMinHeight;
        this.pipePrefab = pipePrefab;

        float pipeGroupHeight = totalPipeHeight + gapHeight;
        this.pipeGroupBottomPositionY = transform.position.y - (pipeGroupHeight / 2);
        this.pipeGroupTopPositionY = transform.position.y + (pipeGroupHeight / 2);

        SpawnGroup();

        isInitialized = true;
    }
}
