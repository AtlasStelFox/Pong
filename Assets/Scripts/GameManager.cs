using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private enum State
    {
        Menu,       // menu visibile, si aspetta di premere "Gioca"
        Playing,    // partita in corso
        GameOver    // ultimo goal appena segnato, tra poco ricompare il menu
    }

    [Header("Riferimenti")]
    [SerializeField] private Ball ball;
    [SerializeField] private PaddleController leftPaddle;
    [SerializeField] private PaddleController rightPaddle;
    [SerializeField] private TMP_Text leftScoreText;
    [SerializeField] private TMP_Text rightScoreText;
    [Tooltip("Opzionale: se vuoto, il menu viene creato in automatico su questo GameObject.")]
    [SerializeField] private MenuUI menu;

    [Header("Regole")]
    [SerializeField] private int pointsToWin = 3;
    [SerializeField] private float serveDelay = 1.5f;
    [Tooltip("Secondi tra l'ultimo goal e la comparsa del menu con il vincitore.")]
    [SerializeField] private float menuDelay = 1.5f;

    [Header("Testi")]
    [SerializeField] private string leftPlayerName = "Giocatore 1";
    [SerializeField] private string rightPlayerName = "Giocatore 2";
    [Tooltip("Messaggio mostrato nel menu all'avvio.")]
    [TextArea(2, 4)]
    [SerializeField] private string introText = "Giocatore 1: W / S\nGiocatore 2: frecce Su / Giù";

    private State state = State.Menu;
    private int leftScore;
    private int rightScore;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (ball == null || leftPaddle == null || rightPaddle == null)
        {
            Debug.LogError("GameManager: assegna Ball, Left Paddle e Right Paddle nell'Inspector.", this);
            enabled = false;
            return;
        }

        if (menu == null && !TryGetComponent(out menu))
        {
            menu = gameObject.AddComponent<MenuUI>();
        }

        menu.PlayClicked += StartGame;

        UpdateScoreUI();
        ShowMenu(introText);
    }

    private void OnDestroy()
    {
        if (menu != null)
        {
            menu.PlayClicked -= StartGame;
        }
    }

    private void Update()
    {
        if (state != State.Menu) return;

     
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame ||
            keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            StartGame();
        }
    }


    public void StartGame()
    {
        if (state != State.Menu) return;

        leftScore = 0;
        rightScore = 0;
        UpdateScoreUI();

        leftPaddle.SetControl(PaddleController.ControlType.Player1);
        rightPaddle.SetControl(PaddleController.ControlType.Player2);

        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();
        SetPaddlesInput(true);

        menu.Hide();
        state = State.Playing;

        ball.ResetAndLaunch(0, serveDelay);
    }


    public void OnGoal(Goal.Side side)
    {
        if (state != State.Playing) return;

        if (side == Goal.Side.Left)
        {
            rightScore++;
        }
        else
        {
            leftScore++;
        }

        UpdateScoreUI();

        if (leftScore >= pointsToWin || rightScore >= pointsToWin)
        {
            EndMatch();
            return;
        }

     
        ball.ResetAndLaunch(0, serveDelay);
    }

    private void EndMatch()
    {
        state = State.GameOver;
        ball.Stop();
        SetPaddlesInput(false);

        string winner = leftScore > rightScore ? leftPlayerName : rightPlayerName;
        string result = $"{winner} vince!\n{leftScore} - {rightScore}";

        StartCoroutine(ShowMenuAfterDelay(result));
    }

    private IEnumerator ShowMenuAfterDelay(string subtitle)
    {
        yield return new WaitForSeconds(menuDelay);
        ShowMenu(subtitle);
    }

    private void ShowMenu(string subtitle)
    {
        state = State.Menu;

        ball.ResetToStart();
        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();
        SetPaddlesInput(false);

        menu.Show(subtitle);
    }

    private void SetPaddlesInput(bool enabled)
    {
        leftPaddle.InputEnabled = enabled;
        rightPaddle.InputEnabled = enabled;
    }

    private void UpdateScoreUI()
    {
        if (leftScoreText != null) leftScoreText.text = leftScore.ToString();
        if (rightScoreText != null) rightScoreText.text = rightScore.ToString();
    }
}
