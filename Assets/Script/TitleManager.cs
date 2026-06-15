using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public static TitleManager Instance {get; private set;}

    [SerializeField] private GameObject obj;
    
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

    public void SetActive(bool active)
    {
        obj.SetActive(active);

        if(!active)
        {
            GameManager.Instance.gameState = GameState.Play;
        }
    }
}
