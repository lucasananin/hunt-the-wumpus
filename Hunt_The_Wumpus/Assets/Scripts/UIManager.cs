using TMPro;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI statusText;
    public TMP_InputField moveInput;
    public TMP_InputField shootInput;
    [Space]
    [SerializeField] Button _moveButton = null;
    [SerializeField] Button _shootButton = null;

    WumpusGame game;

    IEnumerator Start()
    {
        yield return null;
        game = FindFirstObjectByType<WumpusGame>();
        UpdateStatus(game.GetStatusText());
    }

    private void OnEnable()
    {
        _moveButton.onClick.AddListener(OnMoveClicked);
        _shootButton.onClick.AddListener(OnShootClicked);
    }

    private void OnDisable()
    {
        _moveButton.onClick.RemoveListener(OnMoveClicked);
        _shootButton.onClick.RemoveListener(OnShootClicked);
    }

    public void OnMoveClicked()
    {
        if (int.TryParse(moveInput.text, out int room))
        {
            game.Move(room);
            UpdateStatus(game.GetStatusText());
            moveInput.text = "";
        }
    }

    public void OnShootClicked()
    {
        List<int> path = shootInput.text
            .Split(' ')
            .Where(s => int.TryParse(s, out _))
            .Select(int.Parse)
            .Take(5)
            .ToList();

        game.Shoot(path);
        UpdateStatus(game.GetStatusText());
        shootInput.text = "";
    }

    public void UpdateStatus(string text)
    {
        statusText.text = text;
    }
}
