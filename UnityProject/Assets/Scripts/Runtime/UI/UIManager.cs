using System;
using MagicEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagicEscape
{
    /// <summary>
    /// 모든 화면 패널과 HUD 텍스트를 관리한다. 퍼즐 규칙은 모르고, 받은 문자열을 보여 주기만 한다.
    /// 패널: Title / HUD / Pause / Clear / Read(단서 읽기) / Objective(Tab).
    /// </summary>
    [DefaultExecutionOrder(-40)]
    [DisallowMultipleComponent]
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject titlePanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject clearPanel;
        [SerializeField] private GameObject readPanel;
        [SerializeField] private GameObject objectivePanel;

        [Header("HUD")]
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private GameObject toastRoot;
        [SerializeField] private TMP_Text toastText;
        [SerializeField] private float toastSeconds = 3f;

        [Header("Read / Objective / Clear")]
        [SerializeField] private TMP_Text readTitleText;
        [SerializeField] private TMP_Text readBodyText;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private TMP_Text clearTimeText;
        [SerializeField] private TMP_Text clearMessageText;

        private float _toastHideAt;

        /// <summary>읽기 패널 열림/닫힘(true=열림). GameManager가 조작 잠금에 사용.</summary>
        public event Action<bool> ReadingChanged;

        public bool IsReading => readPanel != null && readPanel.activeSelf;
        RawImage _picture;

        public void ShowPicture(Texture2D picture, bool orderedScenes=false)
        {
            if(readPanel==null || picture==null)return;
            if(_picture==null)
            {
                _picture=new GameObject("PictureClue",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                _picture.transform.SetParent(readPanel.transform,false);
                _picture.rectTransform.anchoredPosition=new Vector2(0,15);
                _picture.raycastTarget=false;
            }
            float width=Mathf.Min(1120,500f*picture.width/picture.height);
            _picture.rectTransform.sizeDelta=new Vector2(width,width*picture.height/picture.width);
            // Separate authored order labels, never baked into the generated scene art.
            string[] order={"I","II","III","IV"};
            for(int i=0;i<order.Length;i++)
            {
                string name="PictureOrder_"+i;
                var existing=_picture.transform.Find(name);
                TMP_Text label=existing!=null?existing.GetComponent<TMP_Text>():null;
                if(orderedScenes && label==null)
                {
                    label=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();
                    label.transform.SetParent(_picture.transform,false);
                    label.font=readBodyText!=null?readBodyText.font:promptText.font;
                    label.fontSize=28;label.alignment=TextAlignmentOptions.Center;
                    label.color=new Color(.85f,.87f,.82f);label.raycastTarget=false;
                    label.rectTransform.sizeDelta=new Vector2(100,44);
                }
                if(label==null)continue;
                label.gameObject.SetActive(orderedScenes);
                label.text=order[i];
                label.rectTransform.anchoredPosition=new Vector2(width*(-.375f+i*.25f),_picture.rectTransform.sizeDelta.y*.39f);
            }
            var help=readPanel.transform.Find("CloseHelp") as RectTransform;
            if(help!=null){help.anchoredPosition=new Vector2(0,-290);help.SetAsLastSibling();}
            _picture.texture=picture;_picture.gameObject.SetActive(true);
            if(readTitleText!=null)readTitleText.text=string.Empty;
            if(readBodyText!=null)readBodyText.text=string.Empty;
            readPanel.SetActive(true);ReadingChanged?.Invoke(true);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            SetActive(readPanel, false);
            SetActive(objectivePanel, false);
            SetActive(toastRoot, false);
            SetPrompt(null);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (toastRoot != null && toastRoot.activeSelf && Time.unscaledTime >= _toastHideAt)
                toastRoot.SetActive(false);
        }

        /// <summary>흐름 상태에 맞춰 패널 전환.</summary>
        public void ShowFlow(GameFlowState state)
        {
            SetActive(titlePanel, state == GameFlowState.Title);
            SetActive(hudPanel, state == GameFlowState.Playing || state == GameFlowState.Paused);
            SetActive(pausePanel, state == GameFlowState.Paused);
            SetActive(clearPanel, state == GameFlowState.Cleared);
            if (state != GameFlowState.Playing)
            {
                SetPrompt(null);
                SetActive(objectivePanel, false);
                if (IsReading) CloseRead();
            }
        }

        /// <summary>크로스헤어 아래 "[E] ..." 프롬프트. null이면 숨김.</summary>
        public void SetPrompt(string verb)
        {
            if (promptText == null) return;
            bool show = !string.IsNullOrEmpty(verb);
            promptText.gameObject.SetActive(show);
            if (show) promptText.text = verb.StartsWith("[") ? verb : "<size=82%><color=#C6A465>[E]</color></size> " + verb;
        }

        public void ShowToast(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            Debug.Log("[Toast] " + message);
            if (toastText == null || toastRoot == null) return;
            toastText.text = message;
            toastRoot.SetActive(true);
            _toastHideAt = Time.unscaledTime + toastSeconds;
        }

        /// <summary>단서(액자·칠판·마법서) 읽기 패널. E 또는 ESC로 닫는다.</summary>
        public void ShowRead(string title, string body)
        {
            if(_picture!=null)_picture.gameObject.SetActive(false);
            if (readPanel == null) { ShowToast(body); return; }
            if (readTitleText != null) readTitleText.text = title;
            if (readBodyText != null) readBodyText.text = body;
            readPanel.SetActive(true);
            ReadingChanged?.Invoke(true);
        }

        public const string NotebookTitle = "낡은 실습 수첩";
        public const string NotebookBody =
            "창고 문은 봉인등 세 개가 모두 꺼져야 열린다.\n\n" +
            "하나. 칠판 그림과 벽에 걸린 액자를 맞춰 보고, 그 순서대로 제단 문양석을 누른다.\n" +
            "둘. 마법서에 그려진 대로 가마솥에 재료를 넣는다.\n" +
            "셋. 완성한 물약을 문 옆 봉인 장치에 쓴다.\n\n" +
            "상자 안과 천 밑을 잘 살필 것. 필요한 건 대개 그 아래에 있다.\n\n" +
            "E·좌클릭 살펴보기/사용    1–8·휠 물건 고르기    우클릭 내려놓기    Tab 목표";

        public void ReadNotebook()
        {
            if (toastRoot != null) toastRoot.SetActive(false);
            SetPrompt(null);
            ShowRead(NotebookTitle, NotebookBody);
        }

        public void CloseRead()
        {
            if (!IsReading) return;
            InventoryManager.Instance?.PutAwayNotebook();
            readPanel.SetActive(false);
            ReadingChanged?.Invoke(false);
        }

        public void ToggleObjective()
        {
            if (objectivePanel == null) return;
            bool show = !objectivePanel.activeSelf;
            objectivePanel.SetActive(show);
            if (show) RefreshObjective();
        }

        /// <summary>목표·힌트 텍스트를 GameManager 기준으로 갱신.</summary>
        public void RefreshObjective()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            if (objectiveText != null) objectiveText.text = gm.GetObjectiveText();
            if (hintText != null)
            {
                string hint = gm.GetVisualClueText();
                hintText.gameObject.SetActive(!string.IsNullOrEmpty(hint));
                hintText.text = string.IsNullOrEmpty(hint) ? string.Empty : "힌트: " + hint;
            }
        }

        public void ShowClear(float elapsedSeconds)
        {
            int total = Mathf.FloorToInt(elapsedSeconds);
            if (clearTimeText != null) clearTimeText.text = string.Format("탈출 시간 {0:00}:{1:00}", total / 60, total % 60);
            if (clearMessageText != null) clearMessageText.text = GameText.Ending;
        }

        // ---------- Button OnClick 연결용 ----------
        public void OnClickStart() { AudioManager.Play(SfxId.UiClick); if (GameManager.Instance != null) GameManager.Instance.StartGame(); }
        public void OnClickResume() { AudioManager.Play(SfxId.UiClick); if (GameManager.Instance != null) GameManager.Instance.Resume(); }
        public void OnClickRestart() { if (GameManager.Instance != null) GameManager.Instance.Restart(); }
        public void OnClickQuit() { if (GameManager.Instance != null) GameManager.Instance.QuitGame(); }

        private static void SetActive(GameObject go, bool active)
        {
            if (go != null && go.activeSelf != active) go.SetActive(active);
        }
    }
}
