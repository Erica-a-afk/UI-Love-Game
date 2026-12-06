using System;
using _Members.ENA.Like_System;
using _Members.LYG.Scripts.SaveSystem;
using DevLib.ServiceLocator;
using UnityEngine;

namespace _Members.LYG.Scripts.UISELECT
{
        public class UISelectManager : MonoBehaviour, ISavable
        {
                [Serializable]
                public struct UIStruct
                {
                        public string firstName;
                        public string secondName;
                }

                public UIStruct data = new();
                
                private void Awake()
                {
                        ServiceLocator.Register(this);
                }

                private void Start()
                {
                        Load();
                }

                public bool CanSetData(int num, string names)
                {
                        if (num is not 1 and not 2 ||
                            !Enum.TryParse(names, out UIType type) ||
                            !Enum.IsDefined(typeof(UIType), type) 
                            || type == UIType.None ||
                            names != type.ToString())
                                return false;

                        if (num == 1)
                        {
                                return data.secondName != names;
                        }
                        else
                        {
                                return data.firstName != names;
                        }
                }

                public void SetData(int num, string names)
                {
                        if (!CanSetData(num, names))
                                return;

                        if (num == 1)
                        {
                                data.firstName = names;
                        }
                        else
                        {
                                data.secondName = names;
                        }

                        Save();
                }

                public void Save()
                {
                        ServiceLocator.Get<SaveManager>().Save(data, "UISelect");
                }

                public void Load()
                {
                        if (ServiceLocator.Get<SaveManager>().CanLoad<UIStruct>("UISelect"))
                                data = ServiceLocator.Get<SaveManager>().Load<UIStruct>("UISelect");
                }

                private void OnDestroy()
                {
                        if (ServiceLocator.Get<UISelectManager>() == this)
                                ServiceLocator.Unregister<UISelectManager>();
                }
        }
}