using System;
using UnityEngine;

namespace KnightBoss2D
{
    [Serializable]
    public class MotionFrame
    {
        public float time, x, y, pivotX, pivotY, cameraX, hiltX, hiltY, tipX, tipY, soleHeight, bodyHeight;
        public bool active;
    }

    [Serializable]
    public class BossMotion
    {
        public int id, frameCount;
        public string name, label, scene;
        public float duration, impact, travel;
        public bool loop, bodyHit;
        public float[] active, jump;
        public MotionFrame[] frames;
        public AnimationClip modelClip;
    }

    [Serializable]
    public class MotionDocument
    {
        public int fps, frameSize, pixelsPerUnit;
        public BossMotion[] clips;
    }

    public class KnightBossLibrary : ScriptableObject
    {
        public int fps = 30;
        public BossMotion[] clips;
        public BossMotion Find(string clipName) => Array.Find(clips, c => c.name == clipName);
    }
}