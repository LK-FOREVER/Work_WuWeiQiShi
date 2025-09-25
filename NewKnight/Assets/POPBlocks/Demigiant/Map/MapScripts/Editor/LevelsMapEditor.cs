using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace POPBlocks.MapScripts.Editor
{
	[CustomEditor (typeof(LevelsMap))]
	public class LevelsMapEditor : LevelsEditorBase {
		private LevelsMap _levelsMap;

		private float _width;
		private float _height;
		bool fixToggle;

		public void OnEnable () {
			_levelsMap = target as LevelsMap;
		}

		public override void OnInspectorGUI () {
			GUILayout.BeginVertical ();
			fixToggle = EditorGUILayout.Toggle ("fix map", fixToggle);
			if (!fixToggle) {
				if (_levelsMap.IsGenerated) {
				
					DrawStarsSettings ();
					DrawMapCameraSettings ();

					DrawLevelClickSettings ();

					if (GUILayout.Button ("Clear all", GUILayout.MinWidth (120)) &&
					    EditorUtility.DisplayDialog ("Delete all?",
						    "Are you sure that you want to delete all levels map settings?", "Delete", "Cancel")) {
						Clear ();
					}
				} else {
					DrawGenerateDraft ();
				}
			} else {
				DrawDefaultInspector ();
			}
			GUILayout.Space (16);
			GUILayout.EndVertical ();

			EditorUtility.SetDirty (_levelsMap);
		}



		private void Clear () {
			while (_levelsMap.transform.childCount > 0) {
				DestroyImmediate (_levelsMap.transform.GetChild (0).gameObject);
			}
			_levelsMap.IsGenerated = false;
			DisableScrolling ();
		}

		#region Generation

		private void DrawGenerateDraft () {
			GUILayout.BeginVertical ("Box");
			_levelsMap.Count = EditorGUILayout.IntField ("Count", _levelsMap.Count);
			_levelsMap.MapLevelPrefab = EditorGUILayout.ObjectField ("Level prefab", _levelsMap.MapLevelPrefab, typeof(MapLevel), false) as MapLevel;
			_levelsMap.CharacterPrefab = EditorGUILayout.ObjectField ("Character prefab", _levelsMap.CharacterPrefab, typeof(Transform), false) as Transform;
			GUILayout.EndVertical ();

			if (GUILayout.Button ("Generate draft", GUILayout.MinWidth (120))) {
				//Generate ();
				_levelsMap.IsGenerated = true;
				SetStarsEnabled (_levelsMap, false);
			}
		}


		private void InitBounds () {
			_height = Camera.main.orthographicSize * 2 * 0.9f;
			_width = _height * 1.33333f * 0.9f;
		}

		private List<MapLevel> GenerateLevels () {
			GameObject goLevels = new GameObject ("Levels");
			goLevels.transform.parent = _levelsMap.transform;
			float[] points = DevideLineToPoints (_levelsMap.Count);
			List<MapLevel> levels = new List<MapLevel> ();
			for (int i = 0; i < _levelsMap.Count; i++) {
				MapLevel mapLevel = CreateMapLevel (points [i], i + 1);
				mapLevel.transform.parent = goLevels.transform;
				levels.Add (mapLevel);
			}
			UpdateLevelsNumber (levels);
			return levels;
		}

		private MapLevel CreateMapLevel (float point, int number) {
			Vector3 position;
			if (point < 1f / 3f)
				position = GetPosition (point * 3f, _width, 0, _height / 3f, 0);
			else if (point < 2f / 3f)
				position = GetPosition ((point - 1f / 3f) * 3f, -_width, _width, _height / 3f, _height / 3f);
			else
				position = GetPosition ((point - 2f / 3f) * 3f, _width, 0, _height / 3f, _height * 2f / 3f);
			return CreateMapLevel (position, number, _levelsMap.MapLevelPrefab);
		}



		private Vector3 GetPosition (float p, float width, float xOffset, float height, float yOffset) {
			return new Vector3 (
				xOffset + p * width - _width / 2f,
				yOffset + p * height - _height / 2f,
				0f);
		}

		/// <summary>
		/// Devide [0,1] line to array of points.
		/// If count = 1, ret {0}
		/// If count = 2, ret {0, 1}
		/// If count = 3, ret {0, 0.5, 1}
		/// If count = 4, ret {0, 0.25, 0.25, 1}
		/// </summary>
		private float[] DevideLineToPoints (int pointsCount) {
			if (pointsCount <= 0)
				return new float[0];

			float[] points = new float[pointsCount];
			for (int i = 0; i < pointsCount; i++)
				points [i] = i * 1f / (pointsCount - 1);

			return points;
		}


		#endregion

		#region Stars

		private void DrawStarsSettings () {
			if (_levelsMap.StarsEnabled) {
				if (GUILayout.Button ("Disable stars")) {
					SetStarsEnabled (_levelsMap, false);
				} else {
					DrawEnableState ();
				}
			} else {
				if (GUILayout.Button ("Enable stars")) {
					SetStarsEnabled (_levelsMap, true);
				}
			}
		}

		private void DrawEnableState () {
			GUILayout.BeginVertical ("Box");
			GUILayout.Label ("Stars enabled:");
			StarsType starsType = (StarsType)EditorGUILayout.EnumPopup ("Stars type", _levelsMap.StarsType);
			if (starsType != _levelsMap.StarsType)
				_levelsMap.SetStarsType (starsType);
			GUILayout.EndVertical ();
		}

		#endregion

		#region Map camera

		private void DrawMapCameraSettings () {
			if (_levelsMap.ScrollingEnabled) {
				if (GUILayout.Button ("Disable map scrolling"))
					DisableScrolling ();
				//else
				//	//DrawMapCameraBounds ();
			} else {
				if (GUILayout.Button ("Enable map scrolling"))
					EnableScrolling (Camera.main);
			}
		}

		private void EnableScrolling (Camera camera) {
		
			EditorUtility.SetDirty (_levelsMap);
		}

		private void DisableScrolling () {
			_levelsMap.ScrollingEnabled = false;
		
			EditorUtility.SetDirty (_levelsMap);
		}

		

		#endregion

		#region Level selection confirmation

		private void DrawLevelClickSettings () {
			if (_levelsMap.IsClickEnabled) {
				if (GUILayout.Button ("Disable levels click/tap")) {
					_levelsMap.IsClickEnabled = false;
					EditorUtility.SetDirty (_levelsMap);
				}
				DrawConfirmationSettings ();
			} else {
				if (GUILayout.Button ("Enable levels click/tap")) {
					_levelsMap.IsClickEnabled = true;
					EditorUtility.SetDirty (_levelsMap);
				}
			}
		}

		private void DrawConfirmationSettings () {
			GUILayout.BeginVertical ("Box");
			string helpString = "Level click/tap enabled.\n";

			if (_levelsMap.IsConfirmationEnabled) {
				helpString +=
					"Confirmation enabled: Click/tap level on map and catch 'LevelsMap.LevelSelected' event. After confirmation call 'LevelsMap.GoToLevel' method.";
				GUILayout.Box (helpString);
				if (GUILayout.Button ("Disable confirmation")) {
					_levelsMap.IsConfirmationEnabled = false;
					EditorUtility.SetDirty (_levelsMap);
				}
			} else {
				helpString += "Confirmation disabled: Click/tap level on map for character moving to level.";
				GUILayout.Box (helpString);
				if (GUILayout.Button ("Enable confirmation")) {
					_levelsMap.IsConfirmationEnabled = true;
					EditorUtility.SetDirty (_levelsMap);
				}
			}

			GUILayout.EndVertical ();
		}

		#endregion
	}
}
