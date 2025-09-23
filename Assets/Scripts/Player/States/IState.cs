public interface IState
{
    void OnEnter();
    void OnExit();

    void FixedUpdate(float deltaTime);
    void Update(float deltaTime);    
}
