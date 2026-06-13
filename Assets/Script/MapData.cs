using UnityEngine;

public class MapData : MonoBehaviour
{
    public static MapData Instance {get; private set;}

    [Space(10)]
    // ラインの数
    public int laneCount = 5;
    // 高さの数
    public int maxHeight = 20;

    [Space(10)]
    // ライン幅
    public float laneSpacing = 0.8f;
    public float heightSpacing = 0.4f;

    // 仮ラインの幅を設定
    public float startWidth = 0.1f;
    public float endWidth = 0.1f;

    [Space(10), Header("[Prefabs]")]
    [SerializeField] private GameObject lanePrefab;
    [SerializeField] private GameObject bridgePrefab;

    public GameObject LanePrefab => lanePrefab;
    public GameObject BridgePrefab => bridgePrefab;

    // シングルトンの実装
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
