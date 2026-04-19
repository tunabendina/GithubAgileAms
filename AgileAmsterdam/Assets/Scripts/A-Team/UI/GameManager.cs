using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager _instance;

    public int _score;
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

}
