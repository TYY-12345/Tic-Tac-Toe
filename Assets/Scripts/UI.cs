using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    private readonly string playerFirstText = "YOU FIRST";
    private readonly string botFirstText = "BOT FIRST";
    private readonly string winText = "YOU WIN";
    private readonly string loseText = "YOU LOSE";
    private readonly string drawText = "DRAW";
    public Text text;
    public Button replaybutton, quitbutton;
    public AudioSource audioSource;
    private WaitForSeconds delay = new(0.5f);

    private void Start()
    {
        replaybutton.onClick.AddListener(() => StartCoroutine(ReplayClicked()));
        quitbutton.onClick.AddListener(() => StartCoroutine(QuitClicked()));
    }

    public void Show(bool isBotFirst)
    {
        if (isBotFirst)
        {
            text.text = botFirstText;
        }
        else
        {
            text.text = playerFirstText;
        }
        text.color = Color.gray;
        text.transform.gameObject.SetActive(true);
    }
    public void Show(GameManager.Result result)
    {
        switch (result)
        {
            case GameManager.Result.win:
                text.text = winText;
                text.color = Color.green;
                break;
            case GameManager.Result.lose:
                text.text = loseText;
                text.color = Color.red;
                break;
            case GameManager.Result.draw:
                text.text = drawText;
                text.color = Color.blue;
                break;
        }
        text.transform.gameObject.SetActive(true);
    }

    public void Hide()
    {
        text.transform.gameObject.SetActive(false);
    }

    private IEnumerator ReplayClicked()
    {
        audioSource.Play();
        yield return delay;
        GameManager.instance.Replay();
    }

    private IEnumerator QuitClicked()
    {
        audioSource.Play();
        yield return delay;
        GameManager.instance.Quit();
    }
}
