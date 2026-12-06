// 로그인 화면 (docs/streams-api.md "계정"): 아이디 · 비밀번호로 가입하거나 로그인한다.
// 가입하면 지금 이 기기의 playerId 가 아이디에 묶이고, 다른 기기에서 로그인하면 그 playerId 로 바꿔 같은 레이팅으로 이어서 둔다.
using System;
using Streams.Net;
using UnityEngine;
using UnityEngine.UI;

namespace Streams.Presentation
{
    public sealed partial class GameController
    {
        static readonly Color BackGray = new Color(0.3f, 0.34f, 0.42f);

        GameObject accountPanel, logoutButton;
        GameObject[] loginOnly; // 로그인 전에만 보이는 줄 (아이디 · 비밀번호 · 로그인/가입)
        Text accountInfo, accountStatus, accountButtonLabel;
        InputField userInput, passInput;
        bool accountBusy;

        void ShowAccountPanel()
        {
            startPanel.SetActive(false);
            AccountStatus("", false);
            ShowAccountState();
            accountPanel.SetActive(true);
        }

        /// <summary>로그인돼 있으면 아이디와 로그아웃, 아니면 입력칸과 로그인 · 가입. 시작 화면 버튼 글자도 맞춘다.</summary>
        void ShowAccountState()
        {
            var user = ClientInfo.Username;
            bool loggedIn = user.Length > 0;
            accountButtonLabel.text = loggedIn ? $"로그인됨 · {user}" : "로그인 · 다른 기기에서 이어 하기";
            accountInfo.text = loggedIn
                ? $"{user}(으)로 로그인돼 있어요.\n다른 기기에서 같은 아이디로 로그인하면 이어서 둡니다."
                : "다른 기기에서 같은 아이디로 로그인하면\n같은 레이팅으로 이어서 둘 수 있어요.";
            foreach (var go in loginOnly) go.SetActive(!loggedIn);
            logoutButton.SetActive(loggedIn);
        }

        void AccountStatus(string text, bool error)
        {
            accountStatus.text = text;
            accountStatus.color = error ? Ui.Red : Ui.Muted;
        }

        /// <summary>시작 화면의 레이팅 줄을 비우고 지금 playerId 로 다시 읽는다.</summary>
        void ReloadRating()
        {
            rating = null;
            ratingLine.SetActive(false);
            autoLabel.text = "자동 매칭";
            autoIcon.enabled = false;
            LoadRating();
        }

        async void SubmitAccount(bool signup)
        {
            if (accountBusy) return;
            var user = (userInput.text ?? "").Trim();
            var pass = passInput.text ?? "";
            if (user.Length == 0 || pass.Length == 0) { AccountStatus("아이디와 비밀번호를 적어 주세요", true); return; }
            accountBusy = true;
            AccountStatus(signup ? "가입하는 중…" : "로그인하는 중…", false);
            var before = ClientInfo.PlayerId;
            try
            {
                var res = signup ? await ai.SignupAsync(user, pass) : await ai.LoginAsync(user, pass);
                passInput.text = "";
                ShowAccountState();
                if (res.playerId != before) ReloadRating();
                AccountStatus(signup ? "가입했어요. 다른 기기에서 이 아이디로 로그인하면 이어서 둘 수 있어요." : "로그인했어요.", false);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"{(signup ? "가입" : "로그인")} 실패: {e.Message}");
                AccountStatus((e as StreamsApiException)?.Error switch
                {
                    "invalid username" => "아이디는 영문 소문자·숫자·_ 3~16자로 적어 주세요.",
                    "invalid password" => "비밀번호는 8~64자로 적어 주세요.",
                    "username taken" => "이미 있는 아이디예요. 다른 아이디를 적어 주세요.",
                    "already registered" => "이 기기의 기록은 이미 다른 아이디에 이어져 있어요. 그 아이디로 로그인해 주세요.",
                    "wrong username or password" => "아이디나 비밀번호가 맞지 않아요.",
                    "too many requests" => "너무 자주 시도했어요. 1분 뒤 다시 해 주세요.",
                    _ => "잠시 뒤 다시 해 주세요.",
                }, true);
            }
            accountBusy = false;
        }

        /// <summary>로그아웃: 저장한 아이디와 playerId 를 지우고 새 익명 id 로 둔다 (아이디의 기록은 서버에 그대로).</summary>
        void Logout()
        {
            ClientInfo.Logout();
            ShowAccountState();
            ReloadRating();
            AccountStatus("로그아웃했어요. 다시 로그인하면 이어서 둘 수 있어요.", false);
        }

        void BuildAccountPanel(Transform parent)
        {
            var dim = Ui.Box("AccountPanel", parent, new Color(0, 0, 0, 0.7f));
            Ui.Fill(dim.rectTransform);
            accountPanel = dim.gameObject;
            var box = Panel("Box", dim.transform);
            box.rectTransform.sizeDelta = new Vector2(640, 700);
            var col = Column(box.rectTransform, 12, 36);
            Ui.Label("Title", col, "로그인", 48, Ui.Gold);
            accountInfo = Ui.Label("Info", col, "", 20, Ui.Muted);
            accountInfo.lineSpacing = 1.2f;

            var userLabel = Ui.Label("UserLabel", col, "아이디 (영문 소문자·숫자·_ 3~16자)", 20, Ui.Muted);
            userInput = Ui.Input("User", col, "아이디", 26, 16);
            // 서버와 같은 규칙: 소문자 · 숫자 · _ 만 (대문자는 소문자로)
            userInput.onValidateInput = (text, index, c) =>
                c < 128 && (char.IsLetterOrDigit(c) || c == '_') ? char.ToLowerInvariant(c) : '\0';
            Ui.Size(userInput, 0, 56);
            var passLabel = Ui.Label("PassLabel", col, "비밀번호 (8자 이상)", 20, Ui.Muted);
            passInput = Ui.Input("Pass", col, "비밀번호", 26, 64);
            passInput.contentType = InputField.ContentType.Password;
            Ui.Size(passInput, 0, 56);

            var row = Ui.Rect("Buttons", col);
            var h = Ui.Layout<HorizontalLayoutGroup>(row, 12);
            h.childForceExpandWidth = h.childForceExpandHeight = true;
            Ui.Size(row, 0, 64);
            Styled(Ui.Button("Login", row, "로그인", 22, () => SubmitAccount(false)), Ui.Blue);
            Styled(Ui.Button("Signup", row, "가입", 22, () => SubmitAccount(true)), Ui.Gold);
            var note = Ui.Label("Note", col, "가입하면 지금 이 기기의 레이팅이 그 아이디로 이어집니다.\n비밀번호는 찾을 수 없으니 잊지 마세요.", 18, Ui.Muted);
            note.lineSpacing = 1.2f;
            loginOnly = new[] { userLabel.gameObject, userInput.gameObject, passLabel.gameObject, passInput.gameObject, row.gameObject, note.gameObject };

            var logout = Styled(Ui.Button("Logout", col, "로그아웃", 22, Logout), Ui.Red);
            Ui.Size(logout, 0, 64);
            logoutButton = logout.gameObject;

            accountStatus = Ui.Label("Status", col, "", 20, Ui.Muted);
            accountStatus.horizontalOverflow = HorizontalWrapMode.Wrap; // 긴 오류 문구는 패널 폭에서 줄을 바꾼다
            accountStatus.lineSpacing = 1.2f;
            Ui.Size(Styled(Ui.Button("Back", col, "뒤로", 22, () =>
            {
                accountPanel.SetActive(false);
                startPanel.SetActive(true);
            }), BackGray), 0, 56);
            accountPanel.SetActive(false);
            ShowAccountState(); // 시작 화면 버튼 글자 (BuildStartPanel 다음에 부른다)
        }
    }
}
