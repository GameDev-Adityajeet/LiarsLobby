using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public sealed class UnityWebRequestTransport : ILlmTransport
{
    public IEnumerator Post(string url, string jsonBody, float timeoutSeconds, Action<TransportResult> done)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(jsonBody ?? "");

        using (UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(bytes);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            float startedAt = Time.realtimeSinceStartup;
            request.SendWebRequest();

            while (!request.isDone)
            {
                if (Time.realtimeSinceStartup - startedAt > timeoutSeconds)
                {
                    request.Abort();
                    done(new TransportResult { Ok = false, Status = 0, Error = "timeout" });
                    yield break;
                }
                yield return null;
            }

            string responseText = request.downloadHandler != null ? request.downloadHandler.text : null;
            bool ok = request.result == UnityWebRequest.Result.Success;
            string detail = "";
            if (!ok && !string.IsNullOrEmpty(responseText))
            {
                detail = " | " + (responseText.Length > 200 ? responseText.Substring(0, 200) : responseText);
            }

            done(new TransportResult
            {
                Ok = ok,
                Status = request.responseCode,
                Body = responseText,
                Error = ok ? null : request.error + detail
            });
        }
    }
}