using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static SignPak.EditorTools.SignClipFactory;

namespace SignPak.EditorTools
{
    /// <summary>
    /// The 40 Urdu alphabet signs, read from the PSL dictionary (psl.org.pk/dictionary/8-alphabet-urdu).
    /// Each sign is an arm position plus a handshape. To change a sign, edit its row in Signs
    /// and run SignPak > Generate Urdu Alphabet Clips again.
    /// </summary>
    public static class UrduAlphabetClips
    {
        public const string Folder = "Assets/Animations/Urdu Alphabets";

        // ---------- Arm positions (order: SignClipFactory.ArmMuscles; values 8 and 9 move the shoulder) ----------
        static readonly float[] Up = { -0.28f, 0.07f, 0.72f, -0.64f, -0.27f, 0f, 0f };               // by the shoulder, palm to viewer
        static readonly float[] UpInward = { -0.39f, -0.06f, 0.21f, -0.54f, -1f, 0.31f, 0.81f };     // same, moved in front of the shoulder (Alif Madda)
        static readonly float[] ChestHigh = { -0.42f, 0.2f, 0.6f, -0.5f, -0.27f, 0f, 0f };           // a little lower than Up
        static readonly float[] Across = { -0.05f, 0.2f, 0.12f, -0.6f, 0.98f, -0.98f, 0.74f };       // hand points sideways at the collar, back of hand to viewer
        static readonly float[] AcrossHigh = { 0.096f, 0.187f, 0.118f, -0.376f, 0.983f, -0.981f, 0.74f, 0.112f, -0.337f }; // same, elbow further out
        static readonly float[] AcrossChest = { -0.04f, 0.22f, 0.11f, -0.41f, 1f, -0.84f, 0.88f };   // same, at the chest
        static readonly float[] Diagonal = { -0.1f, 0.2f, 0.4f, -0.75f, 0.98f, -0.5f, 0.4f };        // fingers point up toward the face
        static readonly float[] HangForward = { 0.15f, 0.3f, -0.1f, -0.8f, -0.36f, -0.74f, 0.39f };  // elbow out, hand hangs and tips toward the viewer (Pay)
        static readonly float[] HangByHip = { -0.02f, 0.31f, -0.05f, -0.31f, -0.62f, -0.86f, -0.16f }; // forearm forward, hand hangs beside the body (Qaaf)
        static readonly float[] BellyPalmUp = { -0.51f, 0.24f, -0.27f, -0.39f, 0.9f, 0.07f, 1f };    // forearm across the belly, palm up
        static readonly float[] BellyLow = { -0.61f, 0.17f, -0.28f, -0.2f, 0.9f, 0.07f, 1f };        // same, lower
        static readonly float[] ChestPalmDown = { -0.25f, 0.16f, -0.27f, -0.45f, -0.39f, 0.35f, -0.49f }; // forearm across the lower chest, palm down

        // Jeem: the little finger scoops down in front, then ends with the back of the hand to the viewer.
        static readonly float[] JeemScoop = { 0.1f, 0.26f, 0.17f, -0.55f, 0.2f, -0.54f, 0.07f };
        static readonly float[] JeemEnd = { -0.23f, 0.3f, 0.09f, -0.72f, 0.93f, -0.53f, -0.91f };

        // Choti Hay: two fingers draw a small loop, from up to down to the side and up again.
        static readonly float[] LoopUp = { 0.03f, 0.12f, -0.01f, -0.54f, -0.76f, 0.56f, 0.97f };
        static readonly float[] LoopDown = { -0.06f, 0.12f, -0.01f, -0.46f, -0.76f, -0.77f, 0.39f };
        static readonly float[] LoopSide = { -0.02f, 0.12f, -0.01f, -0.52f, 0.14f, -0.5f, 0.26f };

        // Up with the palm turned toward the middle of the body: 0 is almost facing the viewer, 0.75 is side-on.
        static float[] UpTurned(float turn)
        {
            return new[] { -0.28f, 0.07f, 0.72f, -0.64f, turn, 0f, 0f };
        }

        // Same, with the wrist tilted: shows the opening of a C or an O.
        static float[] UpTilted(float turn)
        {
            return new[] { -0.135f, 0.22f, 0.588f, -0.653f, turn, 0.384f, -0.568f, -0.164f, 0.455f };
        }

        // ---------- Fingers: { base joint, spread, middle joint, tip joint }; 1 straight, -1 curled ----------
        static readonly float[] Straight = { 0.8f, -1f, 0.8f, 0.8f };
        static readonly float[] IndexClosed = { 0.8f, -1.55f, 0.8f, 0.8f };  // straight index touching a straight middle finger
        static readonly float[] RingClosed = { 0.8f, -1.36f, 0.8f, 0.8f };
        static readonly float[] Curled = { -1f, -1f, -1f, 0.3f };
        static readonly float[] Arched = { -0.49f, -1f, 0.36f, 0.17f };      // C
        static readonly float[] Rounded = { -0.3f, -1f, -0.55f, -0.3f };     // O
        static readonly float[] Ring = { -0.44f, -1f, -0.28f, -0.1f };       // curves round to the thumb tip (Daal, Ddaal, Zaal)
        static readonly float[] Flat = { -1.06f, -1f, 0.63f, 0.56f };        // bent at the knuckle only, tip on the thumb (Toay)
        static readonly float[] OnThumb = { -0.32f, -1f, -1.22f, -0.75f };   // bent, tips in a row above the thumb (Choti Yay)
        static readonly float[] IndexUp = { 0.8f, -1.7f, 0.8f, 0.8f };       // the fingers of Meem and Noon come up straight and closed...
        static readonly float[] IndexDraped = { -0.6f, -1.7f, -0.9f, 0.5f }; // ...then fold over the thumb, nails to the viewer
        static readonly float[] MiddleDraped = { -0.6f, -1f, -0.9f, 0.5f };
        static readonly float[] RingDraped = { -0.6f, -1.36f, -0.9f, 0.5f };
        static readonly float[] Tucked = { -1.15f, -1f, -1.1f, -0.6f };      // curled tight, nail hidden (Meem, Noon)
        static readonly float[] SpreadOut = { 0.8f, 0.7f, 0.8f, 0.8f };

        // ---------- Thumbs ----------
        static readonly float[] ThumbAlongside = { -0.85f, -0.1f, -0.83f, 0.58f };  // resting against the index
        static readonly float[] ThumbOnPalm = { -0.85f, -0.7f, -0.8f, -0.5f };
        static readonly float[] ThumbOverFist = { -1f, -1f, -0.8f, -0.7f };
        static readonly float[] ThumbOverRing = { -2.4f, -0.52f, -1.06f, 0.95f };   // holds the ring and little finger down
        static readonly float[] ThumbOut = { 0.5f, 0.35f, 0.7f, 0.7f };
        static readonly float[] ThumbMeem = { -2.2f, -0.7f, -1.5f, 0f };            // across the palm, holding the little finger
        static readonly float[] ThumbNoon = { -1.25f, -1.1f, -1.45f, -0.85f };      // across the palm, holding ring and little finger
        static readonly float[] ThumbTtay = { -2.6f, 0.53f, -0.35f, 1.2f };         // tip pokes up between index and middle finger
        static readonly float[] ThumbToRing = { -1.63f, -2.36f, -1.03f, 0.92f };    // meets the curved fingers (Daal, Ddaal, Zaal)
        static readonly float[] ThumbOpen = { -2.39f, -1.3f, 1.2f, -0.35f };        // the upper arm of the Aain
        static readonly float[] AainIndex = { 0.69f, -1f, 0.16f, 0.57f };           // the lower arm of the Aain

        // ---------- Handshapes ----------
        static readonly float[] FistThumbUp = Hand(ThumbAlongside, new[] { -0.99f, -1.82f, -1f, -0.08f }, Curled, Curled, Curled);
        static readonly float[] FistThumbOut = Hand(ThumbOut, Curled, Curled, Curled, Curled);
        static readonly float[] FistThumbAcross = Hand(new[] { -2.93f, -2.09f, -0.07f, -0.11f }, Curled, Curled, Curled, Curled);
        static readonly float[] FlatClosed = Hand(new[] { -0.85f, -0.75f, -0.8f, -0.65f }, IndexClosed, Straight, RingClosed,
            new[] { 0.8f, -1.16f, 0.8f, 0.8f });
        static readonly float[] FlatFromBack = Hand(new[] { -0.85f, -0.75f, -0.8f, -0.65f }, new[] { 0.8f, -1.7f, 0.8f, 0.8f },
            new[] { 0.8f, -1.25f, 0.8f, 0.8f }, RingClosed, new[] { 0.55f, -1.45f, 0.5f, 0.8f });
        static readonly float[] IndexOnly = Hand(ThumbOverFist, Straight, Curled, Curled, Curled);
        static readonly float[] LShape = Hand(ThumbOut, Straight, Curled, Curled, Curled);
        static readonly float[] CShape = Hand(new[] { 2f, -2.9f, -0.85f, 1.1f }, Arched, Arched, Arched, Arched);
        static readonly float[] HalfRounded = { -0.08f, -1f, -0.57f, 0.12f };
        static readonly float[] OpenOShape = Hand(new[] { -0.35f, -0.72f, -0.44f, -0.27f }, HalfRounded, HalfRounded, HalfRounded, HalfRounded);
        static readonly float[] OShape = Hand(new[] { -1f, -0.762f, -0.8f, 0.138f }, Rounded, Rounded, Rounded, Rounded);
        static readonly float[] DShape = Hand(ThumbToRing, new[] { 0.7f, -1f, 0.8f, 0.8f }, Ring, Ring, Ring);
        static readonly float[] DHooked = Hand(ThumbToRing, new[] { 0.35f, -1f, -0.07f, -0.22f }, Ring, Ring, Ring);
        static readonly float[] TwoFingers = Hand(ThumbOnPalm, IndexClosed, Straight, Curled, Curled);
        static readonly float[] TwoFingersHeld = Hand(ThumbOverRing, IndexClosed, Straight, Curled, Curled);
        static readonly float[] TwoFingersThumb = Hand(new[] { 0.3f, 0.35f, 0.7f, 0.7f }, IndexClosed, Straight, Curled, Curled);
        static readonly float[] LittleOut = Hand(ThumbOnPalm, Curled, Curled, Curled, new[] { 0.8f, 0.97f, 0.8f, 0.8f });
        static readonly float[] NoonUp = Hand(ThumbNoon, IndexUp, Straight, Tucked, Tucked);
        static readonly float[] NoonFolded = Hand(ThumbNoon, IndexDraped, MiddleDraped, Tucked, Tucked);

        // Tay and Sheen: index and middle hooked toward the viewer. Tay hides the thumb under them, Sheen touches them with it.
        static readonly float[] HookedOverThumb = Hand(new[] { -2.6f, -0.46f, -0.56f, 0.62f }, new[] { 0.03f, -1.8f, -0.31f, 0.51f },
            new[] { 0.03f, -0.4f, -0.31f, 0.51f }, Curled, Curled);
        static readonly float[] HookedAboveThumb = Hand(new[] { -2f, -1.15f, -0.5f, 0.9f }, new[] { 0.1f, -1.8f, -0.3f, 0.1f },
            new[] { 0.1f, -0.4f, -0.3f, 0.1f }, Curled, Curled);
        static readonly float[] HookedOnThumb = Hand(new[] { -2.6f, -1.15f, -0.28f, 1f }, new[] { -0.18f, -1.8f, -0.3f, 0.1f },
            new[] { -0.18f, -0.4f, -0.3f, 0.1f }, Curled, Curled);

        // Do Chashmi Hay: four closed fingers above the thumb, all bent by the same amount.
        static float[] Beak(float[] thumb, float knuckle, float middleJoint, float tip)
        {
            return Hand(thumb, new[] { knuckle, -1.4f, middleJoint, tip }, new[] { knuckle, -1f, middleJoint, tip },
                new[] { knuckle, -1.3f, middleJoint, tip }, new[] { knuckle, -1.3f, middleJoint, tip });
        }

        // Rray is Ray's crossed fingers, turned side-on.
        static readonly float[] CrossedHeld = Hand(ThumbOverRing, new[] { 0.61f, -1.81f, 0.8f, 0.8f }, new[] { 0.83f, 0.78f, 0.8f, 0.8f },
            new[] { -0.37f, -1f, -0.78f, -0.9f }, new[] { -0.44f, -1.37f, -1.16f, 0.27f });
        static readonly float[] CrossedOpen = Hand(new[] { -1.89f, -2.4f, -0.72f, 0.72f }, new[] { 0.07f, -1.91f, 0.8f, 0.8f },
            new[] { 0.57f, 0.79f, 0.8f, 0.8f }, new[] { -0.76f, -1f, 0.37f, -0.36f }, new[] { -1.19f, -1f, 0.7f, 0.8f });

        // Zuad and Zoay: index and little finger up. Zuad's thumb lies over the other two, Zoay's touches their tips.
        static readonly float[] HornsHeld = Hand(new[] { -2.3f, -2.9f, 0.07f, -0.94f }, new[] { 0.8f, -0.9f, 0.8f, 0.8f }, Curled, Curled,
            new[] { 0.8f, -0.6f, 0.8f, 0.8f });
        static readonly float[] HornsPinched = Hand(new[] { -2.34f, -1.66f, -0.7f, 0.08f }, new[] { 0.8f, -0.9f, 0.8f, 0.8f },
            new[] { 0f, -1.59f, -0.73f, -0.9f }, new[] { 0f, -0.74f, -0.73f, -0.9f }, new[] { 0.8f, -0.6f, 0.8f, 0.8f });

        public static List<Sign> Signs()
        {
            return new List<Sign>
            {
                // Alif's hand, moved in from the side to the front of the shoulder.
                new Sign { name = "Alif Madda", letter = "آ", holdTime = 1.2f, keys = new[]
                {
                    Rest(0f), new Key(0.4f, Up, FistThumbUp), new Key(0.9f, UpInward, FistThumbUp),
                    new Key(1.5f, UpInward, FistThumbUp), Rest(1.9f)
                } },
                Still("Alif", "ا", Up, FistThumbUp),
                Still("Bay", "ب", Up, FlatClosed),
                Still("Pay", "پ", HangForward, Hand(new[] { -2.4f, 1.33f, 0.3f, 0.48f }, new[] { 0.87f, -1.73f, 0.8f, 0.8f },
                    new[] { 0.05f, 1.47f, 0.8f, 0.8f }, Curled, Curled)),
                Still("Tay", "ت", Up, HookedOverThumb),
                // The straight index bends down beside the thumb.
                Changing("Ttay", "ٹ", UpTurned(0f), Hand(ThumbTtay, new[] { 0.8f, -0.3f, 0.8f, 0.8f }, Curled, Curled, Curled),
                    UpTurned(0f), Hand(ThumbTtay, new[] { -1.01f, -0.3f, -0.73f, -0.79f }, Curled, Curled, Curled)),
                Still("Say", "ث", UpTilted(0.71f), CShape),
                new Sign { name = "Jeem", letter = "ج", holdTime = 1.4f, keys = new[]
                {
                    Rest(0f), new Key(0.4f, Up, LittleOut), new Key(0.75f, JeemScoop, LittleOut, true),
                    new Key(1.1f, JeemEnd, LittleOut), new Key(1.7f, JeemEnd, LittleOut), Rest(2.1f)
                } },
                Still("Chay", "چ", Diagonal, FlatFromBack),
                Still("Hay", "ح", AcrossHigh, TwoFingers),
                Still("Khay", "خ", AcrossHigh, TwoFingersThumb),
                Still("Daal", "د", UpTurned(0.2f), DHooked),
                Still("Ddaal", "ڈ", UpTurned(0.35f), DShape),
                Still("Zaal", "ذ", UpTurned(0.5f), DHooked),
                Still("Ray", "ر", Up, CrossedHeld),
                // Starts like Ray, then the palm turns inward.
                new Sign { name = "Rray", letter = "ڑ", holdTime = 1.1f, keys = new[]
                {
                    Rest(0f), new Key(0.4f, Up, CrossedOpen), new Key(0.8f, UpTurned(0.75f), CrossedOpen),
                    new Key(1.4f, UpTurned(0.75f), CrossedOpen), Rest(1.8f)
                } },
                Still("Zay", "ز", Diagonal, IndexOnly),
                Still("Zzay", "ژ", Up, Hand(new[] { 0.57f, 0.95f, 0.1f, 0.14f }, IndexClosed, Straight, Curled, Curled)),
                // The thumb slides up from the palm across the fist.
                Changing("Seen", "س", Up, Hand(new[] { -2.6f, -1.4f, -1.2f, -0.2f }, Curled, Curled, Curled, Curled), Up, FistThumbAcross, true),
                // The hooked fingers close onto the thumb.
                Changing("Sheen", "ش", Up, HookedAboveThumb, Up, HookedOnThumb, true),
                Still("Suad", "ص", Up, FistThumbOut),
                Still("Zuad", "ض", Up, HornsHeld),
                Still("Toay", "ط", UpTurned(0.5f), Hand(new[] { -2.4f, -2.19f, -0.31f, 0.74f }, new[] { 0.32f, -1f, 0.8f, 0.8f }, Flat, Flat, Flat)),
                Still("Zoay", "ظ", Up, HornsPinched),
                Still("Aain", "ع", BellyPalmUp, Hand(ThumbOpen, AainIndex, Curled, Curled, Curled)),
                // Aain with the middle finger raised for the dot.
                Still("Ghain", "غ", BellyLow, Hand(ThumbOpen, AainIndex, new[] { -0.24f, -1f, -0.31f, 0.09f }, Curled, Curled)),
                Still("Fay", "ف", Up, Hand(new[] { -1f, -0.883f, -0.789f, 0.188f }, new[] { -0.4f, -1f, -0.7f, -0.15f },
                    new[] { 0.8f, -1.87f, 0.8f, 0.8f }, new[] { 0.8f, -0.48f, 0.8f, 0.8f }, new[] { 0.8f, -0.91f, 0.8f, 0.8f })),
                // The PSL signer uses the left hand here; this is the same shape on the right.
                Still("Qaaf", "ق", HangByHip, Hand(new[] { -2.4f, 0.94f, 1.18f, 1.16f }, new[] { 0.4f, -0.36f, 0.8f, 0.8f }, Curled, Curled, Curled)),
                Still("Kaaf", "ک", UpTurned(0.5f), Hand(new[] { -2.22f, 1.08f, 0.43f, 0.98f }, new[] { 0.68f, 0.05f, 0.8f, 0.8f },
                    new[] { -0.6f, 2.72f, 0.8f, 0.8f }, Curled, Curled)),
                Still("Gaaf", "گ", AcrossChest, Hand(new[] { -2.2f, -0.61f, 0.17f, 1.2f }, Straight, Curled, Curled, Curled)),
                Still("Laam", "ل", Up, LShape),
                // Three straight fingers (Meem) or two (Noon) fold down over the thumb.
                Changing("Meem", "م", Up, Hand(ThumbMeem, IndexUp, Straight, RingClosed, Tucked),
                    Up, Hand(ThumbMeem, IndexDraped, MiddleDraped, RingDraped, Tucked)),
                Changing("Noon", "ن", Up, NoonUp, Up, NoonFolded),
                // The PSL library shows the same footage for Noon Ghunna as for Noon.
                Changing("Noon Ghunna", "ں", Up, NoonUp, Up, NoonFolded),
                // The open curve closes until the fingers meet the thumb.
                Changing("Wow", "و", UpTilted(0.5f), OpenOShape, UpTilted(0.5f), OShape, true),
                new Sign { name = "Choti Hay", letter = "ہ", holdTime = 1.5f, keys = new[]
                {
                    Rest(0f), new Key(0.4f, LoopUp, TwoFingersHeld), new Key(0.7f, LoopDown, TwoFingersHeld, true),
                    new Key(0.95f, LoopSide, TwoFingersHeld, true), new Key(1.2f, LoopUp, TwoFingersHeld),
                    new Key(1.8f, LoopUp, TwoFingersHeld), Rest(2.2f)
                } },
                // The thumb hangs open below the flat hand, then fingers and thumb close together.
                Changing("Do Chashmi Hay", "ھ", ChestPalmDown, Beak(new[] { -2.6f, -2.2f, 0.8f, 0.8f }, -0.3f, 0.5f, 0.6f),
                    ChestPalmDown, Beak(new[] { -2.63f, -2.6f, 0.3f, 0.35f }, -0.85f, 0.33f, 0.3f)),
                Still("Hamza", "ء", Across, LShape),
                Still("Choti Yay", "ی", Up, Hand(new[] { -0.68f, -0.36f, -1.31f, -0.78f }, new[] { -0.32f, -1.5f, -1.22f, -0.75f }, OnThumb, OnThumb, OnThumb)),
                Still("Bari Yay", "ے", ChestHigh, Hand(ThumbOut, Curled, Curled, Curled, SpreadOut))
            };
        }

        [MenuItem("SignPak/Generate Urdu Alphabet Clips")]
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

        /// <summary>Renders one image per sign, named by its place in the alphabet (01.png ... 40.png).</summary>
        public static string RenderEach(string outputFolder, int height = 384, string character = null)
        {
            return RenderSetEach(Folder, Signs(), outputFolder, height, character);
        }
    }
}
