using System;
using _Members.LYG.Scripts.SaveSystem;
using _Members.LYG.Scripts.SceneChange;
using DevLib.ServiceLocator;

namespace _Members.LYW.GameProgress
{
    [Serializable]
    public struct GameData
    {
        public bool SettingRescued, InfoRescued, SceneRescued, MainRescued;
        public bool GlitchDefeated, TrojanDefeated, CIHDefeated;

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
