// 레이팅 응답 모양 (docs/streams-api.md "레이팅")을 JsonUtility 가 제대로 읽고 쓰는지.
using NUnit.Framework;
using Streams.Net;
using UnityEngine;

public class RatingModelsTests
{
    [Test]
    public void AutoStartSendsAutoString()
    {
        var json = JsonUtility.ToJson(new AutoStartRequest { playerId = "p" });
        StringAssert.Contains("\"level\":\"auto\"", json);
        Assert.IsTrue(new SessionOptions(SessionOptions.AutoLevel).Auto);
        Assert.IsFalse(new SessionOptions(3).Auto);
    }

    [Test]
    public void FinishedMoveWithRating()
    {
        var res = JsonUtility.FromJson<MoveResponse>(
            "{\"token\":\"t\",\"aiSlot\":0,\"turn\":20,\"playerScore\":41,\"aiScore\":47,\"finished\":true," +
            "\"rating\":{\"rating\":1012,\"delta\":-8,\"games\":13,\"provisional\":false,\"suggestedLevel\":2}}");
        Assert.IsTrue(res.finished);
        Assert.AreEqual(1012, res.rating.rating);
        Assert.AreEqual(-8, res.rating.delta);
        Assert.AreEqual(13, res.rating.games);
        Assert.IsFalse(res.rating.provisional);
        Assert.AreEqual(2, res.rating.suggestedLevel);
    }

    [Test]
    public void MoveWithoutRatingIsNotRated()
    {
        // JsonUtility 는 없는 객체 필드도 빈 객체로 채운다 → AiSession 은 games > 0 일 때만 Rated 를 낸다
        var res = JsonUtility.FromJson<MoveResponse>("{\"token\":\"t\",\"aiSlot\":3,\"turn\":20,\"playerScore\":10,\"aiScore\":9,\"finished\":true}");
        Assert.IsTrue(res.rating == null || res.rating.games == 0);
    }

    [Test]
    public void RatingResponseWithLevels()
    {
        var res = JsonUtility.FromJson<RatingResponse>(
            "{\"rating\":960,\"games\":0,\"provisional\":true,\"suggestedLevel\":2," +
            "\"levels\":[{\"level\":1,\"name\":\"입문\",\"rating\":743},{\"level\":2,\"name\":\"보통\",\"rating\":1000}]}");
        Assert.AreEqual(960, res.rating);
        Assert.IsTrue(res.provisional);
        Assert.AreEqual(2, res.suggestedLevel);
        Assert.AreEqual(2, res.levels.Length);
        Assert.AreEqual("입문", res.levels[0].name);
        Assert.AreEqual(1000, res.levels[1].rating);
    }
}
