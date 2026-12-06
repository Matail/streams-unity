// 기록 코드 요청·응답 모양 (docs/streams-api.md "기록 코드")을 JsonUtility 가 제대로 읽고 쓰는지.
using NUnit.Framework;
using Streams.Net;
using UnityEngine;

public class PlayerCodeModelsTests
{
    [Test]
    public void RequestsCarryIdOrCode()
    {
        StringAssert.Contains("\"playerId\":\"p-1\"", JsonUtility.ToJson(new PlayerCodeRequest { playerId = "p-1" }));
        StringAssert.Contains("\"code\":\"K7Q2M9XD\"", JsonUtility.ToJson(new PlayerCodeLoadRequest { code = "K7Q2M9XD" }));
    }

    [Test]
    public void IssueResponseHasCodeOnly()
    {
        var res = JsonUtility.FromJson<PlayerCodeResponse>("{\"code\":\"K7Q2-M9XD\"}");
        Assert.AreEqual("K7Q2-M9XD", res.code);
        Assert.IsTrue(string.IsNullOrEmpty(res.playerId));
    }

    [Test]
    public void LoadResponseHasIdAndCode()
    {
        var res = JsonUtility.FromJson<PlayerCodeResponse>("{\"playerId\":\"0b6e-uuid\",\"code\":\"K7Q2-M9XD\"}");
        Assert.AreEqual("0b6e-uuid", res.playerId);
        Assert.AreEqual("K7Q2-M9XD", res.code);
    }
}
