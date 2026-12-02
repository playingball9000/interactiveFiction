public class MeowAction : IPlayerAction
{
    public string tooManyMessage { get; private set; } = "Just [meow] will suffice.";
    public int minInputCount { get; private set; } = 0;
    public int maxInputCount { get; private set; } = 1;
    PlayerAction IPlayerAction.playerActionCode { get; } = PlayerAction.Meow;

    void IPlayerAction.Execute(ActionInput actionInput)
    {
        StoryTextHandler.invokeUpdateStoryDisplay("You let out a majestic cry.");

        QueryRunner.RunMeowFacts();

        EventManager.Raise(GameEvent.ActionPerformed);
    }
}
