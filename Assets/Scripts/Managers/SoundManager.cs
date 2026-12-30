using UnityEngine;
using FourIntoOne.Core;

namespace FourIntoOne.Managers
{
    public class SoundManager : Singleton<SoundManager>
    {
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        protected override void Awake()
        {
            base.Awake();

            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        public void PlayBgm(AudioClip clip, float volume = 1f)
        {
            if (clip == null || bgmSource.clip == clip) return;

            bgmSource.clip = clip;
            bgmSource.volume = volume;
            bgmSource.Play();
        }

        public void StopBgm() => bgmSource.Stop();

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
