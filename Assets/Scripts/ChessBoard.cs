using UnityEngine;

public class ChessBoard : MonoBehaviour
{
    public Grid[] grids;
    public AudioSource audioSource;
    public AudioClip hoverSound, clickSound;
    public bool[] isHovering { get; } = new bool[9];
    public int[] isDropped { get; } = new int[9];
    private int lastDrop;

    public void ChangeHover(Grid target)
    {
        foreach (var grid in grids)
        {
            if (grid == target)
            {
                if (!isHovering[grid.id] && isDropped[grid.id] == 0)
                {
                    audioSource.clip = hoverSound;
                    audioSource.Play();
                    isHovering[grid.id] = true;
                    grid.EnterHover();
                }
                    
            }
            else
            {
                isHovering[grid.id] = false;
                grid.ExitHover();
            }
        }
    }



    public void Drop(Grid target, Transform chessPiece, int chessPieceType)
    {
        if (isDropped[target.id] == 0)
        {
            if (chessPieceType == 1)
            {
                audioSource.clip = clickSound;
                audioSource.Play();
            }
            lastDrop = target.id;
            Instantiate(chessPiece, target.transform.position + Vector3.up * 2f, Quaternion.identity);
            isDropped[lastDrop] = chessPieceType;
            isHovering[lastDrop] = false;
            target.ExitHover();
        }
    }

    public bool CheckLink(int id = -1, int type = 0)
    {
        if (id == -1) id = lastDrop;
        int x = id / 3;
        int y = id % 3;
        if (type == 0) type = isDropped[id];
        if (isDropped[(x + 1) % 3 * 3 + y] == type && isDropped[(x + 2) % 3 * 3 + y] == type) return true;
        if (isDropped[x * 3 + (y + 1) % 3] == type && isDropped[x * 3 + (y + 2) % 3] == type) return true;
        if (id == 0 || id == 4 || id == 8)
        {
            if (isDropped[0] == type && isDropped[4] == type && isDropped[8] == type) return true;
        }
        if (id == 2 || id == 4 || id == 6)
        {
            if (isDropped[2] == type && isDropped[4] == type && isDropped[6] == type) return true;
        }
        return false;
    }

    public bool CheckNearby(int id, int type)
    {
        int x = id / 3;
        int y = id % 3;
        for (int i = -1; i <= 1; ++i)
        {
            for (int j = -1; j < 1; ++j)
            {
                int _x = x + i;
                int _y = y + j;
                if (_x < 0 || _x >= 3) continue;
                if (_y < 0 || _y >= 3) continue;
                int _id = _x * 3 + _y;
                if (isDropped[_id] == type) return true;
            }
        }
        return false;
    }
}
