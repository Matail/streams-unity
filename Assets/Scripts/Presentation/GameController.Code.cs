// 기록 코드 화면 (docs/streams-api.md "기록 코드"): 내 코드를 보여 주고,
// 다른 기기의 코드를 넣으면 그 playerId 로 바꿔 같은 레이팅으로 이어서 둔다.
using System;
using Streams.Net;
using UnityEngine;
using UnityEngine.UI;

namespace Streams.Presentation
{
    public sealed partial class GameController
    {
        static readonly Color BackGray = new Color(0.3f, 0.34f, 0.42f);

        GameObject codePanel;
        Text myCodeText, codeStatus;
        InputField codeLoadInput;
        string myCode; // 받아 둔 내 코드 (화면을 다시 열 때 또 묻지 않는다)
        bool codeBusy;

        void ShowCodePanel()
        {
            startPanel.SetActive(false);
            CodeStatus("", false);
            codePanel.SetActive(true);
            if (myCode == null) LoadMyCode();
        }

        void CodeStatus(string text, bool error)
        {
            codeStatus.text = text;
            codeStatus.color = error ? Ui.Red : Ui.Muted;
        }

        /// <summary>내 코드를 받는다 (없으면 서버가 만든다).</summary>
        async void LoadMyCode()
        {
            myCodeText.text = "…";
            try
            {
                myCode = (await ai.PlayerCodeAsync()).code;
                myCodeText.text = myCode;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"기록 코드를 받지 못함: {e.Message}");
                myCodeText.text = "-";
                CodeStatus("코드를 받지 못했어요. 잠시 뒤 다시 열어 주세요.", true);
            }
        }

        /// <summary>다른 기기의 코드로 그 playerId 를 받아 저장하고 레이팅을 다시 읽는다.</summary>
        async void LoadByCode()
        {
            if (codeBusy) return;
            var code = (codeLoadInput.text ?? "").Trim();
            if (code.Length != 8) { CodeStatus("코드 8자를 적어 주세요", true); return; }
            codeBusy = true;
            CodeStatus("불러오는 중…", false);
            var before = ClientInfo.PlayerId;
            try
            {
                var res = await ai.LoadPlayerCodeAsync(code);
                myCode = res.code;
                myCodeText.text = myCode;
                codeLoadInput.text = "";
                if (res.playerId == before)
                {
                    CodeStatus("지금 이 기기의 코드예요.", false);
                }
                else
                {
                    // 시작 화면의 레이팅 줄을 비우고 새 id 로 다시 읽는다
                    rating = null;
                    ratingLine.SetActive(false);
                    autoLabel.text = "자동 매칭";
                    autoIcon.enabled = false;
                    LoadRating();
                    CodeStatus("불러왔어요. 이제 이 코드의 레이팅으로 이어서 둡니다.", false);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"기록 코드를 불러오지 못함: {e.Message}");
                CodeStatus((e as StreamsApiException)?.Error switch
                {
                    "invalid code" => "코드 8자를 다시 확인해 주세요.",
                    "code not found" => "그런 코드가 없어요. 다시 확인해 주세요.",
                    "too many requests" => "너무 자주 시도했어요. 1분 뒤 다시 해 주세요.",
                    _ => "불러오지 못했어요. 잠시 뒤 다시 해 주세요.",
                }, true);
            }
            codeBusy = false;
        }

        void BuildCodePanel(Transform parent)
        {
            var dim = Ui.Box("CodePanel", parent, new Color(0, 0, 0, 0.7f));
            Ui.Fill(dim.rectTransform);
            codePanel = dim.gameObject;
            var box = Panel("Box", dim.transform);
            box.rectTransform.sizeDelta = new Vector2(640, 660);
            var col = Column(box.rectTransform, 14, 36);
            Ui.Label("Title", col, "기록 코드", 48, Ui.Gold);
            Ui.Label("MineLabel", col, "내 코드", 22, Ui.Muted);
            myCodeText = Ui.Label("Mine", col, "…", 48, Ui.Ink);
            Ui.Size(myCodeText, 0, 60);
            var note = Ui.Label("Note", col, "다른 기기에서 이 코드를 넣으면\n같은 레이팅으로 이어서 둘 수 있어요.", 20, Ui.Muted);
            note.lineSpacing = 1.2f;
            Ui.Label("LoadLabel", col, "다른 기기의 코드 불러오기", 22, Ui.Muted);
            codeLoadInput = Ui.Input("Code", col, "8자 코드", 26, 8);
            // 글자와 숫자만, 대문자로 (대시는 빼고 받는다 — 서버가 어느 쪽이든 받는다)
            codeLoadInput.onValidateInput = (text, index, c) => char.IsLetterOrDigit(c) && c < 128 ? char.ToUpperInvariant(c) : '\0';
            Ui.Size(codeLoadInput, 0, 56);
            Ui.Size(Styled(Ui.Button("Load", col, "불러오기", 22, LoadByCode), Ui.Blue), 0, 64);
            codeStatus = Ui.Label("Status", col, "", 22, Ui.Muted);
            Ui.Size(Styled(Ui.Button("Back", col, "뒤로", 22, () =>
            {
                codePanel.SetActive(false);
                startPanel.SetActive(true);
            }), BackGray), 0, 56);
            codePanel.SetActive(false);
        }
    }
}
