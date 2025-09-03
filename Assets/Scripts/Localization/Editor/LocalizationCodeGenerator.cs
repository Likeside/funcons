using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

public static class LocalizationCodeGenerator
{
    private const string ScriptPath = "Assets/Scripts/Localization/LocalizedText.cs";

    [MenuItem("Tools/Generate Localization Code")]
    public static void GenerateCode()
    {
        // Get all fields from the Localisation class
        var fields = typeof(Localization).GetFields()
            .Select(f => f.Name)
            .ToList();

        // Generate the enum
        string enumCode = "public enum TextKey\n{\n";
        foreach (var field in fields)
        {
            enumCode += $"    {field},\n";
        }
        enumCode += "}\n";

        // Generate the UpdateText method
        string updateTextCode = "private void UpdateText()\n{\n";
        updateTextCode += "    switch (key)\n    {\n";
        foreach (var field in fields)
        {
            updateTextCode += $"        case TextKey.{field}:\n";
            updateTextCode += $"            _textComponent.text = LocalizationManager.Instance.Data.{field};\n";
            updateTextCode += "            break;\n";
        }
        updateTextCode += "    }\n}\n";

        // Combine everything into the final script
        string script = $@"
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{{
    {enumCode}

    [SerializeField] private TextKey key;
    private TMP_Text _textComponent;

    private void Awake() => _textComponent = GetComponent<TMP_Text>();

    private void OnEnable()
    {{
        if (LocalizationManager.Instance?.Data != null)
            UpdateText();
        else
            LocalizationManager.OnLocalizationLoaded += UpdateText;
    }}

    private void OnDisable()
    {{
        LocalizationManager.OnLocalizationLoaded -= UpdateText;
    }}

    {updateTextCode}
}}";

        // Write the script to the file
        File.WriteAllText(ScriptPath, script);
        AssetDatabase.Refresh();

        Debug.Log("Localization code generated successfully!");
    }
}