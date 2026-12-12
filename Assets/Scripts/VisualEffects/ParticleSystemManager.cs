using System.Collections;
using System.Collections.Generic;
using UltimateTicTacToe;
using UnityEngine;

public class ParticleSystemManager : Singleton<ParticleSystemManager> {

    [SerializeField] ParticleSystem _psFireworks = null;
    [SerializeField] ParticleSystemStopBehavior _particleSystemStopBehaviour = ParticleSystemStopBehavior.StopEmitting;
    protected override void Awake()
    {
        base.Awake();
    }
    // Use this for initialization
    void Start () {
        EventManager.Instance.OnGameOverEvent += OnGameOver;
        EventManager.Instance.OnExitToMainMenuEvent += OnExitToMainMenu;
        EventManager.Instance.OnGameBoardInitedEvent += OnGameBoardReset;
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    void StopParticleSystem()
    {
        _psFireworks.Stop(true, _particleSystemStopBehaviour);
    }

    void OnExitToMainMenu()
    {
        StopParticleSystem();
    }

    /// <summary>
    /// Called when the game is reset
    /// </summary>
    void OnGameBoardReset()
    {
        StopParticleSystem();
    }

    void OnGameOver(SlotState slotState)
    {
        if(slotState == SlotState.X)
        {
            _psFireworks.Play(true);
        }
    }
}
