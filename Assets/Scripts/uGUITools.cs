using UnityEngine;
#if UNITY_EDITOR

using UnityEditor;
public class uGUITools : MonoBehaviour {
	[MenuItem("Tools/Open persistentPath")]
    static void OpenPersistentPath()
    {
		string itemPath = Application.persistentDataPath;
        itemPath = itemPath.Replace(@"/", @"\");   // explorer doesn't like front slashes
        System.Diagnostics.Process.Start("explorer.exe", "/select,"+itemPath);
    }

	[MenuItem("uGUI/Anchors to Corners %[")]
	static void AnchorsToCorners(){
		foreach(Transform transform in Selection.transforms){
			RectTransform t = transform as RectTransform;
			RectTransform pt = Selection.activeTransform.parent as RectTransform;

			if(t == null || pt == null) return;
			
			Vector2 newAnchorsMin = new Vector2(t.anchorMin.x + t.offsetMin.x / pt.rect.width,
			                                    t.anchorMin.y + t.offsetMin.y / pt.rect.height);
			Vector2 newAnchorsMax = new Vector2(t.anchorMax.x + t.offsetMax.x / pt.rect.width,
			                                    t.anchorMax.y + t.offsetMax.y / pt.rect.height);

			t.anchorMin = newAnchorsMin;
			t.anchorMax = newAnchorsMax;
			t.offsetMin = t.offsetMax = new Vector2(0, 0);
		}
	}

	[MenuItem("uGUI/Corners to Anchors %]")]
	static void CornersToAnchors(){
		foreach(Transform transform in Selection.transforms){
			RectTransform t = transform as RectTransform;

			if(t == null) return;

			t.offsetMin = t.offsetMax = new Vector2(0, 0);
		}
	}

	[MenuItem("uGUI/Mirror Horizontally Around Anchors %;")]
	static void MirrorHorizontallyAnchors(){
		MirrorHorizontally(false);
	}

	[MenuItem("uGUI/Mirror Horizontally Around Parent Center %:")]
	static void MirrorHorizontallyParent(){
		MirrorHorizontally(true);
	}

	static void MirrorHorizontally(bool mirrorAnchors){
		foreach(Transform transform in Selection.transforms){
			RectTransform t = transform as RectTransform;
			RectTransform pt = Selection.activeTransform.parent as RectTransform;
			
			if(t == null || pt == null) return;

			if(mirrorAnchors){
				Vector2 oldAnchorMin = t.anchorMin;
				t.anchorMin = new Vector2(1 - t.anchorMax.x, t.anchorMin.y);
				t.anchorMax = new Vector2(1 - oldAnchorMin.x, t.anchorMax.y);
			}

			Vector2 oldOffsetMin = t.offsetMin;
			t.offsetMin = new Vector2(-t.offsetMax.x, t.offsetMin.y);
			t.offsetMax = new Vector2(-oldOffsetMin.x, t.offsetMax.y);

			t.localScale = new Vector3(-t.localScale.x, t.localScale.y, t.localScale.z);
		}
	}

	[MenuItem("uGUI/Mirror Vertically Around Anchors %'")]
	static void MirrorVerticallyAnchors(){
		MirrorVertically(false);
	}
	
	[MenuItem("uGUI/Mirror Vertically Around Parent Center %\"")]
	static void MirrorVerticallyParent(){
		MirrorVertically(true);
	}
	
	static void MirrorVertically(bool mirrorAnchors){
		foreach(Transform transform in Selection.transforms){
			RectTransform t = transform as RectTransform;
			RectTransform pt = Selection.activeTransform.parent as RectTransform;
			
			if(t == null || pt == null) return;
			
			if(mirrorAnchors){
				Vector2 oldAnchorMin = t.anchorMin;
				t.anchorMin = new Vector2(t.anchorMin.x, 1 - t.anchorMax.y);
				t.anchorMax = new Vector2(t.anchorMax.x, 1 - oldAnchorMin.y);
			}
			
			Vector2 oldOffsetMin = t.offsetMin;
			t.offsetMin = new Vector2(t.offsetMin.x, -t.offsetMax.y);
			t.offsetMax = new Vector2(t.offsetMax.x, -oldOffsetMin.y);
			
			t.localScale = new Vector3(t.localScale.x, -t.localScale.y, t.localScale.z);
		}
	}




	[MenuItem("Tools/Fill font 13x13")]
	static void FillFont()
	{
		Font _font = Selection.activeObject as Font;

		CharacterInfo[] newCharacterInfo = new CharacterInfo[13 * 13];

		for (float y = 12; y >= 0; y--)
		{
			for (float x = 0; x <= 12; x++)
			{
				int i = (int)(13 * (12 - y) + x);
				newCharacterInfo[i] = new CharacterInfo();

				newCharacterInfo[i].index = i + 32;
				if (i + 32 > 127)
					newCharacterInfo[i].index = i + 32 + 912;

				newCharacterInfo[i].uv = new Rect((1f/13f) * x, (1f/13f) * y, 1f/13f, 1f/13f);
				newCharacterInfo[i].vert = new Rect(0f, 0f, 102.4f, -102.4f);
				newCharacterInfo[i].width = 102.4f;
			}
		}

		_font.characterInfo = newCharacterInfo;

		Selection.activeObject = null;
		Selection.SetActiveObjectWithContext(_font, null);
	}
}
#endif