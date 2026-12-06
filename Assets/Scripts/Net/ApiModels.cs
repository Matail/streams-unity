// /api/streams 요청·응답 모양. 계약: docs/streams-api.md (원본은 my-site 리포).
// JsonUtility 로 직렬화하므로 공개 필드 + [Serializable]. 응답에 없는 필드는 기본값(0/false/null).
using System;

namespace Streams.Net
{
    [Serializable]
    public class StartRequest
    {
        public int level;
        public string playerId;
    }

    /// <summary>단계를 서버가 레이팅으로 고른다 (level: "auto"). 응답은 StartResponse — level 이 고른 단계.</summary>
    [Serializable]
    public class AutoStartRequest
    {
        public string level = "auto";
        public string playerId;
    }

    [Serializable]
    public class StartResponse
    {
        public string gameId;
        public string token;
        public int level;
        public string levelName;
        public int turn;
        public int card;
    }

    [Serializable]
    public class MoveRequest
    {
        public string token;
        public int slot;
        public int thinkMs;
    }

    [Serializable]
    public class MoveResponse
    {
        public string token;
        public int aiSlot;
        public int turn;
        public int playerScore;
        public int aiScore;
        public int nextCard;   // finished 이면 0
        public bool finished;
        public RatingInfo rating; // 마지막 수가 레이팅에 반영됐을 때만 온다. JsonUtility 는 없어도 빈 객체를 만드므로 games > 0 으로 가린다
    }

    // 레이팅 (docs/streams-api.md "레이팅", 점수 기반 Elo): 마지막 /move 의 rating, POST /rating

    [Serializable]
    public class RatingInfo
    {
        public int rating;
        public int delta;          // 이번 판으로 바뀐 값 (/move 에서만)
        public int games;          // 반영한 판 수
        public bool provisional;   // games < 10 — "배치 중"
        public int suggestedLevel; // 자동 매칭이 고를 단계 1~5
    }

    [Serializable]
    public class RatingRequest
    {
        public string playerId;
    }

    [Serializable]
    public class LevelRating
    {
        public int level;
        public string name;
        public int rating;
    }

    [Serializable]
    public class RatingResponse : RatingInfo
    {
        public LevelRating[] levels; // AI 단계 레이팅 (입문 → 마스터)
    }

    // 계정 (docs/streams-api.md "계정"): POST /signup, /login

    [Serializable]
    public class SignupRequest
    {
        public string username;
        public string password;
        public string playerId; // 지금 이 기기의 id — 새 아이디에 묶인다
    }

    [Serializable]
    public class LoginRequest
    {
        public string username;
        public string password;
    }

    [Serializable]
    public class AccountResponse
    {
        public string username; // 서버가 정리한 모양 (소문자)
        public string playerId; // 로그인이면 이 기기에 저장해 앞으로 쓸 id
    }

    // 멀티 방 (docs/streams-api.md "멀티 (방)"): POST /rooms, /rooms/{code}/join

    [Serializable]
    public class RoomRequest
    {
        public string name;     // 닉네임 1~12자
        public string playerId;
    }

    [Serializable]
    public class RoomTicket
    {
        public string code;      // 방 코드 6자
        public int seat;         // 내 자리 0~7
        public string seatToken; // 웹소켓 hello 에 쓰는 비밀값
    }

    [Serializable]
    public class ErrorResponse
    {
        public string error;
    }

    public sealed class StreamsApiException : Exception
    {
        /// <summary>HTTP 상태. 0 = 서버에 닿지 못함 (네트워크).</summary>
        public readonly long Status;
        public readonly string Error;

        public StreamsApiException(long status, string error)
            : base($"STREAMS API {status}: {error}")
        {
            Status = status;
            Error = error;
        }

        /// <summary>같은 요청을 그대로 다시 보내도 되는 실패 (네트워크, 5xx).</summary>
        public bool Retryable => Status == 0 || Status >= 500;
    }
}
