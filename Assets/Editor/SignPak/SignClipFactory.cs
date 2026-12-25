using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SignPak.EditorTools
{
    /// <summary>
    /// Builds humanoid sign clips with as few keyframes as possible.
    /// A sign is a short list of key poses for the right arm and right hand.
    /// Everything else (body, legs, left arm) gets one constant key.
    /// Muscle values: 1 = stretched/straight, -1 = fully curled (fingers).
    /// </summary>
    public static class SignClipFactory
    {
        // Order used by every "arm" array in this tool. The first seven values are required.
        // The last two are optional, for signs that also move the shoulder; left out, they stay at 0.
        public static readonly string[] ArmMuscles =
        {
            "Right Arm Down-Up", "Right Arm Front-Back", "Right Arm Twist In-Out",
            "Right Forearm Stretch", "Right Forearm Twist In-Out",
            "Right Hand Down-Up", "Right Hand In-Out",
            "Right Shoulder Down-Up", "Right Shoulder Front-Back"
        };
        const int RequiredArmValues = 7;

        // Seconds a still sign takes: lift the hand, hold the sign, lower the hand.
        public const float Raise = 0.4f, Hold = 1.0f, Lower = 0.4f;
        // A sign that changes while it is shown: seconds for the change, and the hold after it.
        public const float Change = 0.4f, HoldAfterChange = 0.8f;

        // Order used by every "hand" array: thumb, index, middle, ring, little;
        // each finger is (base, spread, middle joint, tip joint).
        public static readonly string[] HandMuscles =
        {
            "RightHand.Thumb.1 Stretched", "RightHand.Thumb.Spread", "RightHand.Thumb.2 Stretched", "RightHand.Thumb.3 Stretched",
            "RightHand.Index.1 Stretched", "RightHand.Index.Spread", "RightHand.Index.2 Stretched", "RightHand.Index.3 Stretched",
            "RightHand.Middle.1 Stretched", "RightHand.Middle.Spread", "RightHand.Middle.2 Stretched", "RightHand.Middle.3 Stretched",
            "RightHand.Ring.1 Stretched", "RightHand.Ring.Spread", "RightHand.Ring.2 Stretched", "RightHand.Ring.3 Stretched",
            "RightHand.Little.1 Stretched", "RightHand.Little.Spread", "RightHand.Little.2 Stretched", "RightHand.Little.3 Stretched"
        };

        // Rest pose: identical to frame 0 of the English alphabet clips, so letters chain without a pop.
        public static readonly float[] RestArm = { -0.668f, 0.167f, 0.210f, 1.000f, -0.185f, 0f, 0f };
        public static readonly float[] RestHand =
        {
            -0.976f, -0.406f, 0.196f, 0.464f,
            0.653f, -0.315f, 0.760f, 0.791f,
            0.633f, -1.424f, 0.811f, 0.811f,
            0.574f, 1.162f, 0.809f, 0.809f,
            0.583f, 0.755f, 0.687f, 0.805f
        };

        // One constant key each. Muscles not listed stay at 0 (the humanoid neutral).
        static readonly (string name, float value)[] StaticCurves =
        {
            ("RootT.x", -0.009f), ("RootT.y", 0.986f), ("RootT.z", 0.008f),
            ("RootQ.x", 0f), ("RootQ.y", 0f), ("RootQ.z", 0f), ("RootQ.w", 1f),
            ("LeftFootT.x", -0.110f), ("LeftFootT.y", -0.986f), ("LeftFootT.z", -0.008f),
            ("LeftFootQ.x", -0.5f), ("LeftFootQ.y", 0.5f), ("LeftFootQ.z", -0.5f), ("LeftFootQ.w", 0.5f),
            ("RightFootT.x", 0.127f), ("RightFootT.y", -0.986f), ("RightFootT.z", -0.008f),
            ("RightFootQ.x", -0.5f), ("RightFootQ.y", 0.5f), ("RightFootQ.z", -0.5f), ("RightFootQ.w", 0.5f),
            ("Left Shoulder Down-Up", 0.105f), ("Left Arm Down-Up", -0.643f), ("Left Arm Front-Back", -0.048f),
            ("Left Arm Twist In-Out", 0.301f), ("Left Forearm Stretch", 1f),
            ("Left Upper Leg Front-Back", 0.598f), ("Left Upper Leg In-Out", 0.011f), ("Left Upper Leg Twist In-Out", -0.041f),
            ("Left Lower Leg Stretch", 1f),
            ("Right Upper Leg Front-Back", 0.598f), ("Right Upper Leg In-Out", 0.011f), ("Right Upper Leg Twist In-Out", -0.041f),
            ("Right Lower Leg Stretch", 1f),
            ("Jaw Close", 1.029f),
            ("LeftHand.Thumb.1 Stretched", -0.976f), ("LeftHand.Thumb.Spread", -0.406f), ("LeftHand.Thumb.2 Stretched", 0.196f), ("LeftHand.Thumb.3 Stretched", 0.464f),
            ("LeftHand.Index.1 Stretched", 0.653f), ("LeftHand.Index.Spread", -0.315f), ("LeftHand.Index.2 Stretched", 0.760f), ("LeftHand.Index.3 Stretched", 0.791f),
            ("LeftHand.Middle.1 Stretched", 0.633f), ("LeftHand.Middle.Spread", -1.424f), ("LeftHand.Middle.2 Stretched", 0.811f), ("LeftHand.Middle.3 Stretched", 0.811f),
            ("LeftHand.Ring.1 Stretched", 0.574f), ("LeftHand.Ring.Spread", 1.162f), ("LeftHand.Ring.2 Stretched", 0.809f), ("LeftHand.Ring.3 Stretched", 0.809f),
            ("LeftHand.Little.1 Stretched", 0.583f), ("LeftHand.Little.Spread", 0.755f), ("LeftHand.Little.2 Stretched", 0.687f), ("LeftHand.Little.3 Stretched", 0.805f)
        };

        public struct Key
        {
            public float time;
            public float[] arm;   // 7 values (9 if the shoulder moves), ArmMuscles order
            public float[] hand;  // 20 values, HandMuscles order
            public bool passThrough; // true: the hand moves through this pose without stopping
            public Key(float time, float[] arm, float[] hand, bool passThrough = false)
            {
                this.time = time; this.arm = arm; this.hand = hand; this.passThrough = passThrough;
            }
        }

        /// <summary>One sign of a set: its clip, what it stands for, and its key poses.</summary>
        public class Sign
        {
            public string name;     // clip and file name
            public string letter;   // the letter the sign stands for
            public Key[] keys;
            public float holdTime;  // a moment at which the finished sign is shown (for previews)
        }

        /// <summary>Builds a 20-value hand from five fingers of four values each.</summary>
        public static float[] Hand(float[] thumb, float[] index, float[] middle, float[] ring, float[] little)
        {
            var hand = new float[20];
            thumb.CopyTo(hand, 0); index.CopyTo(hand, 4); middle.CopyTo(hand, 8); ring.CopyTo(hand, 12); little.CopyTo(hand, 16);
            return hand;
        }

        /// <summary>The rest pose (arm hanging at the side) at the given time.</summary>
        public static Key Rest(float time) { return new Key(time, RestArm, RestHand); }

        /// <summary>A sign that is raised, held and lowered: four keys.</summary>
        public static Sign Still(string name, string letter, float[] arm, float[] hand)
        {
            return new Sign
            {
                name = name, letter = letter, holdTime = Raise + Hold * 0.5f,
                keys = new[] { Rest(0f), new Key(Raise, arm, hand), new Key(Raise + Hold, arm, hand), Rest(Raise + Hold + Lower) }
            };
        }

        /// <summary>
        /// A sign that comes up in one pose and changes into another, which is then held: five keys.
        /// whileRising: the change happens during the last part of the lift, without a stop in between.
        /// </summary>
        public static Sign Changing(string name, string letter, float[] startArm, float[] startHand,
            float[] arm, float[] hand, bool whileRising = false)
        {
            float done = Raise + Change, end = done + HoldAfterChange;
            return new Sign
            {
                name = name, letter = letter, holdTime = done + HoldAfterChange * 0.5f,
                keys = new[]
                {
                    Rest(0f), new Key(Raise, whileRising ? AlmostUp(startArm) : startArm, startHand, whileRising),
                    new Key(done, arm, hand), new Key(end, arm, hand), Rest(end + Lower)
                }
            };
        }

        // Nine tenths of the way from the rest pose to the given arm pose: a few centimetres below it.
        static float[] AlmostUp(float[] arm)
        {
            var almost = new float[arm.Length];
            for (int i = 0; i < arm.Length; i++)
                almost[i] = Mathf.Lerp(i < RestArm.Length ? RestArm[i] : 0f, arm[i], 0.9f);
            return almost;
        }

        /// <summary>Creates the clip in memory. Curves whose value never changes get a single key.</summary>
        public static AnimationClip MakeClip(string name, IList<Key> keys)
        {
            var clip = new AnimationClip { name = name, frameRate = 60f };
            foreach (var (curveName, value) in StaticCurves) SetConstant(clip, curveName, value);
            for (int m = 0; m < ArmMuscles.Length; m++)
            {
                int index = m;
                bool used = index < RequiredArmValues;
                foreach (var key in keys) used |= key.arm.Length > index;
                if (!used) continue; // no key moves the shoulder: leave the muscle out
                SetCurve(clip, ArmMuscles[m], keys, k => index < k.arm.Length ? k.arm[index] : 0f);
            }
            for (int m = 0; m < HandMuscles.Length; m++)
            {
                int index = m;
                SetCurve(clip, HandMuscles[m], keys, k => k.hand[index]);
            }
            ApplySettings(clip);
            return clip;
        }

        // Same root settings as the English alphabet clips, so both sets stand in exactly the same place.
        static void ApplySettings(AnimationClip clip)
        {
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = false;
            settings.keepOriginalOrientation = true;
            settings.keepOriginalPositionY = true;
            settings.keepOriginalPositionXZ = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        static void SetConstant(AnimationClip clip, string property, float value)
        {
            var curve = new AnimationCurve(new Keyframe(0f, value, 0f, 0f));
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), property), curve);
        }

        static void SetCurve(AnimationClip clip, string property, IList<Key> keys, System.Func<Key, float> read)
        {
            bool changes = false;
            float first = read(keys[0]);
            for (int i = 1; i < keys.Count; i++)
                if (Mathf.Abs(read(keys[i]) - first) > 0.0005f) { changes = true; break; }
            if (!changes) { SetConstant(clip, property, first); return; }

            var curve = new AnimationCurve();
            // Flat tangents: eases in and out of every pose and holds still between equal keys.
            foreach (var key in keys) curve.AddKey(new Keyframe(key.time, read(key), 0f, 0f));
            for (int i = 0; i < keys.Count; i++)
                if (keys[i].passThrough) curve.SmoothTangents(i, 0f);
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), property), curve);
        }

        public static Animator FindCharacter(string name = null)
        {
            foreach (var animator in Object.FindObjectsByType<Animator>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (animator.avatar == null || !animator.avatar.isHuman) continue;
                if (string.IsNullOrEmpty(name) || animator.name == name) return animator;
            }
            return null;
        }

        /// <summary>Saves the clip as an asset, replacing the curves of an existing clip so references survive.</summary>
        public static AnimationClip SaveClip(AnimationClip built, string assetPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(built, assetPath);
                return built;
            }
            existing.ClearCurves();
            foreach (var binding in AnimationUtility.GetCurveBindings(built))
                AnimationUtility.SetEditorCurve(existing, binding, AnimationUtility.GetEditorCurve(built, binding));
            existing.frameRate = built.frameRate;
            ApplySettings(existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(built);
            return existing;
        }

        /// <summary>Creates or refreshes the clip of every sign in a folder and returns a short report.</summary>
        public static string GenerateSet(string folder, IList<Sign> signs)
        {
            var report = new System.Text.StringBuilder();
            int totalKeys = 0;
            foreach (var sign in signs)
            {
                var clip = SaveClip(MakeClip(sign.name, sign.keys), folder + "/" + sign.name + ".anim");
                int clipKeys = 0;
                foreach (var binding in AnimationUtility.GetCurveBindings(clip))
                    clipKeys += AnimationUtility.GetEditorCurve(clip, binding).length;
                totalKeys += clipKeys;
                report.Append(sign.name).Append(' ').Append(clip.length.ToString("0.0")).Append("s ").Append(clipKeys).Append("k; ");
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return signs.Count + " clips in " + folder + ", " + totalKeys + " keys in total. " + report;
        }

        // ---------- Preview rendering ----------

        /// <summary>Renders the saved clips of a set at the moment each sign is held, as grid images named sheet-1.png, sheet-2.png...</summary>
        public static string RenderSetSheets(string folder, IList<Sign> signs, string outputFolder,
            int perSheet = 9, int columns = 3, int cellHeight = 256, string character = null)
        {
            var written = new System.Text.StringBuilder();
            for (int start = 0, sheet = 1; start < signs.Count; start += perSheet, sheet++)
            {
                var clips = new List<AnimationClip>();
                var times = new List<float>();
                for (int i = start; i < Mathf.Min(start + perSheet, signs.Count); i++)
                {
                    var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(folder + "/" + signs[i].name + ".anim");
                    if (clip == null) return "Missing clip: " + signs[i].name + ". Generate the clips first.";
                    clips.Add(clip);
                    times.Add(signs[i].holdTime);
                }
                string path = Path.Combine(outputFolder, "sheet-" + sheet + ".png").Replace('\\', '/');
                written.Append(RenderClipSheet(clips, times, path, character, cellHeight, columns)).Append(" | ");
            }
            return written.ToString();
        }

        /// <summary>Renders one image per sign of a set, named by its place in the set (01.png, 02.png...).</summary>
        public static string RenderSetEach(string folder, IList<Sign> signs, string outputFolder, int height = 384, string character = null)
        {
            var animator = FindCharacter(character);
            if (animator == null) return "No active humanoid character in the scene.";
            Directory.CreateDirectory(outputFolder);
            for (int i = 0; i < signs.Count; i++)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(folder + "/" + signs[i].name + ".anim");
                if (clip == null) return "Missing clip: " + signs[i].name + ". Generate the clips first.";
                var image = RenderClip(animator, clip, signs[i].holdTime, height);
                File.WriteAllBytes(Path.Combine(outputFolder, (i + 1).ToString("00") + ".png"), image.EncodeToPNG());
                Object.DestroyImmediate(image);
            }
            return signs.Count + " images in " + outputFolder;
        }

        /// <summary>
        /// Poses the character with the given clip at a time, renders a body view and a hand close-up
        /// side by side, and returns the image. The scene is left untouched.
        /// </summary>
        public static Texture2D RenderClip(Animator animator, AnimationClip clip, float time, int height = 512, float yaw = 0f)
        {
            int bodyWidth = height * 3 / 4, handWidth = height;
            var sheet = new Texture2D(bodyWidth + handWidth, height, TextureFormat.RGB24, false);
            // Without this the mesh is still skinned to the previous pose when rendered in the same editor frame.
            var skins = animator.GetComponentsInChildren<SkinnedMeshRenderer>();
            var skinFlags = new bool[skins.Length];
            for (int i = 0; i < skins.Length; i++)
            {
                skinFlags[i] = skins[i].forceMatrixRecalculationPerRender;
                skins[i].forceMatrixRecalculationPerRender = true;
            }
            AnimationMode.StartAnimationMode();
            try
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(animator.gameObject, clip, time);
                AnimationMode.EndSampling();

                Vector3 forward = animator.transform.forward, up = animator.transform.up;
                float scale = animator.humanScale;
                var chest = animator.GetBoneTransform(HumanBodyBones.Chest) ?? animator.GetBoneTransform(HumanBodyBones.Spine);
                var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
                var knuckle = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal) ?? hand;
                Vector3 handCentre = Vector3.Lerp(hand.position, knuckle.position, 0.9f);
                // yaw turns the close-up camera around the hand, to check which way the palm faces.
                Vector3 closeDirection = Quaternion.AngleAxis(yaw, up) * forward;

                var body = Render(chest.position + up * 0.05f * scale, forward, up, 2.1f * scale, 38f, bodyWidth, height);
                var close = Render(handCentre, closeDirection, up, 0.8f * scale, 30f, handWidth, height);
                sheet.SetPixels(0, 0, bodyWidth, height, body.GetPixels());
                sheet.SetPixels(bodyWidth, 0, handWidth, height, close.GetPixels());
                sheet.Apply();
                Object.DestroyImmediate(body);
                Object.DestroyImmediate(close);
            }
            finally
            {
                AnimationMode.StopAnimationMode();
                for (int i = 0; i < skins.Length; i++) skins[i].forceMatrixRecalculationPerRender = skinFlags[i];
            }
            return sheet;
        }

        /// <summary>
        /// Renders hand close-ups through time, one row per clip and one column per moment, as the app's camera
        /// sees them. Use it to compare a sign's movement with a video; a single picture hides the movement.
        /// </summary>
        public static string RenderStrips(IList<AnimationClip> clips, IList<float> times, string pngPath, string character = null, int cell = 128)
        {
            var animator = FindCharacter(character);
            if (animator == null || Camera.main == null) return "Needs an active humanoid character and a main camera.";
            var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            var knuckle = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
            var skins = animator.GetComponentsInChildren<SkinnedMeshRenderer>();
            var recalculate = new bool[skins.Length];
            var offscreen = new bool[skins.Length];
            for (int i = 0; i < skins.Length; i++)
            {
                recalculate[i] = skins[i].forceMatrixRecalculationPerRender;
                offscreen[i] = skins[i].updateWhenOffscreen;
                skins[i].forceMatrixRecalculationPerRender = true;
                skins[i].updateWhenOffscreen = true; // otherwise a low hand can be left out of the picture
            }
            var sheet = new Texture2D(cell * times.Count, cell * clips.Count, TextureFormat.RGB24, false);
            AnimationMode.StartAnimationMode();
            try
            {
                for (int row = 0; row < clips.Count; row++)
                    for (int column = 0; column < times.Count; column++)
                    {
                        AnimationMode.BeginSampling();
                        AnimationMode.SampleAnimationClip(animator.gameObject, clips[row], times[column]);
                        AnimationMode.EndSampling();
                        Vector3 centre = Vector3.LerpUnclamped(hand.position, knuckle.position, 1.2f);
                        Vector3 toCamera = (Camera.main.transform.position - centre).normalized;
                        var image = Render(centre, toCamera, animator.transform.up, 0.75f, 24f, cell, cell);
                        sheet.SetPixels(column * cell, (clips.Count - 1 - row) * cell, cell, cell, image.GetPixels());
                        Object.DestroyImmediate(image);
                    }
                sheet.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
                File.WriteAllBytes(pngPath, sheet.EncodeToPNG());
            }
            finally
            {
                AnimationMode.StopAnimationMode();
                Object.DestroyImmediate(sheet);
                for (int i = 0; i < skins.Length; i++)
                {
                    skins[i].forceMatrixRecalculationPerRender = recalculate[i];
                    skins[i].updateWhenOffscreen = offscreen[i];
                }
            }
            return pngPath;
        }

        static Texture2D Render(Vector3 target, Vector3 forward, Vector3 up, float distance, float fov, int width, int height)
        {
            var go = new GameObject("SignPreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = go.AddComponent<Camera>();
            camera.transform.position = target + forward * distance;
            camera.transform.rotation = Quaternion.LookRotation(-forward, up);
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.02f;
            camera.farClipPlane = 50f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.57f, 0.60f);
            var rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            camera.targetTexture = rt;
            camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            RenderTexture.active = previous;
            camera.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(go);
            return tex;
        }

        /// <summary>
        /// Renders several poses into one grid image (row by row, in the order given).
        /// Each cell is a body view plus a hand close-up.
        /// </summary>
        public static string PreviewSheet(float[][] arms, float[][] hands, string pngPath, string character = null,
            int cellHeight = 256, int columns = 3, float yaw = 0f)
        {
            var clips = new List<AnimationClip>();
            var times = new List<float>();
            for (int i = 0; i < arms.Length; i++)
            {
                clips.Add(MakeClip("preview", new[] { new Key(0f, arms[i], hands[i]) }));
                times.Add(0f);
            }
            string result = RenderClipSheet(clips, times, pngPath, character, cellHeight, columns, yaw);
            foreach (var clip in clips) Object.DestroyImmediate(clip);
            return result;
        }

        /// <summary>Renders clips, each at its own time, into one grid image (row by row, in the order given).</summary>
        public static string RenderClipSheet(IList<AnimationClip> clips, IList<float> times, string pngPath,
            string character = null, int cellHeight = 256, int columns = 3, float yaw = 0f)
        {
            var animator = FindCharacter(character);
            if (animator == null) return "No active humanoid character in the scene.";
            int count = clips.Count;
            int cellWidth = cellHeight * 3 / 4 + cellHeight;
            int rows = (count + columns - 1) / columns;
            var sheet = new Texture2D(cellWidth * columns, cellHeight * rows, TextureFormat.RGB24, false);
            sheet.SetPixels(new Color[sheet.width * sheet.height]);
            for (int i = 0; i < count; i++)
            {
                var cell = RenderClip(animator, clips[i], times[i], cellHeight, yaw);
                int x = (i % columns) * cellWidth;
                int y = (rows - 1 - i / columns) * cellHeight;
                sheet.SetPixels(x, y, cellWidth, cellHeight, cell.GetPixels());
                Object.DestroyImmediate(cell);
            }
            sheet.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
            File.WriteAllBytes(pngPath, sheet.EncodeToPNG());
            Object.DestroyImmediate(sheet);
            return pngPath;
        }

        /// <summary>Quick look at a single pose: writes a PNG and returns its path.</summary>
        public static string PreviewPose(float[] arm, float[] hand, string pngPath, string character = null, int height = 512)
        {
            var animator = FindCharacter(character);
            if (animator == null) return "No active humanoid character in the scene.";
            var clip = MakeClip("preview", new[] { new Key(0f, arm, hand) });
            var tex = RenderClip(animator, clip, 0f, height);
            Directory.CreateDirectory(Path.GetDirectoryName(pngPath));
            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(clip);
            return pngPath;
        }
    }
}
