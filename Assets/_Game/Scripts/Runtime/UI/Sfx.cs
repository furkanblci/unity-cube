using System.Collections.Generic;
using UnityEngine;

namespace UnityLearn.UI
{
    /// <summary>
    /// Prosedürel ses efektleri: hiçbir ses dosyası yok, tüm tonlar koddan
    /// sentezlenir (sinüs + üstel sönüm). Oyunun "juice" katmanı.
    /// </summary>
    public static class Sfx
    {
        public enum Id { Click, Success, Fail, Star1, Star2, Star3, LevelUp, Achievement, RunStart }

        private const int SampleRate = 44100;

        private static AudioSource _source;
        private static Dictionary<Id, AudioClip> _clips;

        public static void Init(AudioSource source)
        {
            _source = source;
            if (_clips != null) return;

            _clips = new Dictionary<Id, AudioClip>
            {
                // Tık: kısa, nötr blip
                { Id.Click, Tone(new[] { (880f, 0.05f) }, 0.25f, 22f) },
                // Çalıştır: yumuşak kalkış
                { Id.RunStart, Tone(new[] { (440f, 0.06f), (587f, 0.08f) }, 0.3f, 16f) },
                // Başarı: majör arpej (C5-E5-G5-C6)
                { Id.Success, Tone(new[] { (523f, 0.09f), (659f, 0.09f), (784f, 0.09f), (1046f, 0.22f) }, 0.4f, 9f) },
                // Hata: alçalan iki yumuşak ton — ceza değil, dostça "dık"
                { Id.Fail, Tone(new[] { (233f, 0.12f), (185f, 0.2f) }, 0.3f, 10f) },
                // Yıldızlar: her biri bir üst nota (C6-E6-G6)
                { Id.Star1, Tone(new[] { (1046f, 0.12f) }, 0.35f, 12f) },
                { Id.Star2, Tone(new[] { (1319f, 0.12f) }, 0.35f, 12f) },
                { Id.Star3, Tone(new[] { (1568f, 0.16f) }, 0.4f, 10f) },
                // Level: fanfar
                { Id.LevelUp, Tone(new[] { (523f, 0.1f), (659f, 0.1f), (784f, 0.1f), (1046f, 0.1f), (1319f, 0.3f) }, 0.4f, 7f) },
                // Başarım: iki notalı çan
                { Id.Achievement, Tone(new[] { (784f, 0.12f), (1175f, 0.28f) }, 0.35f, 8f) },
            };
        }

        public static void Play(Id id)
        {
            if (_source == null || _clips == null) return;
            if (_clips.TryGetValue(id, out var clip)) _source.PlayOneShot(clip);
        }

        /// <summary>Nota dizisinden klip üretir: sinüs dalgası + üstel sönüm zarfı.</summary>
        private static AudioClip Tone((float freq, float dur)[] notes, float gain, float decay)
        {
            var totalDuration = 0f;
            foreach (var note in notes) totalDuration += note.dur;

            var samples = new float[(int)(SampleRate * totalDuration) + 1];
            var offset = 0;

            foreach (var (freq, dur) in notes)
            {
                var count = (int)(SampleRate * dur);
                for (var i = 0; i < count && offset + i < samples.Length; i++)
                {
                    var t = i / (float)SampleRate;
                    var envelope = Mathf.Exp(-t * decay);
                    // İlk milisaniyelerde yumuşak giriş: hoparlör "pat"laması olmasın
                    var attack = Mathf.Clamp01(i / (SampleRate * 0.004f));
                    samples[offset + i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * attack * gain;
                }
                offset += count;
            }

            var clip = AudioClip.Create("sfx", samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
