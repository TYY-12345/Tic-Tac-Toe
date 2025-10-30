using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public ChessBoard board;
    public Transform chessPiece;

    private void Update()
    {
        if (GameManager.instance.isPlayerRound)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform.TryGetComponent<Grid>(out Grid target))
                {
                    board.ChangeHover(target);
                    if (Input.GetMouseButtonDown(0) && board.isDropped[target.id] == 0)
                    {
                        board.Drop(target, chessPiece, 1);
                        StartCoroutine(GameManager.instance.TurnOver());
                    }
                }

            }
            else
            {
                board.ChangeHover(null);
            }
        }
    }
}
