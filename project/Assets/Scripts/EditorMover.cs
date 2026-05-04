using UnityEngine;

namespace DefaultNamespace
{
	
	[RequireComponent(typeof(PositionSaver))]
	public class EditorMover : MonoBehaviour
	{
		private PositionSaver _save;
		private float _currentDelay;

		//todo comment: Что произойдёт, если _delay > _duration?
		//если задержка будет больше продолжительности, то никаких изменений в игре происходить не будет
		//так как времени не достаточно
		[Range(0.2f, 1f)]
		private float _delay = 0.5f;
		[Min(0.2f)]
		private float _duration = 5f;

		private void Start()
		{
			//todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
			//потому что метод старт производится один раз - при запуске, а update периодически
			//а нам не нужно постоянно производить этот поиск
			_save = GetComponent<PositionSaver>();
			_save.Records.Clear();
			if (!(_duration > _delay))
			{
				_duration = _delay * 5;
			}
		}

		private void Update()
		{
			_duration -= Time.deltaTime;
			if (_duration <= 0f)
			{
				enabled = false;
				Debug.Log($"<b>{name}</b> finished", this);
				return;
			}

            //todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
            //вводится дополнительное значение, чтобы в случае того, если задержка будет слишком маленькая, увеличить её до нужного
            //иначе перемещение будет слишком быстрым
            _currentDelay -= Time.deltaTime;
			if (_currentDelay <= 0f)
			{
				_currentDelay = _delay;
				_save.Records.Add(new PositionSaver.Data
				{
					Position = transform.position,
					//todo comment: Для чего сохраняется значение игрового времени?
					//чтобы использовать его при воиспроизведении
					Time = Time.time,
				});
			}
		}
	}
}