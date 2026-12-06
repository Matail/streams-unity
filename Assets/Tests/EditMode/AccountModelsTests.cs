// 계정 요청·응답 모양 (docs/streams-api.md "계정")을 JsonUtility 가 제대로 읽고 쓰는지.
using NUnit.Framework;
using Streams.Net;
using UnityEngine;

public class AccountModelsTests
{
    [Test]
    public void SignupCarriesIdPasswordAndPlayer()
    {
        var json = JsonUtility.ToJson(new SignupRequest { username = "matail", password = "pw-1234567", playerId = "p-1" });
        StringAssert.Contains("\"username\":\"matail\"", json);
        StringAssert.Contains("\"password\":\"pw-1234567\"", json);
        StringAssert.Contains("\"playerId\":\"p-1\"", json);
    }

    [Test]
    public void LoginCarriesIdAndPasswordOnly()
    {
        var json = JsonUtility.ToJson(new LoginRequest { username = "matail", password = "pw-1234567" });
        StringAssert.Contains("\"username\":\"matail\"", json);
        StringAssert.DoesNotContain("playerId", json);
    }

    [Test]
    public void ResponseHasUsernameAndPlayer()
    {
        var res = JsonUtility.FromJson<AccountResponse>("{\"username\":\"matail\",\"playerId\":\"0b6e-uuid\"}");
        Assert.AreEqual("matail", res.username);
        Assert.AreEqual("0b6e-uuid", res.playerId);
    }
}
