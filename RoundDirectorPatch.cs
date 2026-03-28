using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TellMeMobs;

[HarmonyPatch(typeof(RoundDirector))]
public static class RoundDirectorPatch
{
    public static GameObject? textObject;
    public static TextMeshProUGUI? textMesh;

    private static float _nextUpdateTime;
    private static readonly float[] Sizes = { 24f, 18f, 14f, 11f };
    private static readonly FieldInfo MapToggledField =
        AccessTools.Field(typeof(MapToolController), "mapToggled");

    [HarmonyPostfix, HarmonyPatch(nameof(RoundDirector.Update))]
    public static void UpdateUI()
    {
        if (!SemiFunc.RunIsLevel())
        {
            return;
        }

        if (textObject == null)
        {
            GameObject hud = GameObject.Find("Game Hud");
            GameObject tax = GameObject.Find("Tax Haul");

            if (hud == null || tax == null)
            {
                return;
            }

            textObject = new GameObject();
            textObject.SetActive(false);
            textObject.name = "Mob Info";
            textObject.AddComponent<TextMeshProUGUI>();
            textObject.transform.SetParent(hud.transform, false);

            var sizeFitter = textObject.AddComponent<ContentSizeFitter>();

            sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            textMesh = textObject.GetComponent<TextMeshProUGUI>();
            textMesh.font = tax.GetComponent<TMP_Text>().font;
            textMesh.color = new Vector4(1f, 1f, 1f, 1f);
            textMesh.fontSize = 24f;
            textMesh.enableWordWrapping = false;
            textMesh.alignment = TextAlignmentOptions.BaselineRight;
            textMesh.horizontalAlignment = HorizontalAlignmentOptions.Right;
            textMesh.verticalAlignment = VerticalAlignmentOptions.Bottom;

            RectTransform component = textObject.GetComponent<RectTransform>();

            component.pivot = new Vector2(1f, 0f);
            component.anchoredPosition = new Vector2(0f, 0f);
            component.anchorMin = new Vector2(0f, 0f);
            component.anchorMax = new Vector2(1f, 0f);
        }
        else if (textMesh != null)
        {
            float now = Time.time;

            if (now < _nextUpdateTime)
            {
                return;
            }

            _nextUpdateTime = now + 0.25f;

            List<MobEntry> entries = TellMeMobsUtils.CollectMobEntries();
            string plainForSizing = TellMeMobsUtils.JoinMobPlain(entries);
            bool hasMessage = plainForSizing.Length > 0;
            MobLabelVisibility visibility = TellMeMobs.LabelVisibility.Value;
            bool mapOpen = SemiFunc.InputHold(InputKey.Map)
                || (MapToolController.instance != null
                && (bool) MapToggledField.GetValue(MapToolController.instance));
            bool showLabel = hasMessage && (visibility == MobLabelVisibility.Visible || (visibility == MobLabelVisibility.MapVisible && mapOpen));

            textObject.SetActive(showLabel);

            if (hasMessage)
            {
                int step = Mathf.Clamp((plainForSizing.Length - 1) / 48, 0, 3);
                float fontSize = Sizes[step];
                string richJoined = TellMeMobsUtils.JoinMobRich(entries, 48);

                textMesh.SetText(richJoined, true);
                textMesh.fontSize = fontSize;
                textMesh.lineSpacing = -fontSize * 1.5f;
            }
        }
    }
}
