using System;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYG.Scripts.SceneChange;
using DevLib.ServiceLocator;

namespace _Members.LYW.GameProgress
{
    public enum HouseCharacter { Setting, Info, Scene, Main }

    [Serializable]
    public struct GameData
    {
        public bool SettingRescued, InfoRescued, SceneRescued, MainRescued;
        public bool GlitchDefeated, TrojanDefeated, CIHDefeated;
        public int SettingTalkStep, InfoTalkStep, SceneTalkStep, MainTalkStep;
        public bool SharedAccessDone;

        public bool CanPrepareCIH => TrojanDefeated
            && MainTalkStep > 0 && InfoTalkStep > 0 && SceneTalkStep > 0
            && !CIHDefeated;

        public int GetTalkStep(HouseCharacter character)
        {
            switch (character)
            {
                case HouseCharacter.Setting: return SettingTalkStep;
                case HouseCharacter.Info: return InfoTalkStep;
                case HouseCharacter.Scene: return SceneTalkStep;
                case HouseCharacter.Main: return MainTalkStep;
                default: return 0;
            }
        }

        public static void CompleteTalk(HouseCharacter character, int count)
        {
            var data = Load();
            int next = Math.Min(data.GetTalkStep(character) + 1, count);
            switch (character)
            {
                case HouseCharacter.Setting: data.SettingTalkStep = next; break;
                case HouseCharacter.Info: data.InfoTalkStep = next; break;
                case HouseCharacter.Scene: data.SceneTalkStep = next; break;
                case HouseCharacter.Main: data.MainTalkStep = next; break;
            }
            data.Save();
        }

        public static GameData Load()
        {
            var saves = ServiceLocator.Get<SaveManager>();
            return saves.CanLoad<GameData>("GameData")
                ? saves.Load<GameData>("GameData")
                : new GameData { SettingRescued = true };
        }

        public void Save() => ServiceLocator.Get<SaveManager>().Save(this, "GameData");

        public static void Reset() => new GameData { SettingRescued = true }.Save();

        public bool IsBossDefeated(SceneType boss)
        {
            switch (boss)
            {
                case SceneType.Glitch: return GlitchDefeated;
                case SceneType.Troi: return TrojanDefeated;
                case SceneType.Cih: return CIHDefeated;
                default: return false;
            }
        }

        public static void DefeatBoss(SceneType boss)
        {
            var data = Load();
            switch (boss)
            {
                case SceneType.Glitch:
                    data.GlitchDefeated = true;
                    break;
                case SceneType.Troi:
                    data.TrojanDefeated = true;
                    data.MainRescued = data.InfoRescued = data.SceneRescued = true;
                    break;
                case SceneType.Cih:
                    data.CIHDefeated = true;
                    break;
                default:
                    return;
            }
            data.Save();
        }
    }
}
