using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

namespace DefaultNamespace
{
	public class PositionSaver : MonoBehaviour
	{
		[SerializeField]
		public struct Data
		{
			public Vector3 Position;
			public float Time;
		}



		[ReadOnly, Tooltip("Create File")]
		public TextAsset _json;

		[field: SerializeField, HideInInspector]
		public List<Data> Records { get; private set; }

		private void Awake()
		{
            //todo comment: Что будет, если в теле этого условия не сделать выход из метода?
            //метод продолжит выполнение, но будут вызваны ошибки, так как методы будут ссылаться на _json с null


            if (_json == null)
			{
				gameObject.SetActive(false);
				Debug.LogError("Please, create TextAsset and add in field _json");
				return;
			}
			
			JsonUtility.FromJsonOverwrite(_json.text, this);
            //todo comment: Для чего нужна эта проверка (что она позволяет избежать)?
            //проверяет создана ли коллекция или нет, чтобы избежать ошибок, если  Records всё-таки равен null
            if (Records == null)
				Records = new List<Data>(10);
		}

		private void OnDrawGizmos()
		{
            //todo comment: Зачем нужны эти проверки (что они позволляют избежать)?
            //Так же позволяет избегать ошибок, при попытке записать в data значение, которого может и не быть в Records
            if (Records == null || Records.Count == 0) return;
			var data = Records;
			var prev = data[0].Position;
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(prev, 0.3f);
			//todo comment: Почему итерация начинается не с нулевого элемента?
			//Потому что операции с нулевым элементом проводятся выше, так скажем устанавливается "точка отсчёта" или же:
			//операция с нулевым элементом просто не нужна, она нарисует сферу на том же месте, что и методы выше, и нарисует линию из одной точки к ней самой же
			for (int i = 1; i < data.Count; i++)
			{
				var curr = data[i].Position;
				Gizmos.DrawWireSphere(curr, 0.3f);
				Gizmos.DrawLine(prev, curr);
				prev = curr;
			}
		}
		
#if UNITY_EDITOR
		[ContextMenu("Create File")]
		private void CreateFile()
		{
			//todo comment: Что происходит в этой строке?
			//переменной стрим присваивается значение нового файла, путь к которому комбинируется
			var stream = File.Create(Path.Combine(Application.dataPath, "Path.txt"));
			//todo comment: Подумайте для чего нужна эта строка? (а потом проверьте догадку, закомментировав) 
			//происходит освобождение ресурсов, 
			stream.Dispose();
			UnityEditor.AssetDatabase.Refresh();
			//В Unity можно искать объекты по их типу, для этого используется префикс "t:"
			//После нахождения, Юнити возвращает массив гуидов (которые в мета-файлах задаются, например)
			var guids = UnityEditor.AssetDatabase.FindAssets("t:TextAsset");
			foreach (var guid in guids)
			{
				//Этой командой можно получить путь к ассету через его гуид
				var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
				//Этой командой можно загрузить сам ассет
				var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                //todo comment: Для чего нужны эти проверки?
                //для того, чтобы не присваивать _json null и не вызывать ошибки.
                if (asset != null && asset.name == "Path")
				{
					_json = asset;
					UnityEditor.EditorUtility.SetDirty(this);
					UnityEditor.AssetDatabase.SaveAssets();
					UnityEditor.AssetDatabase.Refresh();
                    //todo comment: Почему мы здесь выходим, а не продолжаем итерироваться?
                    //потому что мы нашли нужный asset и выполнили необхлдимые методы.
                    return;
				}
			}
		}
#endif
		private void OnDestroy()
		{
			//todo logic...
			/*var rec = JsonUtility.ToJson(Records, this);
			string path = AssetDatabase.GetAssetPath(_json);
			StreamWriter writer = new StreamWriter(path);
			writer.Write(rec);
			writer.Close();
			*/
			JsonUtility.ToJson(Records, this);
		}

	}
}