using System;
using System.Collections;

public interface ILlmTransport
{
    IEnumerator Post(string url, string jsonBody, float timeoutSeconds, Action<TransportResult> done);
}