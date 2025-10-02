using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace Roflue
{
    internal class MusicManager
    {
        public MusicManager()
        {
            _path = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + @"..\..\..\..\Src\Saharah.mp3";

            _reader = new Mp3FileReader(_path);
            _waveOut = new WaveOutEvent();

            _waveOut.Init(_reader);
            Play();
            ChangeVolume(0.3f);
        }

        public void Play()
        {
            _waveOut.Play();
        }

        public void LoopMusic()
        {
            _waveOut.PlaybackStopped += (sender, args) => {
                _reader.Seek(0, SeekOrigin.Begin);
                Play();
            };
        }

        public void ChangeVolume(float volume)
        {
            if (volume < 0.0f || volume > 1.0f) return;

            _waveOut.Volume = volume;
        }

        static string _path;
        Mp3FileReader _reader;
        WaveOutEvent _waveOut;
    }
}
