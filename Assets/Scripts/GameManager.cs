using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public UI ui;
    public ChessBoard board;
    public Transform chessPiece;
    private readonly WaitForSeconds delay = new (1f);
    private int cnt = 0;
    public bool isPlayerRound;
    public enum Result { win, lose, draw };

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void OnEnable()
    {
        StartCoroutine(GameStart());
    }

    private IEnumerator GameStart()
    {
        yield return delay;
        bool isBotFirst = Random.value < 0.5f;
        ui.Show(isBotFirst);
        yield return delay;
        ui.Hide();
        if (isBotFirst)
        {
            BotPlay();
            yield return delay;
        }
        isPlayerRound = true;
    }

    private void BotPlay()
    {
        ++cnt;
        int id;
        for (int i = 0, r = Random.Range(0, 9); i < 9; ++i)
        {
            id = (i + r) % 9;
            if (board.isDropped[id] != 0) continue;
            if (board.CheckLink(id, -1) && Random.value < 0.75f)
            {
                board.Drop(board.grids[id], chessPiece, -1);
                return;
            }
        }
        for (int i = 0, r = Random.Range(0, 9); i < 9; ++i)
        {
            id = (i + r) % 9;
            if (board.isDropped[id] != 0) continue;
            if (board.CheckLink(id, 1) && Random.value < 0.75f)
            {
                board.Drop(board.grids[id], chessPiece, -1);
                return;
            }
        }
        for (int i = 0, r = Random.Range(0, 9); i < 9; ++i)
        {
            id = (i + r) % 9;
            if (board.isDropped[id] != 0) continue;
            if (board.CheckNearby(id, -1) && Random.value < 0.75f)
            {
                board.Drop(board.grids[id], chessPiece, -1);
                return;
            }
        }
        do
        {
            id = Random.Range(0, 8);
        } while (board.isDropped[id] != 0);
        board.Drop(board.grids[id], chessPiece, -1);
    }

    public IEnumerator TurnOver()
    {
        isPlayerRound = false;
        ++cnt;
        yield return delay;
        if (board.CheckLink())
        {
            StartCoroutine(GameOver(Result.win));
            yield break;
        }
        else if (cnt == 9)
        {
            StartCoroutine(GameOver(Result.draw));
            yield break;
        }
        BotPlay();
        yield return delay;
        if (board.CheckLink())
        {
            StartCoroutine(GameOver(Result.lose));
            yield break;
        }
        else if (cnt == 9)
        {
            StartCoroutine(GameOver(Result.draw));
            yield break;
        }
        isPlayerRound = true;
    }

    private IEnumerator GameOver(Result result)
    {
        ui.Show(result);
        yield return delay;
        ui.Hide();
        SceneManager.LoadScene(0);
    }

    public void Replay()
    {
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
