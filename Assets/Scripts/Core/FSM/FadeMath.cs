using UnityEngine;

namespace Core.FSM
{
    public static class FadeMath
    {
        public static float FadeIn(float elapsed, float duration) => Mathf.Clamp01(elapsed / duration);

        public static float FadeOut(float elapsed, float duration) => 1f - Mathf.Clamp01(elapsed / duration);
    }
}
