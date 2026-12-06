using System;
using System.IO;
using NAudio.Wave;

namespace Tetris
{
    public static class AudioManager
    {
        private static WaveOut _bgmOutput;
        private static LoopStream _bgmLoop;
        private static AudioFileReader _bgmReader;
        public static float MusicVolume { get; set; } = 0.2f; 
        public static float SfxVolume { get; set; } = 0.4f;   
        public static void PlayMusic(string fileName)
        {
            StopMusic(); 
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", fileName);
                if (!File.Exists(path)) return;
                _bgmReader = new AudioFileReader(path) { Volume = MusicVolume };
                _bgmLoop = new LoopStream(_bgmReader);
                _bgmOutput = new WaveOut();
                _bgmOutput.Init(_bgmLoop);
                _bgmOutput.Play();
            }
            catch {  }
        } 
        public static void StopMusic()
        {
            _bgmOutput?.Stop();
            _bgmOutput?.Dispose();
            _bgmOutput = null;

            _bgmLoop?.Dispose();
            _bgmLoop = null;

            _bgmReader?.Dispose();
            _bgmReader = null;
        } 
        public static void PlaySound(string fileName)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", fileName);
                if (!File.Exists(path)) return;
                var reader = new AudioFileReader(path) { Volume = SfxVolume };
                var output = new WaveOut();
                output.Init(reader);
                output.PlaybackStopped += (s, e) =>
                {
                    output.Dispose();
                    reader.Dispose();
                };
                output.Play();
            }
            catch { }
        }
    }
}