using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		public PositionSaver _save;

		private int _index;
		private PositionSaver.Data _prev;
		private float _duration;

		private void Start()
		{
			////todo comment: зачем нужны эти проверки?
			///проверяет наличие сохранения, чтобы было что повторять
			if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
				//todo comment: Для чего выключается этот компонент?
				//чтобы продолжение кода не вызывало ошибок
				enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
			//todo comment: Что проверяет это условие (с какой целью)? 
			//проверяет больше ли время с активации приложения, чем время объекта, для того
			if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
				//todo comment: Для чего нужна эта проверка?
				//не превысил ли индекс число записанных действий
				if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
			//todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
			//вычисляется delta, которая позже нужна для передвижения объекта
			var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);

			//todo comment: Зачем нужна эта проверка?
			//чтобы проверить является ли delta всё её числом, а не NaN // арифмитические действия с NaN всегда дают NaN
			if (float.IsNaN(delta)) delta = 0f;

            //todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
            //происходит перемещение объекта по линейной интерполяции, через метод Lerp, который её вычислият.
            //линейная интерполяция  - метод оценки промежуточных значений фун-ции на основе уже известных точек:
            //_prev.Position, curr.Position 
            transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}