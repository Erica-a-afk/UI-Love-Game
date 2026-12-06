using UnityEngine;

namespace _Members.LYW.GameProgress
{
    public class HouseProgress : MonoBehaviour
    {
        [SerializeField] private GameObject setting, info, scene, main;

        private void Start()
        {
            var data = GameData.Load();
            setting.SetActive(data.SettingRescued);
            info.SetActive(data.InfoRescued);
            scene.SetActive(data.SceneRescued);
            main.SetActive(data.MainRescued);
        }
    }
}
