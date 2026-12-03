using System;
using System.Collections;
using UnityEngine;

public sealed class MockTransport : ILlmTransport
{
    public enum Mode { GoodJson, Fenced, Garbage, ServerError, Timeout }

    public const string GoodJson =
        "{\"plausibility\":7,\"tone\":\"flattering\",\"trait_appeals\":[\"vain\"]," +
        "\"contradicts_memory\":false,\"guard_reply\":\"Hm, a plumber. You do have nice hands.\"," +
        "\"tell_hint\":\"He straightens his collar.\"}";

    public Mode Behaviour = Mode.GoodJson;
    public float DelaySeconds = 0.4f;

    public IEnumerator Post(string url, string jsonBody, float timeoutSeconds, Action<TransportResult> done)
    {
        if (Behaviour == Mode.Timeout)
        {
            yield return new WaitForSeconds(timeoutSeconds);
            done(new TransportResult { Ok = false, Status = 0, Error = "timeout" });
            yield break;
        }

        yield return new WaitForSeconds(DelaySeconds);

        switch (Behaviour)
        {
            case Mode.Garbage:
                done(new TransportResult { Ok = true, Status = 200, Body = "Sorry, I cannot help with that." });
                break;
            case Mode.ServerError:
                done(new TransportResult { Ok = false, Status = 500, Error = "HTTP/1.1 500 Internal Server Error" });
                break;
            case Mode.Fenced:
                done(new TransportResult { Ok = true, Status = 200, Body = "Sure!\n```json\n" + GoodJson + "\n```" });
                break;
            default:
                done(new TransportResult { Ok = true, Status = 200, Body = GoodJson });
                break;
        }
    }
}