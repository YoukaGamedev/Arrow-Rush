using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace Logcat.ArrowRush
{
    [System.Serializable]
    public class SoundDesc
    {
        public string name;
        public AudioClip clip;
        public float volume;
        public float volumeVariance;
        public float pitch;
        public float pitchVariance;

        [HideInInspector] public AudioSource source;

        public void Play(float vFactor = 1.0f, float delay = 0.0f, bool loop = false)
        {
            if (source == null || source.volume <= Mathf.Epsilon)
                return;

            source.volume = volume * (1f + UnityEngine.Random.Range(-volumeVariance / 2f, volumeVariance / 2f)) * vFactor;
            source.clip = clip;
            source.pitch = pitch * (1f + UnityEngine.Random.Range(-pitchVariance / 2f, pitchVariance / 2f));

            source.loop = loop;
            if (delay <= 0.0f)
                source.Play();
            else
                source.PlayDelayed(delay);
        }
    }

    public class ArrowRushAudioManager : MonoBehaviour
    {
        private static float m_volumeFactor = 1.0f;
        public static ArrowRushAudioManager instance;
        public SoundDesc[] sounds;
        private List<AudioSource> m_audioSources = new List<AudioSource>();
        private List<SoundDesc> m_loopAudios = new List<SoundDesc>();
        private List<SoundDesc> m_playingAudios = new List<SoundDesc>();
        private int m_audioSourceIndex;

        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        void Start()
        {
            instance = this;
            for (int q = 0; q < 20; q++)
            {
                AudioSource a = gameObject.AddComponent<AudioSource>();
                a.playOnAwake = false;
                m_audioSources.Add(a);
            }
            m_playingAudios.Clear();
            //foreach (SoundDesc s in sounds)
            //{
            //    s.source = gameObject.AddComponent<AudioSource>();
            //    s.source.playOnAwake = false;
            //    s.source.clip = s.clip;
            //}
        }

        private void Update()
        {
            for (int q = m_playingAudios.Count - 1; q >= 0; q--)
            {
                if (!m_playingAudios[q].source.isPlaying)
                {
                    m_playingAudios.RemoveAt(q);
                }
            }
        }

        public static void PlayAndSave(string sound, float factor = 1.0f, float delay = 0.0f, bool loop = false)
        {
            if (!SoundIsOn || instance == null)
                return;
            SoundDesc s = instance.PlayInternal(sound, factor, delay, loop);
            if (s != null && !instance.m_playingAudios.Contains(s))
                instance.m_playingAudios.Add(s);
        }

        public static void PlayRandom(string sound, int count, float factor = 1.0f, float delay = 0.0f, bool loop = false)
        {
            if (!SoundIsOn || instance == null)
                return;
            sound = sound + ((UnityEngine.Random.Range(0, 1000000) % count) + 1).ToString("D2");
            instance.PlayInternal(sound, factor, delay, loop);
        }

        public static void PlayNextRandom(string sound, int count, ref int soundNumber)
        {
            if (!SoundIsOn || instance == null)
                return;
            sound = sound + ((soundNumber++ % count) + 1).ToString("D2");
            instance.PlayInternal(sound);
        }

        public static SoundDesc Play(string sound, float factor = 1.0f, float delay = 0.0f, bool loop = false)
        {
            if (!SoundIsOn || instance == null)
                return null;
            return instance.PlayInternal(sound, factor, delay, loop);
        }

        private SoundDesc PlayInternal(string sound, float factor = 1.0f, float delay = 0.0f, bool loop = false)
        {
            if (!SoundIsOn)
                return null;
            SoundDesc s = Array.Find(sounds, item => item.name == sound);
            if (s != null)
            {
                AudioSource audioS = m_audioSources[m_audioSourceIndex++ % m_audioSources.Count];
                s.source = audioS;
                s.Play(VolumeFactor * factor, delay, loop);

                if (loop)
                    m_loopAudios.Add(s);

                return s;
            }

            return null;
        }

        public static void StopLoopSound(string s)
        {
            if (instance)
            {
                for (int q = 0; q < instance.m_loopAudios.Count; q++)
                {
                    if (string.Compare(instance.m_loopAudios[q].name, s) == 0)
                    {
                        instance.m_loopAudios[q].source.Stop();
                        instance.m_loopAudios.RemoveAt(q);
                        return;
                    }
                }
            }
        }

        public static void StopSound(string s, bool isContains)
        {
            if (instance)
            {
                for (int q = 0; q < instance.m_playingAudios.Count; q++)
                {
                    if ((!isContains && string.Compare(instance.m_playingAudios[q].name, s) == 0) ||
                        (isContains && instance.m_playingAudios[q].name.Contains(s)))
                    {
                        instance.m_playingAudios[q].source.Stop();
                        instance.m_playingAudios.RemoveAt(q);
                        return;
                    }
                }

                for (int q = 0; q < instance.m_loopAudios.Count; q++)
                {
                    if ((!isContains && string.Compare(instance.m_loopAudios[q].name, s) == 0) ||
                        (isContains && instance.m_loopAudios[q].name.Contains(s)))
                    {
                        instance.m_loopAudios[q].source.Stop();
                        instance.m_loopAudios.RemoveAt(q);
                        return;
                    }
                }
            }
        }

        public static void StopAllSounds()
        {
            if (instance)
            {
                while (instance.m_loopAudios.Count != 0)
                {
                    instance.m_loopAudios[0].source.Stop();
                    instance.m_loopAudios.RemoveAt(0);
                }
            }
        }

        void OnDestroy()
        {
            if (instance == this)
            {
                StopAllSounds();
                instance = null;
            }
        }

        public static float VolumeFactor
        {
            get { return m_volumeFactor; }
            set { m_volumeFactor = value; }
        }

        public static void ButtonClicked()
        {
            Play("click");
        }

        public static string Random(string sound, int count)
        {
            return string.Format("{0}{1}", sound, UnityEngine.Random.Range(0, count) + 1);
        }

        #region Save
        const string MUSIC_ON = "audio_music_on";
        const string SOUND_ON = "audio_sound_on";

        private static int _soundOn = -1;
        private static int _musicOn = -1;

        public static bool SoundIsOn
        {
            get
            {
                if (_soundOn == -1)
                    _soundOn = PlayerPrefs.GetInt(SOUND_ON, 1);

                return _soundOn == 1;
            }

            set
            {
                if (value == true)
                    _soundOn = 1;
                else
                {
                    _soundOn = 0;
                    StopAllSounds();
                }

                PlayerPrefs.SetInt(SOUND_ON, _soundOn);
            }
        }

        public static bool MusicIsOn
        {
            get
            {
                if (_musicOn == -1)
                    _musicOn = PlayerPrefs.GetInt(MUSIC_ON, 1);

                return _musicOn == 1;
            }

            set
            {
                if (value == true)
                    _musicOn = 1;
                else
                    _musicOn = 0;

                PlayerPrefs.SetInt(MUSIC_ON, _musicOn);
            }
        }

        public static void ToggleSound()
        {
            SoundIsOn = !SoundIsOn;
        }

        public static void ToggleMusic()
        {
            MusicIsOn = !MusicIsOn;
        }
        #endregion Save
    }
}