using UnityEngine;

namespace GrappleGame.Architecture.Attributes
{
	/// <summary>
	/// Задаёт русскую подпись поля в инспекторе вместо имени переменной.
	/// </summary>
	public sealed class LabelAttribute : PropertyAttribute
	{
		public readonly string Label;

		public LabelAttribute(string label)
		{
			Label = label;
		}
	}
}
