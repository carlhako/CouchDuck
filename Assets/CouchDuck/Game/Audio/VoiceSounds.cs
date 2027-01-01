using System;
using System.Collections.Generic;
using System.Linq;
using CouchDuck.Core.Voice;
using CouchDuck.Game.Boot;
using UnityEngine;

namespace CouchDuck.Game.Audio
{
    /// <summary>The voice of the hero. What he says and when is up to the Announcer in Core, this only plays it.</summary>
    public sealed class VoiceSounds : MonoBehaviour
    {
        [SerializeField] HuntRunner runner;
        [SerializeField] AudioSource source;
        [SerializeField] AudioClip[] clips;

        Dictionary<string, AudioClip> byName;
        Announcer announcer;

        public AudioClip[] Clips => clips;

        /// <summary>The sound of a line in voice.json, made by art/voices.py.</summary>
        public static string ClipName(string line) => $"voice_{line}";

        public void Configure(HuntRunner huntRunner, AudioSource speaker, AudioClip[] lines)
        {
            runner = huntRunner;
            source = speaker;
            clips = lines;
        }

        void Start()
        {
            byName = clips.ToDictionary(clip => clip.name);
            announcer = new Announcer(runner.Content, runner.Hunt.Events, line => byName[ClipName(line)].length, Environment.TickCount);
        }

        void Update()
        {
            var line = announcer.Tick(Time.deltaTime);
            if (line == null) return;
            source.clip = byName[ClipName(line.id)];
            source.Play();
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "CouchDuck: voice {0}", line.id);
        }
    }
}
