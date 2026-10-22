using System.Collections.Generic;
using _Members.LYG.Scripts.Agent.Player;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

namespace _Members.LYG.Scripts.Editor
{
        public class SkillDataEditor : EditorWindow
        {
                [SerializeField] private VisualTreeAsset _editorView;
                
                private static TextAsset _csv;
                
                private string _generatePath;
                
                private ObjectField _csvField;
                
                private Button _folderBtn;
                private Label _soGeneratePathLabel;
                private Button _generateBtn;

                public void CreateGUI()
                {
                        rootVisualElement.Clear();

                        VisualElement root = new();
                        
                        _editorView.CloneTree(root);

                        _csvField = root.Q<ObjectField>("csv-file-field");
                        
                        _folderBtn = root.Q<Button>("select-folder-btn");
                        _soGeneratePathLabel = root.Q<Label>("generate-path-lbl");
                        
                        _generateBtn = root.Q<Button>("generate-btn");
                        
                        if (!string.IsNullOrEmpty(_generatePath))
                        {
                                _soGeneratePathLabel.text = FileUtil.GetProjectRelativePath(_generatePath);
                        }

                        _folderBtn.clicked += SelectFolder;
                        _generateBtn.clicked += Generate;
                        
                        rootVisualElement.Add(root);
                }
                
                private void Generate()
                {
                        GenerateSO();
                }

                [MenuItem("Members/Eric/ItemDataStructToItemDataSO")]
                public static void ShowWindow()
                {
                        SkillDataEditor window = GetWindow<SkillDataEditor>();
                        window.titleContent = new GUIContent("SkillDataEditor");
                        window.Show();
                }

                private void SelectFolder()
                {
                        _generatePath = EditorUtility.OpenFolderPanel("SO를 생성할 폴더를 선택하세요", _generatePath, "");

                        if (string.IsNullOrEmpty(_generatePath))
                                return;
                        
                        _soGeneratePathLabel.text = FileUtil.GetProjectRelativePath( _generatePath);
                        AssetDatabase.SaveAssets();
                }

                private void GenerateSO()
                {
                        if (_csv == null)
                        {
                                EditorUtility.DisplayDialog(
                                        "이것은 \"에러\"라는 것을 표시해주는 창", 
                                        "Csv 파일을 안 넣어 줬다는 걸 알려주는 텍스트", 
                                        "확인한다는 걸 알려주는 텍스트");
                                return;
                        }
                        
                        if (string.IsNullOrEmpty(_generatePath) || !Directory.Exists(_generatePath))
                        {
                                EditorUtility.DisplayDialog(
                                        "이것은 \"에러\"라는 것을 표시해주는 창", 
                                        "경로 설정이 올바르지 않다는 걸 알려주는 텍스트", 
                                        "확인한다는 걸 알려주는 텍스트");
                                return;
                        }

                        var itemDataStructs = new List<SkillDataStruct>(); //= CsvDataReader<SkillDataStruct>.ReadData(_csv, new SkillDataReadMap());

                        string ns = FileUtil.GetProjectRelativePath(_generatePath);
                        
                        foreach (var item in itemDataStructs)
                        {
                                var so = CreateInstance<SkillDataSO>();

                                so.Setting(item.Name, item.Description, item.Cooldown);
                                
                                string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{ns}/{item.Name}.asset");
                                
                                AssetDatabase.CreateAsset(so, assetPath);

                                Selection.activeObject = so;
                        }

                        AssetDatabase.SaveAssets();
                }
        }
}