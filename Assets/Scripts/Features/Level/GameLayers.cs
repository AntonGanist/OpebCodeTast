namespace GrappleGame.Features.Level
{
	/// <summary>
	/// Единые идентификаторы слоёв проекта. Значения продублированы в генераторе сцен,
	/// чтобы маски конфигов не зависели от порядка импорта ассетов.
	/// </summary>
	public static class GameLayers
	{
		public const int Player = 6;
		public const int Grappleable = 7;
		public const int Hazard = 8;
		public const int Finish = 9;
		public const int SlideSurface = 10;
		public const int Enemy = 11;

		public const int GroundMask = (1 << 0) | (1 << SlideSurface);
		public const int GrappleMask = ~(1 << Player);
	}
}
