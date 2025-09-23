using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public enum PlayerState { IDLE, MOVE, JUMP, FALL }

public class PlayerStateMachine
{
    public PlayerState currentState { get; private set; }
    private PlayerController playerController;
    private IState currentStateInstance;
    private Dictionary<PlayerState, IState> states = new Dictionary<PlayerState, IState>();

    public PlayerStateMachine(PlayerController _playerController)
    {
        playerController = _playerController;

        states[PlayerState.IDLE] = new IdleState(playerController);
        states[PlayerState.MOVE] = new MoveState(playerController);
        states[PlayerState.JUMP] = new JumpState(playerController);
        states[PlayerState.FALL] = new FallState(playerController);

        Initialize();
    }

    public void ChangeState(PlayerState newState)
    {
        if (newState == currentState) return;

        currentStateInstance?.OnExit();

        currentState = newState;
        currentStateInstance = states[currentState];

        currentStateInstance?.OnEnter();

        if (playerController != null)
        {
            playerController.animator.SetInteger("State", (int)currentState);
        }
    }

    private IState GetStateInterface(PlayerState state)
    {
        if (states.TryGetValue(state, out IState stateInstance))
        {
            return stateInstance;
        }
        return null;
    }

    private void Initialize()
    {
        currentState = PlayerState.IDLE;
        currentStateInstance = GetStateInterface(currentState);
    }

    public void Update(float deltaTime)
    {
        currentStateInstance?.Update(deltaTime);
    }

    public void FixedUpdate(float deltaTime)
    {
        currentStateInstance?.FixedUpdate(deltaTime);
    }
}
