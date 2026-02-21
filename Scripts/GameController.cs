using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum GameState { FreeRoam, Dialog, Battle }
public class GameController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;

    GameState state;

    private void Start()
    {
        DialogManager.Instance.OnShowDailog += () =>
        {
            state = GameState.Dialog;
        };
        DialogManager.Instance.OnHideDailog += () =>
        {
            if (state == GameState.Dialog)
                state = GameState.FreeRoam;
        };
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            playerController.HandleUpdate();
            
        } else if (state == GameState.Dialog)
        {
            DialogManager.Instance.HandleUpdate();

        } else if (state == GameState.Battle)
        {
            
        }
    }
}
