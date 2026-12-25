using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static SignPak.EditorTools.SignClipFactory;

namespace SignPak.EditorTools
{
    /// <summary>
    /// The 26 English alphabet signs, as shown in the PSL dictionary (psl.org.pk/dictionary/101-english-alphabet).
    /// Each sign is an arm position plus a handshape. To change a sign, edit its row in Signs
    /// and run SignPak > Generate English Alphabet Clips again.
    /// </summary>
    public static class EnglishAlphabetClips
    {
        public const string Folder = "Assets/Animations/English Alphabets";

        // Drawn letters (J, Z): seconds per stroke, and how long the last pose is held.
        const float Stroke = 0.35f, EndHold = 0.4f;

        // ---------- Arm positions (order: SignClipFactory.ArmMuscles; values 8 and 9 move the shoulder) ----------
        static readonly float[] Up = { -0.281f, 0.075f, 0.725f, -0.636f, -0.272f, 0f, 0f };                                // by the shoulder, palm to viewer
        static readonly float[] UpSideOn = UpTurned(0.71f);                                                                // side-on to the viewer: shows the C
        static readonly float[] UpEdgeOn = { -0.281f, 0.075f, 0.725f, -0.636f, 0.55f, 0f, 0f };                            // same as Up, forearm turned: shows the edge of the hand (X)
        static readonly float[] Across = { -0.043f, 0.22f, 0.112f, -0.406f, 1f, -0.836f, 0.882f, 0.442f, 0.162f };         // hand points sideways at the chest
        static readonly float[] AcrossHigh = { 0.096f, 0.187f, 0.118f, -0.376f, 0.983f, -0.981f, 0.74f, 0.112f, -0.337f }; // same, at the collar
        static readonly float[] HangDown = { 0.15f, 0.3f, -0.1f, -0.7f, -0.6f, -0.9f, 0f };                                // elbow out, hand hangs down in front of the chest
        static readonly float[] HangForward = { 0.15f, 0.3f, -0.1f, -0.7f, -0.56f, -0.74f, 0.2f };                         // same, fingers tipped a little toward the viewer (P)

        // The J: the little finger scoops down in front, then ends with the back of the hand to the viewer.
        static readonly float[] JScoop = { 0.1f, 0.26f, 0.17f, -0.55f, 0.2f, -0.54f, 0.07f };
        static readonly float[] JEnd = { -0.23f, 0.3f, 0.09f, -0.72f, 0.93f, -0.53f, -0.91f };

        // The four corners of the Z, in the order the index finger visits them. As in the PSL video it is
        // written from the signer's side (starts by the face, moves outward), so the viewer sees it mirrored.
        static readonly float[] Z1 = { -0.05f, 0.05f, 0.48f, -0.65f, -0.68f, -0.07f, 0.25f }; // top, by the face
        static readonly float[] Z2 = { -0.16f, 0.09f, 0.6f, -0.42f, -0.4f, 0.21f, 0.44f };    // top, outside
        static readonly float[] Z3 = { -0.26f, 0.33f, 0.24f, -0.62f, -0.57f, 0.4f, 0.06f };   // bottom, by the shoulder
        static readonly float[] Z4 = { -0.15f, 0.32f, 0.38f, -0.28f, -0.46f, 0.57f, 0.09f };  // bottom, outside

        // ---------- Fingers: { base joint, spread, middle joint, tip joint }; 1 straight, -1 curled ----------
        static readonly float[] Straight = { 0.8f, -1f, 0.8f, 0.8f };
        static readonly float[] IndexClosed = { 0.8f, -1.55f, 0.8f, 0.8f }; // straight index touching a straight middle finger (B, H, U)
        static readonly float[] CurledIndex = { -1f, -1f, -1f, -0.08f };  // the four fingers of a fist;
        static readonly float[] CurledMiddle = { -1f, -1f, -1f, 0.39f };  // only the fingertip differs
        static readonly float[] CurledRing = { -1f, -1f, -1f, 0.33f };
        static readonly float[] CurledLittle = { -1f, -1f, -1f, 0.1f };
        static readonly float[] Arched = { -0.49f, -1f, 0.36f, 0.17f };   // C
        static readonly float[] Rounded = { -0.16f, -1f, -0.64f, 0.08f }; // O
        static readonly float[] HalfRounded = { -0.08f, -1f, -0.57f, 0.12f }; // O before it closes
        static readonly float[] HalfCurled = { -0.35f, -1f, -0.9f, -0.3f }; // S before it closes
        static readonly float[] OnThumb = { -0.32f, -1f, -1.22f, -0.75f }; // bent, tips resting in a row on the thumb (E)
        static readonly float[] Flat = { -1f, -1f, 0.5f, 0.25f };         // bent at the knuckle only, pointing out of the palm (D)
        static readonly float[] IndexUp = { 0.8f, -1.7f, 0.8f, 0.8f };    // the fingers of M and N come up straight and closed...
        static readonly float[] RingUp = { 0.8f, -1.36f, 0.8f, 0.8f };
        static readonly float[] IndexDraped = { -0.6f, -1.7f, -0.9f, 0.5f }; // ...then fold over the thumb, nails to the viewer
        static readonly float[] MiddleDraped = { -0.6f, -1f, -0.9f, 0.5f };
        static readonly float[] RingDraped = { -0.6f, -1.36f, -0.9f, 0.5f };
        static readonly float[] Fist = { -1.6f, -1f, -1.2f, -0.6f };      // square fist, for a hand seen edge-on (X)
        static readonly float[] Tucked = { -1.15f, -1f, -1.1f, -0.6f };   // curled tight under the others, nail hidden (M, N)

        // ---------- Thumbs ----------
        static readonly float[] ThumbAlongside = { -0.846f, -0.097f, -0.827f, 0.58f }; // resting against the side of a fist
        static readonly float[] ThumbOnPalm = { -0.85f, -0.7f, -0.8f, -0.5f };
        static readonly float[] ThumbOverFist = { -1f, -1f, -0.8f, -0.7f };
        static readonly float[] ThumbOut = { 0.5f, 0.35f, 0.7f, 0.7f };
        static readonly float[] ThumbM = { -2.2f, -0.7f, -1.5f, 0f };        // across the palm, holding the little finger
        static readonly float[] ThumbN = { -1.25f, -1.1f, -1.45f, -0.85f };  // across the palm, holding ring and little finger
        static readonly float[] ThumbT = { -1.88f, 1.1f, -0.87f, 0.99f };    // under the hooked index

        static readonly float[] HookedIndex = Hand(ThumbAlongside, new[] { 0.5f, -1f, -0.7f, 0.3f }, Fist, Fist, Fist); // X

        // By the shoulder with the palm turned toward the middle of the body.
        // turn 0.71 puts the hand side-on to the viewer; a smaller turn shows more of the palm.
        static float[] UpTurned(float turn)
        {
            return new[] { -0.135f, 0.22f, 0.588f, -0.653f, turn, 0.384f, -0.568f, -0.164f, 0.455f };
        }

        static Sign Letter(string letter, float[] arm, float[] hand)
        {
            return Still(letter, letter, arm, hand);
        }

        // A letter that comes up as one handshape and folds, closes or turns into another.
        static Sign Letter(string letter, float[] startArm, float[] startHand, float[] arm, float[] hand, bool whileRising = false)
        {
            return Changing(letter, letter, startArm, startHand, arm, hand, whileRising);
        }

        // A letter drawn in the air: the hand goes from point to point, then holds the last one.
        // smooth: the hand sweeps through the middle points (J); otherwise it stops at every corner (Z).
        static Sign Drawn(string letter, float[] hand, bool smooth, params float[][] points)
        {
            var keys = new List<Key> { Rest(0f) };
            int last = points.Length - 1;
            for (int i = 0; i <= last; i++)
                keys.Add(new Key(Raise + i * Stroke, points[i], hand, smooth && i > 0 && i < last));
            float end = Raise + last * Stroke + EndHold;
            keys.Add(new Key(end, points[last], hand));
            keys.Add(Rest(end + Lower));
            return new Sign { name = letter, letter = letter, keys = keys.ToArray(), holdTime = end - EndHold * 0.5f };
        }

        public static List<Sign> Signs()
        {
            return new List<Sign>
            {
                Letter("A", Up, Hand(ThumbAlongside, new[] { -0.988f, -1.817f, -1f, -0.08f }, CurledMiddle, CurledRing, CurledLittle)),
                Letter("B", Up, Hand(new[] { -0.85f, -0.75f, -0.8f, -0.65f }, IndexClosed, Straight,
                    new[] { 0.8f, -1.36f, 0.8f, 0.8f }, new[] { 0.8f, -1.16f, 0.8f, 0.8f })),
                Letter("C", UpSideOn, Hand(new[] { 1f, -2.2f, -0.63f, 1f }, Arched, Arched, Arched, Arched)),
                Letter("D", UpTurned(0.45f), Hand(new[] { -1.6f, -2.2f, -0.2f, -0.25f }, Straight, Flat, Flat, Flat)),
                Letter("E", Up, Hand(new[] { -0.68f, -0.36f, -1.31f, -0.78f }, new[] { -0.32f, -1.5f, -1.22f, -0.75f }, OnThumb, OnThumb, OnThumb)),
                Letter("F", Up, Hand(new[] { -1f, -0.883f, -0.789f, 0.188f }, new[] { -0.4f, -1f, -0.7f, -0.15f },
                    new[] { 0.8f, -1.87f, 0.8f, 0.8f }, new[] { 0.8f, -0.48f, 0.8f, 0.8f }, new[] { 0.8f, -0.91f, 0.8f, 0.8f })),
                Letter("G", Across, Hand(new[] { -2.2f, -0.61f, 0.17f, 1.2f }, Straight, CurledMiddle, CurledRing, CurledLittle)),
                Letter("H", AcrossHigh, Hand(ThumbOnPalm, IndexClosed, Straight, CurledRing, CurledLittle)),
                Letter("I", Up, Hand(ThumbOnPalm, CurledIndex, CurledMiddle, CurledRing, Straight)),
                Drawn("J", Hand(ThumbOnPalm, CurledIndex, CurledMiddle, CurledRing, new[] { 0.8f, 0.97f, 0.8f, 0.8f }), true, Up, JScoop, JEnd),
                Letter("K", Up, Hand(new[] { -1.74f, 1.27f, -0.43f, 0.65f }, new[] { 0.8f, -0.14f, 0.8f, 0.8f },
                    new[] { -0.01f, 2.93f, 0.8f, 0.8f }, CurledRing, CurledLittle)),
                Letter("L", Up, Hand(ThumbOut, Straight, CurledMiddle, CurledRing, CurledLittle)),
                // Three straight fingers (M) or two (N) fold down over the thumb.
                Letter("M", Up, Hand(ThumbM, IndexUp, Straight, RingUp, Tucked),
                    Up, Hand(ThumbM, IndexDraped, MiddleDraped, RingDraped, Tucked)),
                Letter("N", Up, Hand(ThumbN, IndexUp, Straight, Tucked, Tucked),
                    Up, Hand(ThumbN, IndexDraped, MiddleDraped, Tucked, Tucked)),
                // The open curve closes until the index meets the thumb.
                Letter("O", UpTurned(0.1f), Hand(new[] { -0.35f, -0.72f, -0.44f, -0.27f }, HalfRounded, HalfRounded, HalfRounded, HalfRounded),
                    UpTurned(0.1f), Hand(new[] { -0.62f, -0.87f, -0.49f, -0.37f }, new[] { -0.16f, -1.3f, -0.64f, 0.08f }, Rounded, Rounded, Rounded), true),
                Letter("P", HangForward, Hand(new[] { -2.2f, 1.2f, -0.32f, 0.72f }, new[] { 0.85f, -1.5f, 0.8f, 0.8f },
                    new[] { 0.29f, 2.71f, 0.8f, 0.8f }, CurledRing, CurledLittle)),
                Letter("Q", HangDown, Hand(new[] { -1.24f, 0.35f, 0.56f, 0.79f }, Straight, CurledMiddle, CurledRing, CurledLittle)),
                Letter("R", Up, Hand(ThumbOnPalm, new[] { 0.61f, -1.81f, 0.8f, 0.8f }, new[] { 0.83f, 0.78f, 0.8f, 0.8f }, CurledRing, CurledLittle)),
                // The half-open hand closes into a fist and the thumb slides up across the index.
                Letter("S", Up, Hand(new[] { -0.6f, 0.1f, -0.4f, 0.3f }, HalfCurled, HalfCurled, HalfCurled, HalfCurled),
                    Up, Hand(new[] { -2.01f, -0.89f, 0.41f, -0.88f }, CurledIndex, CurledMiddle, CurledRing, CurledLittle), true),
                // The straight index bends down over the thumb.
                Letter("T", Up, Hand(ThumbT, new[] { 0.8f, -0.61f, 0.8f, 0.8f }, CurledMiddle, CurledRing, CurledLittle),
                    Up, Hand(ThumbT, new[] { -0.99f, -0.61f, -0.89f, -0.79f }, CurledMiddle, CurledRing, CurledLittle)),
                Letter("U", Up, Hand(ThumbOverFist, IndexClosed, Straight, CurledRing, CurledLittle)),
                Letter("V", Up, Hand(ThumbOverFist, new[] { 0.8f, 0.9f, 0.8f, 0.8f }, new[] { 0.8f, 0f, 0.8f, 0.8f }, CurledRing, CurledLittle)),
                Letter("W", Up, Hand(new[] { -1f, -1f, -1f, -1f }, new[] { 0.8f, 0.5f, 0.8f, 0.8f }, new[] { 0.8f, 0.1f, 0.8f, 0.8f },
                    new[] { 0.8f, 0.5f, 0.8f, 0.8f }, new[] { -0.8f, -1f, -0.9f, 0.1f })),
                // The hooked index comes up palm forward, then the forearm turns to show it edge-on.
                Letter("X", Up, HookedIndex, UpEdgeOn, HookedIndex),
                Letter("Y", Up, Hand(ThumbOut, CurledIndex, CurledMiddle, CurledRing, new[] { 0.8f, 0.7f, 0.8f, 0.8f })),
                Drawn("Z", Hand(ThumbOverFist, new[] { 0f, -1f, 0.8f, 0.8f }, CurledMiddle, CurledRing, CurledLittle), false, Z1, Z2, Z3, Z4)
            };
        }

        [MenuItem("SignPak/Generate English Alphabet Clips")]
        public static void GenerateFromMenu()
        {
            Debug.Log(Generate());
        }

        /// <summary>Creates or refreshes every clip in Folder and returns a short report.</summary>
        public static string Generate()
        {
            return GenerateSet(Folder, Signs());
        }

        /// <summary>Renders the saved clips at the moment each sign is held, as grid images named sheet-1.png, sheet-2.png...</summary>
        public static string RenderSheets(string outputFolder, int perSheet = 9, int columns = 3, int cellHeight = 256, string character = null)
        {
            return RenderSetSheets(Folder, Signs(), outputFolder, perSheet, columns, cellHeight, character);
        }

        /// <summary>Renders one image per letter, named by its place in the alphabet (01.png ... 26.png).</summary>
        public static string RenderEach(string outputFolder, int height = 384, string character = null)
        {
            return RenderSetEach(Folder, Signs(), outputFolder, height, character);
        }
    }
}
