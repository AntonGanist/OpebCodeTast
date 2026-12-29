namespace GrappleGame.EditorTools
{
	/// <summary>Пути всех генерируемых ассетов.</summary>
	public static class EditorPaths
	{
		public const string ProjectRoot = "Assets";
		public const string Configs = ProjectRoot + "/Configs";
		public const string Content = ProjectRoot + "/Content";
		public const string Materials = Content + "/Materials";
		public const string Prefabs = Content + "/Prefabs";
		public const string Resources = Content + "/Resources";
		public const string Scenes = ProjectRoot + "/Scenes";
		public const string Audio = ProjectRoot + "/Audio";
		public const string Models = Content + "/Models";
		public const string Shaders = Content + "/Shaders";
		public const string Other = ProjectRoot + "/other";

		public const string InputActions = Content + "/Input/GameInput.inputactions";

		public const string LoadingScene = Scenes + "/00_Loading.unity";
		public const string MenuScene = Scenes + "/01_MainMenu.unity";
		public const string LevelScene = Scenes + "/02_Level_01.unity";

		public const string PlayerPrefab = Prefabs + "/Player.prefab";
		public const string AnchorPrefab = Prefabs + "/GrappleAnchor.prefab";
		public const string DeathZonePrefab = Prefabs + "/DeathZone.prefab";
		public const string SlidingPlatformPrefab = Prefabs + "/SlidingPlatform.prefab";
		public const string FinishZonePrefab = Prefabs + "/FinishZone.prefab";
		public const string MovingPlatformPrefab = Prefabs + "/MovingPlatform.prefab";
		public const string RotatingPlatformPrefab = Prefabs + "/RotatingPlatform.prefab";
		public const string GravityZonePrefab = Prefabs + "/GravityZone.prefab";
		public const string AccelerationZonePrefab = Prefabs + "/AccelerationZone.prefab";
		public const string PullableCratePrefab = Prefabs + "/PullableCrate.prefab";
		public const string SmallEnemyPrefab = Prefabs + "/EnemySmall.prefab";
		public const string HeavyEnemyPrefab = Prefabs + "/EnemyHeavy.prefab";
		public const string ProjectContextPrefab = Resources + "/ProjectContext.prefab";

		public const string FrictionlessMaterial = Materials + "/M_Frictionless.physicMaterial";
		public const string YellowMaterial = Materials + "/M_GrappleYellow.mat";
		public const string RedMaterial = Materials + "/M_DeathRed.mat";
		public const string BlueMaterial = Materials + "/M_SlideBlue.mat";
		public const string GreenMaterial = Materials + "/M_FinishGreen.mat";
		public const string PurpleMaterial = Materials + "/M_MovingPurple.mat";
		public const string GravityZoneMaterial = Materials + "/M_GravityZone.mat";
		public const string AccelerationZoneMaterial = Materials + "/M_AccelerationZone.mat";
		public const string PullableMaterial = Materials + "/M_PullableCrate.mat";
		public const string SmallEnemyMaterial = Materials + "/M_EnemySmall.mat";
		public const string HeavyEnemyMaterial = Materials + "/M_EnemyHeavy.mat";
		public const string DarkMaterial = Materials + "/M_Dark.mat";
		public const string RopeMaterial = Materials + "/M_RopeYellow.mat";

		public const string PlayerConfig = Configs + "/PlayerConfig.asset";
		public const string GrappleConfig = Configs + "/GrappleConfig.asset";
		public const string EnemyConfig = Configs + "/EnemyConfig.asset";
		public const string CameraConfig = Configs + "/CameraConfig.asset";
		public const string LevelConfig = Configs + "/LevelConfig.asset";
	}
}
