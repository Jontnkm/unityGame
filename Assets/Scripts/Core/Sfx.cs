using System.Collections.Generic;
using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 효과음과 배경음. GameContent.sounds에 이름으로 등록된 소리를 재생한다.
    /// 소리 파일이 없으면 조용히 넘어간다. 설정에서 끄면 전부 멈춘다.
    /// 쓰는 이름: tap, dig, found, tool, locked, craft_ok, craft_fail, clear, unlock, button, popup, rating
    /// </summary>
    public static class Sfx
    {
        static AudioSource effects;
        static AudioSource musicSource;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        public static void Init(GameObject host, GameContent content)
        {
            if (!Application.isPlaying || host == null) return;
            clips.Clear();
            if (content.sounds != null)
                foreach (var s in content.sounds)
                    if (s != null && s.clip != null && !string.IsNullOrEmpty(s.name)) clips[s.name] = s.clip;

            effects = host.AddComponent<AudioSource>();
            effects.playOnAwake = false;

            musicSource = host.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.35f;
            ApplyMute();
        }

        public static void Play(string name, float volume = 1f)
        {
            if (effects == null || !Progress.SoundOn) return;
            if (clips.TryGetValue(name, out var clip)) effects.PlayOneShot(clip, volume);
        }

        /// <summary>배경음을 바꾼다. 같은 곡이면 그대로 둔다. 코루틴으로 돌리면 부드럽게 바뀐다.</summary>
        public static System.Collections.IEnumerator FadeTo(AudioClip clip, float volume = 0.35f)
        {
            if (musicSource == null || clip == null) yield break;
            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                // 같은 곡: 중간에 끊긴 페이드가 있었으면 볼륨만 제자리로
                float v0 = musicSource.volume;
                for (float t = 0; t < 0.4f && v0 < volume; t += Time.unscaledDeltaTime)
                {
                    musicSource.volume = Mathf.Lerp(v0, volume, t / 0.4f);
                    yield return null;
                }
                musicSource.volume = volume;
                yield break;
            }
            float start = musicSource.volume;
            for (float t = 0; t < 0.5f && musicSource.isPlaying; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(start, 0f, t / 0.5f);
                yield return null;
            }
            musicSource.clip = clip;
            musicSource.volume = 0f;
            musicSource.Play();
            for (float t = 0; t < 0.8f; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(0f, volume, t / 0.8f);
                yield return null;
            }
            musicSource.volume = volume;
        }

        public static void SetSound(bool on)
        {
            Progress.SoundOn = on;
            ApplyMute();
        }

        static void ApplyMute()
        {
            bool on = Progress.SoundOn;
            if (musicSource != null) musicSource.mute = !on;
            if (effects != null) effects.mute = !on;
        }
    }
}
