using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace FourIntoOne.Core
{
    /// <summary>
    /// 씬 전환 간에 유지되는 매니저용 제네릭 싱글톤 베이스 클래스.
    /// </summary>
    [NoAutoStaticsCleanup]
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<T>();

                    if (_instance == null)
                    {
                        var go = new GameObject(typeof(T).Name);
                        _instance = go.AddComponent<T>();
                    }
                }

                return _instance;
            }
        }

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = (T)this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
