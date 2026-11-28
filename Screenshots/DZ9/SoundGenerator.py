import numpy as np
from scipy.io.wavfile import write

sample_rate = 44_100
duration = 5.0
split_time = 3.0

t = np.arange(int(sample_rate * duration)) / sample_rate
phase = np.empty_like(t)
amplitude = np.empty_like(t)

first = t < split_time
tau = t[~first] - split_time

t1 = t[first]
phase[first] = 2 * np.pi * (
    440 * t1 + (1760 - 440) * t1**2 / (2 * split_time)
)
amplitude[first] = 0.3 + (0.6 - 0.3) * t1 / split_time

phase_at_split = 2 * np.pi * (
    440 * split_time + (1760 - 440) * split_time / 2
)
phase[~first] = phase_at_split + 2 * np.pi * (
    1760 * tau + (880 - 1760) * tau**2 / (2 * (duration - split_time))
)
amplitude[~first] = 0.6 + (0.1 - 0.6) * tau / (duration - split_time)

audio = amplitude * np.sin(phase)

pcm = np.int16(np.clip(audio, -1.0, 1.0) * 32767)
write("sweep.wav", sample_rate, pcm)
