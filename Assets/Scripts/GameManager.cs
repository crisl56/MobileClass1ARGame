using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }


    [SerializeField] private GameObject WinPanel;
    public bool isGameWon { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogWarning($"More than one game instance exist in the scene! Destroying: {this.gameObject.name}");
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void WinGame()
    {
        if (isGameWon)
            return;

        isGameWon = true;
        WinPanel.SetActive(true);
    }
}
