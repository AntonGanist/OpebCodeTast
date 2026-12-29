using UnityEngine;

namespace GrappleGame.Features.Grapple
{
	/// <summary>
	/// Маркер предмета, который можно зацепить крюком. В отличие от статического
	/// <see cref="GrappleAnchor"/> такой предмет сам притягивается к игроку.
	/// </summary>
	[RequireComponent(typeof(Rigidbody))]
	public sealed class GrapplePullable : MonoBehaviour
	{
		[SerializeField] Rigidbody _body;
		[SerializeField] float _stopDistance = -1f;

		public Rigidbody Body => _body;

		/// <summary>Переопределение дистанции остановки; отрицательное — брать из GrappleConfig.</summary>
		public float StopDistance => _stopDistance;

		void Awake()
		{
			if (_body == null)
			{
				_body = GetComponent<Rigidbody>();
			}
		}
	}
}
