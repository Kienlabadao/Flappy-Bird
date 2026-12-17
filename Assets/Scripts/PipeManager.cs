using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Pool;

[AutoStaticsCleanup]
public partial class PipeManager : MonoBehaviour {
    public static PipeManager Instance { get; private set; }

    [SerializeField] private Transform pipeGroupPrefab;
    [SerializeField] private Transform pipePrefab;
    [SerializeField] private Transform pipeDespawnPoint;
    [SerializeField] private Transform pipeParent;
    [SerializeField] private float pipeMinHeight = 2.8f;
    [SerializeField] private float gapHeight = 2.5f;
    [SerializeField] private float spawnOffsetX = 1f;
    [SerializeField] private float spawnPipeTimerMax = 0.8f;
    [SerializeField] private int pipePoolDefaultCapacity = 7;
    [SerializeField] private int pipePoolMaxSize = 15;

    private Vector2 worldBottomRightPosition;
    private Vector2 worldTopRightPosition;
    private float pipeSpawnPositionX;
    private float totalPipeHeight;
    private float spawnPipeTimer;
    private ObjectPool<PipeGroup> pipeGroupPool;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one PipeManager instance!");
        }
        Instance = this;

        worldBottomRightPosition = Camera.main.ViewportToWorldPoint(
            new Vector3(1f, 0f, Camera.main.nearClipPlane)
        );
        worldTopRightPosition = Camera.main.ViewportToWorldPoint(
            new Vector3(1f, 1f, Camera.main.nearClipPlane)
        );
        totalPipeHeight = Mathf.Abs(worldBottomRightPosition.y - worldTopRightPosition.y) - gapHeight;
        pipeSpawnPositionX = worldBottomRightPosition.x + spawnOffsetX;

        pipeGroupPool = new ObjectPool<PipeGroup>(
            createFunc: () => {
                Transform pipeGroupTransform = Instantiate(pipeGroupPrefab, pipeParent);
                return pipeGroupTransform.GetComponent<PipeGroup>();
            },
            actionOnGet: pipeGroup => pipeGroup.gameObject.SetActive(true),
            actionOnRelease: pipeGroup => pipeGroup.gameObject.SetActive(false),
            actionOnDestroy: pipeGroup => {
                if (Application.isPlaying) {
                    Destroy(pipeGroup);
                } else {
                    DestroyImmediate(pipeGroup);
                }
            },
            collectionCheck: true,
            defaultCapacity: pipePoolDefaultCapacity,
            maxSize: pipePoolMaxSize
        );
    }

    private void Update() {
        if (GameManager.Instance.IsGamePlaying()) {
            spawnPipeTimer -= Time.deltaTime;

            if (spawnPipeTimer <= 0) {
                spawnPipeTimer = spawnPipeTimerMax;

                SpawnPipeGroup();
            }
        }
    }

    private void SpawnPipeGroup() {
        PipeGroup pipeGroup = pipeGroupPool.Get();

        pipeGroup.Initialize(
            pipeSpawnPositionX,
            totalPipeHeight,
            gapHeight,
            pipeMinHeight,
            pipeDespawnPoint,
            pipePrefab,
            () => pipeGroupPool.Release(pipeGroup)
        );
    }
}
