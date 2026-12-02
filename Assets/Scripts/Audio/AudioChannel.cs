using UnityEngine;

namespace LethalFactory.Audio
{
    /// <summary>
    /// Ponlo junto a un AudioSource para decir si es Música o Efecto.
    /// El volumen final = volumen del AudioSource (el que pusiste en el Inspector) × volumen de la categoría.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioChannel : MonoBehaviour
    {
        [SerializeField] private AudioCategory category = AudioCategory.Sfx;

        private AudioSource _source;
        private float _baseVolume;

        public AudioCategory Category
        {
            get => category;
            set
            {
                category = value;
                if (_source != null) Apply();
            }
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _baseVolume = _source.volume;
            Apply();
        }

        private void OnEnable() => GameAudio.VolumeChanged += OnVolumeChanged;

        private void OnDisable() => GameAudio.VolumeChanged -= OnVolumeChanged;

        private void OnVolumeChanged(AudioCategory changed, float value)
        {
            if (changed == category) Apply();
        }

        private void Apply()
        {
            _source.volume = _baseVolume * GameAudio.GetVolume(category);
        }
    }
}
