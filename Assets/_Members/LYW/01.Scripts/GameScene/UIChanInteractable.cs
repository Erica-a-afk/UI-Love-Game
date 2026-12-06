using _01._Scripts.TextBoxScripts;
using _Members.LYG.Scripts.Agent.Player.Interactable;
using _Members.LYW.GameProgress;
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

        private bool selected;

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
            if (!selected || texter.IsPlaying) return;
            prompt.SetActive(false);
            Talk().Forget();
        }

        private async UniTask Talk()
        {
            int step = GameData.Load().GetTalkStep(character);
            await texter.StartDialogue(dialogues[Mathf.Min(step, dialogues.Length - 1)]);
            await UniTask.WaitUntil(() => !texter.IsPlaying, cancellationToken: destroyCancellationToken);
            GameData.CompleteTalk(character, dialogues.Length);
        }

        private void UpdatePrompt()
        {
            bool visible = selected && !texter.IsPlaying;
            if (prompt.activeSelf != visible) prompt.SetActive(visible);
        }

        private void OnDisable()
        {
            selected = false;
            prompt.SetActive(false);
        }
    }
}
