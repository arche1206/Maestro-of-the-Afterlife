using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// Firebase Realtime Database에 클리어 기록을 올리고 받아 온다.
// Firebase SDK 없이 인터넷 주소(REST)로 통신해서 WebGL과 PC에서 똑같이 동작한다.
public static class FirebaseRanking
{
    [Serializable]
    public class Record
    {
        public string name = "";
        public int time; // 1/100초 단위
    }

    private const int TimeoutSeconds = 10;

    // 기록 하나를 올린다. 끝나면 성공했는지를 onDone으로 알려 준다.
    public static IEnumerator Upload(string databaseUrl, Record record, Action<bool> onDone)
    {
        byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(record));

        using (UnityWebRequest request = new UnityWebRequest(GetAddress(databaseUrl), "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = TimeoutSeconds;

            yield return request.SendWebRequest();

            onDone(IsSuccess(request));
        }
    }

    // 빠른 순서로 count개를 받아 온다. 실패하면 onDone에 null을 준다.
    public static IEnumerator Download(string databaseUrl, int count, Action<List<Record>> onDone)
    {
        // %22는 따옴표다. orderBy="time"을 주소에 쓸 수 있게 바꾼 것이다.
        string address = GetAddress(databaseUrl) + "?orderBy=%22time%22&limitToFirst=" + count;

        using (UnityWebRequest request = UnityWebRequest.Get(address))
        {
            request.timeout = TimeoutSeconds;

            yield return request.SendWebRequest();

            onDone(IsSuccess(request) ? Parse(request.downloadHandler.text) : null);
        }
    }

    static string GetAddress(string databaseUrl)
    {
        return databaseUrl.Trim().TrimEnd('/') + "/rankings.json";
    }

    static bool IsSuccess(UnityWebRequest request)
    {
        if (request.result == UnityWebRequest.Result.Success)
            return true;

        // 규칙을 잘못 넣었거나 주소가 틀리면 여기에 이유가 나온다.
        Debug.LogWarning("Firebase 랭킹 오류: " + request.error + " " + request.downloadHandler.text);
        return false;
    }

    // Firebase는 {"-Oab1":{"name":"...","time":123},"-Oab2":{...}} 모양으로 준다.
    // JsonUtility는 "-Oab1"처럼 매번 다른 이름을 못 읽어서, 안쪽 { }를 하나씩 잘라서 읽힌다.
    static List<Record> Parse(string json)
    {
        List<Record> records = new List<Record>();

        bool inString = false;
        int depth = 0;
        int start = 0;

        for (int i = 0; i < json.Length; i++)
        {
            char c = json[i];

            if (inString)
            {
                // 이름 안에 든 따옴표나 괄호는 \" 처럼 들어 있으니 건너뛴다.
                if (c == '\\')
                    i++;
                else if (c == '"')
                    inString = false;
            }
            else if (c == '"')
            {
                inString = true;
            }
            else if (c == '{')
            {
                depth++;

                if (depth == 2)
                    start = i;
            }
            else if (c == '}')
            {
                if (depth == 2)
                    records.Add(JsonUtility.FromJson<Record>(json.Substring(start, i - start + 1)));

                depth--;
            }
        }

        // 받아 온 순서는 뒤섞여 있을 수 있어서 직접 정렬한다.
        records.Sort((a, b) => a.time.CompareTo(b.time));

        return records;
    }
}
