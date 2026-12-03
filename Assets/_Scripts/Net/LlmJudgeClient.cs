using System;
using System.Collections;
using UnityEngine;

public sealed class LlmJudgeClient
{
    public const int MaxPlayerText = 80;

    private readonly ILlmTransport _transport;
    private readonly string _url;
    private readonly float _timeoutSeconds;

    public LlmJudgeClient(ILlmTransport transport, string url, float timeoutSeconds)
    {
        if (transport == null)
        {
            throw new ArgumentNullException(nameof(transport));
        }
        if (float.IsNaN(timeoutSeconds) || timeoutSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(timeoutSeconds), "The timeout must be above zero.");
        }

        _transport = transport;
        _url = url;
        _timeoutSeconds = timeoutSeconds;
    }

    // Never throws. Always calls done exactly once (unless request or done is null).
    public IEnumerator Judge(LlmRequest request, Action<LlmOutcome> done)
    {
        if (request == null || done == null)
        {
            yield break;
        }

        if (string.IsNullOrWhiteSpace(_url))
        {
            done(Fail("no endpoint set", 0f));
            yield break;
        }

        request.text = LlmFeaturesSanitizer.Clean(request.text, MaxPlayerText);
        string body = JsonUtility.ToJson(request);

        float startedAt = Time.realtimeSinceStartup;
        TransportResult result = null;
        yield return _transport.Post(_url, body, _timeoutSeconds, r => result = r);
        float latency = Time.realtimeSinceStartup - startedAt;

        if (result == null)
        {
            done(Fail("no result from transport", latency));
            yield break;
        }

        if (!result.Ok)
        {
            done(Fail(result.Error ?? ("http " + result.Status), latency));
            yield break;
        }

        LlmFeatures features;
        string error;
        if (!LlmFeaturesSanitizer.TryParse(result.Body, request.text, out features, out error))
        {
            done(Fail(error, latency));
            yield break;
        }

        done(new LlmOutcome { UsedLlm = true, Features = features, LatencySeconds = latency });
    }

    private static LlmOutcome Fail(string reason, float latency)
    {
        return new LlmOutcome { UsedLlm = false, FailReason = reason, LatencySeconds = latency };
    }
}