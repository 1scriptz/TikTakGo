using System.Collections;
using System.Collections.Generic;
using UltimateTicTacToe;
using UnityEngine;

public class CameraScript : Singleton<CameraScript> {

    [SerializeField] Animator _animator = null;
    [SerializeField] string _parameterNameGlitch = "Glitch";

	// Use this for initialization
	void Start () {
        GameBoard.Instance.OnGameWinEvent += OnGameWin;
        
	}

   

    // Update is called once per frame
    void Update () {
		
	}

    void OnGameWin(GameWinEventData data)
    {
        if(data.winningSlotState != SlotState.X)
        {
            PlayGlitch();
        }
    }

    public void PlayGlitch()
    {
        _animator.SetTrigger(_parameterNameGlitch);
    }
}
