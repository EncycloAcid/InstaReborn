using UIWidgets.Styles;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UIWidgets
{
	[RequireComponent(typeof(AudioSource))]
	public class AudioPlayer : MonoBehaviour, IStylable
	{
		[SerializeField]
		[FormerlySerializedAs("progress")]
		protected Slider Progress;

		[SerializeField]
		[FormerlySerializedAs("playButton")]
		protected Button PlayButton;

		[SerializeField]
		[FormerlySerializedAs("pauseButton")]
		protected Button PauseButton;

		[SerializeField]
		[FormerlySerializedAs("stopButton")]
		protected Button StopButton;

		[SerializeField]
		[FormerlySerializedAs("toggleButton")]
		protected Button ToggleButton;

		private AudioSource source;

		private bool isInited;

		public AudioSource Source
		{
			get
			{
				if (source == null)
				{
					source = GetComponent<AudioSource>();
				}
				return source;
			}
		}

		public virtual void Start()
		{
			Init();
		}

		public virtual void Init()
		{
			if (!isInited)
			{
				isInited = true;
				if (PlayButton != null)
				{
					PlayButton.onClick.AddListener(Play);
				}
				if (PauseButton != null)
				{
					PauseButton.onClick.AddListener(Pause);
				}
				if (StopButton != null)
				{
					StopButton.onClick.AddListener(Stop);
				}
				if (ToggleButton != null)
				{
					ToggleButton.onClick.AddListener(Toggle);
				}
				if (Progress != null)
				{
					Progress.onValueChanged.AddListener(SetCurrentTimeSample);
				}
			}
		}

		protected virtual void OnDestroy()
		{
			if (PlayButton != null)
			{
				PlayButton.onClick.RemoveListener(Play);
			}
			if (PauseButton != null)
			{
				PauseButton.onClick.RemoveListener(Pause);
			}
			if (StopButton != null)
			{
				StopButton.onClick.RemoveListener(Stop);
			}
			if (ToggleButton != null)
			{
				ToggleButton.onClick.RemoveListener(Toggle);
			}
			if (Progress != null)
			{
				Progress.onValueChanged.RemoveListener(SetCurrentTimeSample);
			}
		}

		public virtual void SetTime(float time)
		{
			if (Source.clip != null)
			{
				Source.time = Mathf.Min(time, Source.clip.length);
			}
		}

		protected virtual void SetCurrentTimeSample(float timesample)
		{
			SetCurrentTimeSample(Mathf.RoundToInt(timesample));
		}

		public virtual void SetCurrentTimeSample(int timesample)
		{
			if (Source.clip != null)
			{
				Source.timeSamples = Mathf.Min(timesample, Source.clip.samples - 1);
			}
		}

		public virtual void SetAudioClip(AudioClip clip)
		{
			if (Source.isPlaying)
			{
				Source.Stop();
				Source.clip = clip;
				Source.Play();
			}
			else
			{
				Source.clip = clip;
			}
			Update();
		}

		public virtual void Play(AudioClip clip)
		{
			Source.Stop();
			Source.clip = clip;
			Source.Play();
		}

		public virtual void Play()
		{
			if (Source.timeSamples >= Source.clip.samples - 1)
			{
				Source.timeSamples = 0;
			}
			Source.Play();
			Update();
		}

		public virtual void Pause()
		{
			Source.Pause();
			Update();
		}

		public virtual void Stop()
		{
			Source.Stop();
			Update();
		}

		public virtual void Toggle()
		{
			if (Source.isPlaying)
			{
				Source.Pause();
				Update();
			}
			else
			{
				Play();
			}
		}

		protected virtual void Update()
		{
			if (PlayButton != null)
			{
				PlayButton.gameObject.SetActive(!Source.isPlaying);
			}
			if (PauseButton != null)
			{
				PauseButton.gameObject.SetActive(Source.isPlaying);
			}
			if (StopButton != null)
			{
				StopButton.gameObject.SetActive(Source.isPlaying);
			}
			if (Progress != null)
			{
				Progress.wholeNumbers = true;
				Progress.minValue = 0f;
				if (Source.clip != null)
				{
					Progress.maxValue = Source.clip.samples;
					Progress.value = Source.timeSamples;
				}
				else
				{
					Progress.maxValue = 100f;
					Progress.value = 0f;
				}
			}
		}

		public virtual bool SetStyle(Style style)
		{
			style.AudioPlayer.Progress.ApplyTo(Progress);
			if (PlayButton != null)
			{
				style.AudioPlayer.Play.ApplyTo(PlayButton.gameObject);
			}
			if (PauseButton != null)
			{
				style.AudioPlayer.Pause.ApplyTo(PauseButton.gameObject);
			}
			if (StopButton != null)
			{
				style.AudioPlayer.Stop.ApplyTo(StopButton.gameObject);
			}
			if (ToggleButton != null)
			{
				style.AudioPlayer.Toggle.ApplyTo(ToggleButton.gameObject);
			}
			return true;
		}
	}
}
