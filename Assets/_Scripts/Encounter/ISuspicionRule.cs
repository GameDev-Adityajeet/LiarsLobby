public interface ISuspicionRule
{
    bool TryEvaluate(SuspicionContext context, out SuspicionFactor factor);
}