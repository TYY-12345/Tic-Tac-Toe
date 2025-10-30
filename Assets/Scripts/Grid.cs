using System.Collections;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public Material material;
    public Material hoverMaterial;
    public Renderer meshRenderer;
    public int id;

    private void Start()
    {
        meshRenderer = GetComponent<Renderer>();
    }

    public void EnterHover()
    {
        meshRenderer.material = hoverMaterial;
    }

    public void ExitHover()
    {
        meshRenderer.material = material;
    }
}
