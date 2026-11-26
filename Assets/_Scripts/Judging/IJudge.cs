using System.Threading;
using System.Threading.Tasks;

public interface IJudge
{
    Task<JudgeResult> JudgeAsync(JudgeInput input, CancellationToken cancellationToken = default);
}