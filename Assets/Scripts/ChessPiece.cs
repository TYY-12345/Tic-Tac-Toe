using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChessPiece : MonoBehaviour
{
    public AudioSource audioSource;

    private void OnCollisionEnter()
    {
        audioSource.Play();
    }
}
