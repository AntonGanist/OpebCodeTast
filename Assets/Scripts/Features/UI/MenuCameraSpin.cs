using UnityEngine;

namespace GrappleGame.Features.UI
{
	/// <summary>Медленное вращение камеры вокруг диорамы в главном меню.</summary>
	public sealed class MenuCameraSpin : MonoBehaviour
	{
		[SerializeField] Transform _target;
		[SerializeField] float _degreesPerSecond = 7f;

		void Update()
		{
			if (_target == null)
			{
				return;
			}

			transform.RotateAround(_target.position, Vector3.up, _degreesPerSecond * Time.deltaTime);
			transform.LookAt(_target.position);
		}
	}
}
