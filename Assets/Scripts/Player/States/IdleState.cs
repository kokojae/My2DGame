using UnityEngine;

public class IdleState : IState
{
    private PlayerController playerController;

    public IdleState(PlayerController _playerController)
    {
        playerController = _playerController;
    }

    public void OnEnter()
    {
        Debug.Log("IdleState::OnEnter()");
    }

    public void OnExit()
    {
        Debug.Log("IdleState::OnExit()");
    }

    public void FixedUpdate(float deltaTime)
    {
        Debug.Log("IdleState::FixedUpdate()");
    }

    public void Update(float deltaTime)
    {
        // Debug.Log("IdleState::Update()");
    }
}
