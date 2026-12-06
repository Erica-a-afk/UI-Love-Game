using _01._Scripts.TextBoxScripts;
using _Members.LYG.Scripts.SceneChange;
using _Members.LYG.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYW.GameProgress
{
    public class BossMapUI : MonoBehaviour
    {
        [SerializeField] private MapCanvasOpener opener;
        [SerializeField] private BossSceneChangeHelper entry;
        [SerializeField] private Texter texter;
        [SerializeField] private Button glitch, trojan, cih;
        [SerializeField] private TMP_Text status;
        [SerializeField] private GameObject skillPanel;

        private void OnEnable()
        {
            if (texter.IsPlaying || (skillPanel && skillPanel.activeInHierarchy))
            {
                gameObject.SetActive(false);
                return;
            }

            var data = GameData.Load();
            glitch.interactable = !data.GlitchDefeated;
            trojan.interactable = !data.TrojanDefeated;
            cih.interactable = data.CanPrepareCIH;
            if (data.CIHDefeated) status.text = "CIH 처치 완료";
            else if (!data.TrojanDefeated) status.text = "CIH: 트로이 목마 처치 후 해금";
            else if (!data.CanPrepareCIH) status.text = "CIH: 구출된 세 명과 먼저 대화하세요";
            else if (!data.SharedAccessDone) status.text = "CIH를 선택하면 출격 준비 대화를 진행합니다";
            else status.text = "이동할 지역을 선택하세요";
        }

        private void Update()
        {
            if (texter.IsPlaying || (skillPanel && skillPanel.activeInHierarchy)) opener.Close();
        }

        public void Glitch() => Enter(SceneType.Glitch);
        public void Trojan() => Enter(SceneType.Troi);
        public void CIH() => Enter(SceneType.Cih);
        public void House() => opener.Close();

        private void Enter(SceneType boss)
        {
            if (texter.IsPlaying) return;
            opener.Close();
            entry.EnterBoss(boss);
        }
    }
}
