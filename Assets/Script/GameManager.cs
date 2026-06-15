using UnityEngine;

public enum GameState
{
    None,
    Start,
    Play,
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    
    public GameState gameState = GameState.Start;

    private bool reset = false;

    [SerializeField] private GameObject mapObj;
    [SerializeField] private GameObject playerObj;
    [SerializeField] private GameObject titleObj;
    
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

    private void Update()
    {
        switch(gameState)
        {
            case GameState.Start:
                StartMode();

                break;

            case GameState.Play:
                PlayMode();

                break;
        }
    }

    // スタート画面
    private void StartMode()
    {
        titleObj.SetActive(true);
        TileUI.Instance.ResultUpdate();
        
        mapObj.SetActive(false);
        playerObj.SetActive(false);

        if(reset)
        {
            reset = false;
        }
    }

    // プレイ画面
    private void PlayMode()
    {
        mapObj.SetActive(true);
        playerObj.SetActive(true);
        titleObj.SetActive(false);

        if(!reset)
        {
            reset = true;

            // リセット
            PlayerController.Instance.Reset();
            MapManager.Instance.Reset();
        }
    }
}
