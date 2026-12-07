using _01._Scripts.TextBoxScripts;
using _Members.LYG.Scripts.Agent.Player.Interactable;
using _Members.LYW.GameProgress;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.UISELECT;
using _Members.ENA.Like_System;
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.LYW.HouseTalk
{
    public class UIChanInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private Texter texter;
        [SerializeField] private HouseCharacter character;
        [SerializeField] private TextAsset[] dialogues;
        [SerializeField] private GameObject prompt;
        [SerializeField] private TextAsset greeting;
        [SerializeField] private SelectingUI skillSelection;
        [SerializeField] private GameObject skillPanel;

        private bool selected;
        private bool talking;
        private bool equip;

        private void Update() => UpdatePrompt();

        public void Show()
        {
            selected = true;
            UpdatePrompt();
        }

        public void Hide()
        {
            selected = false;
            UpdatePrompt();
        }

        public void Interact()
        {
            if (!selected || !texter || texter.IsPlaying || talking || (skillPanel && skillPanel.activeInHierarchy)) return;
            if (prompt) prompt.SetActive(false);
            Talk().Forget();
        }

        private async UniTask Talk()
        {
            talking = true;
            equip = false;
            try
            {
                if (!greeting || dialogues == null || dialogues.Length == 0)
                    throw new InvalidOperationException($"{name}: 인사 대화와 잡담 CSV 연결을 확인하세요.");
                await texter.StartDialogue(greeting);
                await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
                if (equip)
                {
                    PlayerManager.SetDialoguePlaying(true);
                    skillSelection.gameObject.SetActive(true);
                    skillSelection.enabled = true;
                    skillSelection.OpenSelection((UIType)Enum.Parse(typeof(UIType), character.ToString()));
                    await UniTask.WaitUntil(() => !skillPanel.activeInHierarchy, cancellationToken: destroyCancellationToken);
                    PlayerManager.SetDialoguePlaying(false);
                }
                else
                {
                    int step = GameData.Load().GetTalkStep(character);
                    await texter.StartDialogue(dialogues[Mathf.Min(step, dialogues.Length - 1)]);
                    await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
                    GameData.CompleteTalk(character, dialogues.Length);
                }
            }
            catch (OperationCanceledException) when (destroyCancellationToken.IsCancellationRequested) { }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
            finally
            {
                talking = false;
                if (!texter || !texter.IsPlaying) PlayerManager.SetDialoguePlaying(false);
            }
        }

        public void ChooseChat() => equip = false;
        public void ChooseSkill() => equip = true;

        private void UpdatePrompt()
        {
            bool visible = selected && texter && !texter.IsPlaying && !talking && (!skillPanel || !skillPanel.activeInHierarchy);
            if (prompt && prompt.activeSelf != visible) prompt.SetActive(visible);
        }

        private void OnDisable()
        {
            selected = false;
            if (prompt) prompt.SetActive(false);
        }
    }
}
