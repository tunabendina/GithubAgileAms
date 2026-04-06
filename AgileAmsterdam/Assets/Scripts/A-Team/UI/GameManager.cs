using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager _instance;

    [SerializeField] private int _score;
    public int _amountOfQuestions = 4;
    private void Awake()
    {

        if (_instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
