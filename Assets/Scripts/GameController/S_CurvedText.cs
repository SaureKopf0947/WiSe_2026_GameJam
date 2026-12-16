using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
[ExecuteAlways]
public class S_CurvedText : MonoBehaviour
{
    public float curveAmount = 10f;

    private TextMeshProUGUI textComponent;

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
    }

    void LateUpdate()
    {
        textComponent.havePropertiesChanged = true;
        textComponent.ForceMeshUpdate();

        TMP_TextInfo textInfo = textComponent.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible)
                continue;

            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;

            Vector3[] vertices =
                textInfo.meshInfo[materialIndex].vertices;

            float centerX =
                (vertices[vertexIndex].x +
                 vertices[vertexIndex + 2].x) / 2f;

            float curve = Mathf.Pow(centerX, 2) * curveAmount * 0.001f;

            for (int j = 0; j < 4; j++)
            {
                vertices[vertexIndex + j].y += curve;
            }
        }

        textComponent.UpdateVertexData(
            TMP_VertexDataUpdateFlags.Vertices
        );
    }
}