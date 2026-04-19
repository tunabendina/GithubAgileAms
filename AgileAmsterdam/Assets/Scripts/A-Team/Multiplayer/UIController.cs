using UnityEngine;
using UnityEngine.UIElements;
using FishNet.Object;

public class UIController : MonoBehaviour
{
    private VisualElement root;

    private VisualElement questionRoot;
    private VisualElement waitingRoot;

    private Label waitingLabel;

    private NetworkObject localPlayer;

    public static UIController Instance;

    private void Awake()
    {
        Instance = this;
        var doc = GetComponent<UIDocument>();
        root = doc.rootVisualElement;

        questionRoot = root.Q<VisualElement>("question-root");
        waitingRoot = root.Q<VisualElement>("waiting-root");

        waitingLabel = root.Q<Label>("waiting-label");
    }

    public void SetLocalPlayer(NetworkObject player)
    {
        localPlayer = player;
    }

    public void SetActivePlayer(NetworkObject activePlayer)
    {
        bool isMe = activePlayer.IsOwner;

        if (isMe)
        {
            ShowQuestionUI();
        }
        else
        {
            ShowWaitingUI(activePlayer.GetComponent<PlayerNetwork>().playerName + " is choosing");
        }
    }

    void ShowQuestionUI()
    {
        questionRoot.style.display = DisplayStyle.Flex;
        waitingRoot.style.display = DisplayStyle.None;
    }

    void ShowWaitingUI(string text)
    {
        questionRoot.style.display = DisplayStyle.None;
        waitingRoot.style.display = DisplayStyle.Flex;

        waitingLabel.text = text;
    }
}