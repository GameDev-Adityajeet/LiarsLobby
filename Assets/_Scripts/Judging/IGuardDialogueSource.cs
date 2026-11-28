public interface IGuardDialogueSource
{
    bool TryGet(string guardId, out GuardLines lines);
}