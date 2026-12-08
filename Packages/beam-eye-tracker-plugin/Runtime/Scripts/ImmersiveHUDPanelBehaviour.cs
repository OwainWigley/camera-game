/**
 * Copyright (C) 2025 Eyeware Tech SA
 *
 * All rights reserved
 */
using System;
using System.Collections.Generic;
using System.Linq;
//using Codice.Client.Common.GameUI;
//using Codice.CM.Common;
using Eyeware.BeamEyeTracker.Unity;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Eyeware.BeamEyeTracker.Unity
{
    /// <summary>
    /// Controls the opacity of a UI panel and its children using a CanvasGroup based on whether
    /// the user is looking at the element to increase immersion.
    ///
    /// This script should only be attached to a parent GameObject (e.g., a HUD panel)
    /// that contains child UI elements like Images, Text, or Sliders. Attaching it to
    /// individual UI elements may lead to unexpected behavior.
    /// </summary>
    public class ImmersiveHUDPanelBehaviour : BeamEyeTrackerMonoBehaviour
    {
        public enum OnScreenPosition
        {
            Undefined,
            TopLeft,
            TopMiddle,
            TopRight,
            CenterLeft,
            CenterRight,
            BottomLeft,
            BottomMiddle,
            BottomRight
        }

        private static readonly IReadOnlyDictionary<
            OnScreenPosition,
            Vector2
        > VIEWPORT_COORDINATES = new Dictionary<OnScreenPosition, Vector2>
        {
            { OnScreenPosition.Undefined, new Vector2(0.5f, 0.5f) },
            { OnScreenPosition.TopLeft, new Vector2(0.0f, 1.0f) },
            { OnScreenPosition.TopMiddle, new Vector2(0.5f, 1.0f) },
            { OnScreenPosition.TopRight, new Vector2(1.0f, 1.0f) },
            { OnScreenPosition.CenterLeft, new Vector2(0.0f, 0.5f) },
            { OnScreenPosition.CenterRight, new Vector2(1.0f, 0.5f) },
            { OnScreenPosition.BottomLeft, new Vector2(0.0f, 0.0f) },
            { OnScreenPosition.BottomMiddle, new Vector2(0.5f, 0.0f) },
            { OnScreenPosition.BottomRight, new Vector2(1.0f, 0.0f) }
        };

        // Config
        public float fadeOutSpeed = 2f;
        public float fadeInSpeed = 10f;
        public float minOpacity = 0.2f;

        // added - variables for ui elements
        private Vector3 startPositionHealth;
        private Vector3 startScaleHealth;
        private Vector3 startPositionSkills;
        private Vector3 startScaleSkills;
        private Vector3 startPositionMinimap;
        private Vector3 startScaleMinimap;
        [SerializeField] private Image healthBarImage;
        [SerializeField] private float healthChangeVisibleDuration = 2f;
        private float healthChangeVisibleUntil;
        private bool targetVisible = true;
        [SerializeField] private Camera minimapCamera;
        public enum uiElementTypeEnum
        {
            Health,
            Skills,
            Minimap,
            Other
        }
        public uiElementTypeEnum uiElementType = uiElementTypeEnum.Other;

        // Unity components cached for performance
        private CanvasGroup canvasGroup;
        private Canvas canvas;
        private RectTransform rectTransform;

        // State
        //private bool isFadingOut = false;
        //private bool isFadingIn = false;

        // added - variables for transforming skills
        [Serializable]
        private class SkillsChildMotion
        {
            public RectTransform child;
            public Vector3 hiddenOffset;

            [NonSerialized] public Vector3 shownPosition;
            [NonSerialized] public Vector3 originalWorldScale;
        }
        [SerializeField]
        private SkillsChildMotion[] skillsChildMotions = new SkillsChildMotion[4];

        void Start()
        {
            // Get the CanvasGroup component or add one if not present
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            // Set initial opacity to fully visible
            canvasGroup.alpha = 1f;
            canvas = GetComponentInParent<Canvas>();
            rectTransform = GetComponent<RectTransform>();

            // added - variables for ui elements
            if (uiElementType == uiElementTypeEnum.Health)
            {
                startPositionHealth = gameObject.transform.localPosition + new Vector3(960, -540, 0);
                startScaleHealth = gameObject.transform.localScale;
                if (healthBarImage == null)
                    healthBarImage = GetComponent<Image>();
            }
            else if (uiElementType == uiElementTypeEnum.Skills)
            {
                startPositionSkills = gameObject.transform.localPosition + new Vector3(960, 540, 0);
                startScaleSkills = gameObject.transform.localScale;

                foreach (SkillsChildMotion motion in skillsChildMotions)
                {
                    if (motion.child == null)
                        continue;

                    motion.shownPosition = motion.child.anchoredPosition3D;
                    motion.originalWorldScale = motion.child.lossyScale;
                }
            }
            else if (uiElementType == uiElementTypeEnum.Minimap)
            {
                startPositionMinimap = gameObject.transform.localPosition + new Vector3(-960, 540, 0);
                startScaleMinimap = gameObject.transform.localScale;

                if (minimapCamera != null && minimapCamera.orthographic)
                    minimapCamera.orthographicSize = 5f;
            }
        }

        void Update()
        {
            /*
            if (betInputDevice == null)
            {
                return;
            }

            OnScreenPosition onScreenPosition = getScreenPositionForThisElement();
            if (onScreenPosition == OnScreenPosition.Undefined)
            {
                return;
            }

            float likelihoodOfUserLookingThis = 1.0f;

            switch (onScreenPosition)
            {
                case OnScreenPosition.TopLeft:
                    likelihoodOfUserLookingThis =
                        betInputDevice.isLookingAtTopLeftCorner.ReadValue();
                    break;
                case OnScreenPosition.TopMiddle:
                    likelihoodOfUserLookingThis = betInputDevice.isLookingAtTopMiddle.ReadValue();
                    break;
                case OnScreenPosition.TopRight:
                    likelihoodOfUserLookingThis =
                        betInputDevice.isLookingAtTopRightCorner.ReadValue();
                    break;
                case OnScreenPosition.CenterLeft:
                    likelihoodOfUserLookingThis = betInputDevice.isLookingAtCenterLeft.ReadValue();
                    break;
                case OnScreenPosition.CenterRight:
                    likelihoodOfUserLookingThis = betInputDevice.isLookingAtCenterRight.ReadValue();
                    break;
                case OnScreenPosition.BottomLeft:
                    likelihoodOfUserLookingThis =
                        betInputDevice.isLookingAtBottomLeftCorner.ReadValue();
                    break;
                case OnScreenPosition.BottomMiddle:
                    likelihoodOfUserLookingThis =
                        betInputDevice.isLookingAtBottomMiddle.ReadValue();
                    break;
                case OnScreenPosition.BottomRight:
                    likelihoodOfUserLookingThis =
                        betInputDevice.isLookingAtBottomRightCorner.ReadValue();
                    break;
            }

            bool isLookingAtThis = likelihoodOfUserLookingThis > 0.5f;

            if (betInputDevice.trackingStatus.ReadValue() != 1)
            {
                // When there is no data coming from the eye tracker, we assume the user is
                // looking at the element as that is the safe choice from a UX perspective.
                isLookingAtThis = true;
            }

            if (!isLookingAtThis)
            {
                // Start fading out if not already fading out
                if (!isFadingOut)
                {
                    isFadingOut = true;
                    isFadingIn = false;
                    StopAllCoroutines();
                    if (uiElementType != uiElementTypeEnum.Health)
                        StartCoroutine(FadeTo(minOpacity, fadeOutSpeed));
                    else 
                        StartCoroutine(FadeTo(minOpacity, fadeOutSpeed, startPosition, startScale));
                }
            }
            else
            {
                // Start fading in if not already fading in
                if (!isFadingIn)
                {
                    isFadingIn = true;
                    isFadingOut = false;
                    StopAllCoroutines();
                    if (uiElementType != uiElementTypeEnum.Health)
                        StartCoroutine(FadeTo(1f, fadeInSpeed));
                    else
                        StartCoroutine(FadeTo(1f, fadeInSpeed, startPosition * 2, startScale * 2));
                }
            }
            //*/


            // changed - so update function works correctly with moving and scaling ui elements
            if (canvasGroup == null)
            {
                return;
            }

            bool isLookingAtThis = true;

            if (betInputDevice != null)
            {
                OnScreenPosition onScreenPosition = getScreenPositionForThisElement();

                if (onScreenPosition != OnScreenPosition.Undefined)
                {
                    float likelihoodOfUserLookingThis = 1.0f;

                    switch (onScreenPosition)
                    {
                        case OnScreenPosition.TopLeft:
                            likelihoodOfUserLookingThis =
                                betInputDevice.isLookingAtTopLeftCorner.ReadValue();
                            break;
                        case OnScreenPosition.TopMiddle:
                            likelihoodOfUserLookingThis = betInputDevice.isLookingAtTopMiddle.ReadValue();
                            break;
                        case OnScreenPosition.TopRight:
                            likelihoodOfUserLookingThis =
                                betInputDevice.isLookingAtTopRightCorner.ReadValue();
                            break;
                        case OnScreenPosition.CenterLeft:
                            likelihoodOfUserLookingThis = betInputDevice.isLookingAtCenterLeft.ReadValue();
                            break;
                        case OnScreenPosition.CenterRight:
                            likelihoodOfUserLookingThis = betInputDevice.isLookingAtCenterRight.ReadValue();
                            break;
                        case OnScreenPosition.BottomLeft:
                            likelihoodOfUserLookingThis =
                                betInputDevice.isLookingAtBottomLeftCorner.ReadValue();
                            break;
                        case OnScreenPosition.BottomMiddle:
                            likelihoodOfUserLookingThis =
                                betInputDevice.isLookingAtBottomMiddle.ReadValue();
                            break;
                        case OnScreenPosition.BottomRight:
                            likelihoodOfUserLookingThis =
                                betInputDevice.isLookingAtBottomRightCorner.ReadValue();
                            break;
                    }

                    isLookingAtThis = likelihoodOfUserLookingThis > 0.5f;

                    if (betInputDevice.trackingStatus.ReadValue() != 1)
                        isLookingAtThis = true;
                }
            }

            bool healthChangeIsRecent = Time.time < healthChangeVisibleUntil;
            bool shouldBeVisible = isLookingAtThis || healthChangeIsRecent;

            if (shouldBeVisible == targetVisible)
                return;

            targetVisible = shouldBeVisible;
            StopAllCoroutines();

            if (shouldBeVisible)
            {
                if (uiElementType == uiElementTypeEnum.Health)
                    StartCoroutine(FadeTo(1f, fadeInSpeed, startPositionHealth * 2, startScaleHealth * 2, new Vector3(960, -540, 0)));
                else if (uiElementType == uiElementTypeEnum.Skills)
                    StartCoroutine(FadeTo(1f, fadeInSpeed, startPositionSkills + new Vector3(70, 70, 0), startScaleSkills * 2.5f, new Vector3(960, 540, 0)));
                else if (uiElementType == uiElementTypeEnum.Minimap)
                    StartCoroutine(FadeTo(1f, fadeInSpeed, startPositionMinimap + new Vector3(-95, -95, 0), startScaleMinimap * 2, new Vector3(-960, 540, 0)));
                else
                    StartCoroutine(FadeTo(1f, fadeInSpeed));
            }
            else
            {
                if (uiElementType == uiElementTypeEnum.Health)
                    StartCoroutine(FadeTo(minOpacity, fadeOutSpeed, startPositionHealth, startScaleHealth, new Vector3(960, -540, 0)));
                else if (uiElementType == uiElementTypeEnum.Skills)
                    StartCoroutine(FadeTo(minOpacity, fadeOutSpeed, startPositionSkills, startScaleSkills, new Vector3(960, 540, 0)));
                else if (uiElementType == uiElementTypeEnum.Minimap)
                    StartCoroutine(FadeTo(minOpacity, fadeOutSpeed, startPositionMinimap, startScaleMinimap, new Vector3(-960, 540, 0)));
                else
                    StartCoroutine(FadeTo(minOpacity, fadeOutSpeed));
            }
        }

        private OnScreenPosition getScreenPositionForThisElement()
        {
            // We calculate the center of the element referred to the screen space, whose approach
            // depends on the canvas' render mode
            Vector2 screenSpaceCenter = new Vector2(0, 0);
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                Vector3[] worldCorners = new Vector3[4];
                rectTransform.GetWorldCorners(worldCorners);
                // add up opposite corners to later get the mean/center of the element
                screenSpaceCenter = new Vector2(
                    worldCorners[0].x + worldCorners[2].x,
                    worldCorners[0].y + worldCorners[2].y
                );
            }
            else
            {
                Vector3[] localCorners = new Vector3[4];
                rectTransform.GetLocalCorners(localCorners);
                // Get the camera to use according to the canvas' render mode
                Camera canvasCamera;
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                {
                    canvasCamera = canvas.worldCamera;
                }
                else
                {
                    canvasCamera = Camera.main;
                }
                if (canvasCamera == null)
                {
                    return OnScreenPosition.Undefined;
                }

                // Add the top left and bottom right corners
                foreach (var i in new[] { 0, 2 })
                {
                    Vector3 worldPos = rectTransform.TransformPoint(localCorners[i]);
                    Vector3 screenPoint = canvasCamera.WorldToScreenPoint(worldPos);
                    screenSpaceCenter += new Vector2(screenPoint.x, screenPoint.y);
                }
            }
            screenSpaceCenter /= 2f; // calculate middle point

            // We calculate the center of the element within the -normalized- screen space
            Vector2 viewportSpaceCenter = new Vector2(
                screenSpaceCenter[0] / Screen.width,
                screenSpaceCenter[1] / Screen.height
            );

            // We calculate the distance of the center of the element to each of the corners of the screen
            var distances = Enum.GetValues(typeof(OnScreenPosition))
                .Cast<OnScreenPosition>()
                .ToDictionary(
                    position => position,
                    position =>
                        Vector2.Distance(viewportSpaceCenter, VIEWPORT_COORDINATES[position])
                );

            return distances.OrderBy(d => d.Value).First().Key;
        }

        private System.Collections.IEnumerator FadeTo(float targetAlpha, float speed)
        {
            // Smoothly transition to the target alpha
            while (!Mathf.Approximately(canvasGroup.alpha, targetAlpha))
            {
                canvasGroup.alpha = Mathf.MoveTowards(
                    canvasGroup.alpha,
                    targetAlpha,
                    speed * Time.deltaTime
                );
                yield return null;
            }
        }

        // added - overload for changing position and scale
        /*
        private System.Collections.IEnumerator FadeTo(float targetAlpha, float speed, Vector3 targetPosition, Vector3 targetScale, Vector3 offset)
        {
            while (!Mathf.Approximately(canvasGroup.alpha, targetAlpha))
            {
                canvasGroup.alpha = Mathf.MoveTowards(
                    canvasGroup.alpha,
                    targetAlpha,
                    speed * Time.deltaTime
                );
                
                gameObject.transform.localPosition = Vector3.MoveTowards(
                    gameObject.transform.localPosition,
                    targetPosition - offset,
                    speed * Time.deltaTime * 10 * 67 * targetAlpha
                );

                gameObject.transform.localScale = Vector3.MoveTowards(
                    gameObject.transform.localScale,
                    targetScale,
                    speed * Time.deltaTime * 10 * targetAlpha
                );
                
                yield return null;
            }
        }*/

        private System.Collections.IEnumerator FadeTo(float targetAlpha, float speed, Vector3 targetPosition, Vector3 targetScale, Vector3 offset)
        {
            float startingAlpha = canvasGroup.alpha;
            float duration = Mathf.Abs(targetAlpha - startingAlpha) / Mathf.Max(speed, 0.0001f);
            float elapsed = 0f;
            bool isSkills = uiElementType == uiElementTypeEnum.Skills;
            bool isFadingIn = targetAlpha > startingAlpha;

            if (isSkills && !isFadingIn)
            {
                SetSkillsChildObjectsActive(false);
            }

            Vector3 startingPosition = transform.localPosition;
            Vector3 endingPosition = targetPosition - offset;
            Vector3 startingScale = transform.localScale;

            bool isMinimap = uiElementType == uiElementTypeEnum.Minimap;
            bool animateMinimapCamera = isMinimap && minimapCamera != null && minimapCamera.orthographic;
            float startingProjectionSize = animateMinimapCamera ? minimapCamera.orthographicSize : 0f;
            float targetProjectionSize = targetAlpha > startingAlpha ? 10f : 5f;

            while (elapsed < duration)
            {
                elapsed = Mathf.Min(elapsed + Time.deltaTime, duration);
                float progress = elapsed / duration;

                canvasGroup.alpha = Mathf.Lerp(startingAlpha, targetAlpha, progress);
                transform.localPosition = Vector3.Lerp(startingPosition, endingPosition, progress);
                transform.localScale = Vector3.Lerp(startingScale, targetScale, progress);

                if (uiElementType == uiElementTypeEnum.Skills)
                    UpdateSkillsChildren();

                if (animateMinimapCamera)
                    minimapCamera.orthographicSize = Mathf.Lerp(startingProjectionSize, targetProjectionSize, progress);

                yield return null;
            }

            canvasGroup.alpha = targetAlpha;
            transform.localPosition = endingPosition;
            transform.localScale = targetScale;

            if (uiElementType == uiElementTypeEnum.Skills)
                UpdateSkillsChildren();

            if (animateMinimapCamera)
                minimapCamera.orthographicSize = targetProjectionSize;

            if (isSkills && isFadingIn)
                SetSkillsChildObjectsActive(true);
        }

        // added - function to change health bar color based on current health
        public void NotifyHealthChanged(int currentHealth)
        {
            healthChangeVisibleUntil = Time.time + healthChangeVisibleDuration;

            if (uiElementType != uiElementTypeEnum.Health)
                return;

            if (healthBarImage == null)
                healthBarImage = GetComponent<Image>();

            int clampedHealth = Mathf.Clamp(currentHealth, 1, 100);
            float red;
            float green;

            if (clampedHealth >= 50)
            {
                float t = (clampedHealth - 50f) / 50f;
                red = Mathf.Lerp(137f, 37f, t);
                green = 137f;
            }
            else
            {
                float t = (clampedHealth - 1f) / 49f;
                red = 137f;
                green = Mathf.Lerp(37f, 137f, t);
            }

            Color32 existingColor = healthBarImage.color;
            healthBarImage.color = new Color32((byte)Mathf.RoundToInt(red), (byte)Mathf.RoundToInt(green), existingColor.b, existingColor.a);
        }

        // added - function to notify that a skill was pressed, so the skills panel stays visible for a while
        public void NotifySkillPressed()
        {
            if (uiElementType != uiElementTypeEnum.Skills)
                return;

            healthChangeVisibleUntil = Time.time + healthChangeVisibleDuration;
        }

        public void NotifyMapPressed()
        {
            if (uiElementType != uiElementTypeEnum.Minimap)
                return;

            healthChangeVisibleUntil = Time.time + healthChangeVisibleDuration;
        }

        // added - function to update skills children positions and scales based on canvas group alpha
        private void UpdateSkillsChildren()
        {
            float visibleProgress = Mathf.InverseLerp(minOpacity, 1f, canvasGroup.alpha);

            foreach (SkillsChildMotion motion in skillsChildMotions)
            {
                if (motion.child == null || motion.child.parent == null)
                    continue;
               
                motion.child.anchoredPosition3D = motion.shownPosition + motion.hiddenOffset * visibleProgress;
                Vector3 parentWorldScale = motion.child.parent.lossyScale;
                motion.child.localScale = new Vector3(
                    DivideScale(motion.originalWorldScale.x, parentWorldScale.x),
                    DivideScale(motion.originalWorldScale.y, parentWorldScale.y),
                    DivideScale(motion.originalWorldScale.z, parentWorldScale.z)
                );
            }
        }

        private static float DivideScale(float value, float parentScale)
        {
            return Mathf.Abs(parentScale) > 0.0001f ? value / parentScale : value;
        }

        private void SetSkillsChildObjectsActive(bool isActive)
        {
            foreach (SkillsChildMotion motion in skillsChildMotions)
            {
                if (motion.child == null)
                    continue;

                for (int i = 0; i < motion.child.childCount; i++)
                    motion.child.GetChild(i).gameObject.SetActive(isActive);
            }
        }
    }
}
