public class MeowAction : IPlayerAction
{
    public string tooManyMessage { get; private set; } = "Meow is for viewing the space, try 'Examine' for investigating things";
    public int minInputCount { get; private set; } = 0;
    public int maxInputCount { get; private set; } = 1;
    PlayerAction IPlayerAction.playerActionCode { get; } = PlayerAction.Meow;

    void IPlayerAction.Execute(ActionInput actionInput)
    {
        QueryRunner.RunMeowFacts();
    }
}
