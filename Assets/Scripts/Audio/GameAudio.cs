using System;
using UnityEngine;

namespace LethalFactory.Audio
{
    public enum AudioCategory
    {
        Music,
        Sfx
    }

    /// <summary>
    /// Volumen por categoría (Música / Efectos), guardado en PlayerPrefs.
    /// Los AudioSource se conectan con el componente AudioChannel, y los sonidos sueltos
    /// (PlayClipAtPoint) con GameAudio.PlaySfx.
    /// </summary>
    public static class GameAudio
    {
        private const string MusicKey = "MusicVolume";
        private const string SfxKey = "SfxVolume";

        /// <summary>Se lanza cuando cambia el volumen de alguna categoría.</summary>
        public static event Action<AudioCategory, float> VolumeChanged;

        private static bool _loaded;
        private static float _music = 1f;
        private static float _sfx = 1f;

        public static float GetVolume(AudioCategory category)
        {
            Load();
            return category == AudioCategory.Music ? _music : _sfx;
        }

        public static void SetVolume(AudioCategory category, float value)
        {
            Load();
            value = Mathf.Clamp01(value);

            if (category == AudioCategory.Music)
            {
                _music = value;
                PlayerPrefs.SetFloat(MusicKey, value);
            }
            else
            {
                _sfx = value;
                PlayerPrefs.SetFloat(SfxKey, value);
            }

            PlayerPrefs.Save();
            VolumeChanged?.Invoke(category, value);
        }

        /// <summary>Reproduce un efecto suelto en una posición, respetando el volumen de Efectos.</summary>
        public static void PlaySfx(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, volume * GetVolume(AudioCategory.Sfx));
        }

        private static void Load()
        {
            if (_loaded) return;
            _loaded = true;
            _music = PlayerPrefs.GetFloat(MusicKey, 1f);
            _sfx = PlayerPrefs.GetFloat(SfxKey, 1f);
        }
    }
}
