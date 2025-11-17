using UnityEngine;

namespace JiJungUtils
{
	public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		public static T instance { get; private set; }

		protected virtual void Awake()
		{
			if (instance == null)
			{
				instance = this as T;
				DontDestroyOnLoad(gameObject);
			}
			else if (instance != this)
			{
				Destroy(gameObject);
			}
		}
		protected virtual void OnDestroy()
		{
			if (instance == this)
				instance = null;
		}
	}
}