"""The sky island's wind (D86, 3 Dec 2026): a strong, gusty wind as a seamless loop, made from noise (no recording).

The developer asked for "an ambient noise, like a strong wind" on the tutorial's sky island. Written by Claude; run it
with Blender's own Python (it has numpy; the system Python may not):

    D:/BLENDER/blender.exe -b --factory-startup --python-exit-code 1 -P ArtSource/Audio/make_wind_ambience.py

Writes Assets/_Project/Audio/Ambience/amb_wind_sky_island.wav (mono, 44.1 kHz, 16-bit, 24 s). How it is made:
- every layer is noise shaped in the frequency domain (an FFT of the whole loop), so it is periodic by construction:
  the end flows into the start with no click or seam;
- a low rumble (brown-ish noise under ~400 Hz), the wind's body (a band from ~150 Hz to ~1.6 kHz), a faint hiss
  (2-6 kHz) and two narrow "whistle" bands (~620 Hz, ~980 Hz) that come and go;
- gusts: slow envelopes made of sine waves with a whole number of cycles in the loop (so they loop too), each layer
  its own, the whistles only in the strongest gusts.
Fixed random seed: the same file every run.
"""
import os
import wave
import numpy as np

SR = 44100
SECONDS = 24
OUT = r"D:/Recreo/Recreo/Assets/_Project/Audio/Ambience/amb_wind_sky_island.wav"
rng = np.random.default_rng(86)
N = SR * SECONDS
freqs = np.fft.rfftfreq(N, 1.0 / SR)


def shaped_noise(shape):
    """White noise filtered in the frequency domain by `shape(f)` (circular, so it loops); unit RMS."""
    spectrum = np.fft.rfft(rng.standard_normal(N)) * shape(freqs)
    x = np.fft.irfft(spectrum, n=N)
    return x / (np.sqrt(np.mean(x ** 2)) + 1e-12)


def band(lo, hi, slope=1.0):
    """A soft band-pass from lo to hi Hz with a 1/f^slope tilt (pink-ish when slope = 0.5)."""
    def shape(f):
        f = np.maximum(f, 1.0)
        rise = 1.0 / np.sqrt(1.0 + (lo / f) ** 4)
        fall = 1.0 / np.sqrt(1.0 + (f / hi) ** 4)
        return rise * fall / f ** slope
    return shape


def resonance(centre, width):
    """A narrow peak (a whistle) at centre Hz."""
    return lambda f: np.exp(-0.5 * ((f - centre) / width) ** 2)


def gusts(cycles, depth, floor, seed):
    """A slow, smooth envelope that loops: a sum of sines with whole cycles over the loop, from floor to 1."""
    r = np.random.default_rng(seed)
    t = np.arange(N) / N
    env = np.zeros(N)
    for k in range(1, cycles + 1):
        env += r.uniform(0.4, 1.0) / k ** 0.8 * np.sin(2 * np.pi * k * t + r.uniform(0, 2 * np.pi))
    env = (env - env.min()) / (env.max() - env.min())
    env = env ** depth                       # > 1: gusts are short and strong, lulls are long
    return floor + (1.0 - floor) * env


def main():
    rumble = shaped_noise(band(18, 380, slope=1.0)) * gusts(5, 1.2, 0.55, 1)
    body = shaped_noise(band(150, 1600, slope=0.5)) * gusts(9, 1.6, 0.25, 2)
    hiss = shaped_noise(band(2000, 6000, slope=0.3)) * gusts(9, 2.2, 0.05, 2)   # rides the body's gusts
    whistle_a = shaped_noise(resonance(620, 18)) * gusts(7, 3.0, 0.0, 3)
    whistle_b = shaped_noise(resonance(980, 24)) * gusts(6, 3.4, 0.0, 4)
    mix = 0.55 * rumble + 0.42 * body + 0.08 * hiss + 0.10 * whistle_a + 0.07 * whistle_b
    # level: about -17 dBFS RMS, peaks softly limited below -1 dBFS
    mix = mix / np.sqrt(np.mean(mix ** 2)) * 10 ** (-17 / 20)
    mix = np.tanh(mix / 0.89) * 0.89
    pcm = np.clip(mix * 32767, -32768, 32767).astype('<i2')
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with wave.open(OUT, 'wb') as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())
    seam = abs(int(pcm[0]) - int(pcm[-1]))
    print("@@JSON@@" + '{"file": "%s", "seconds": %d, "peak": %.3f, "rms_db": %.1f, "seam_step": %d}' % (
        OUT, SECONDS, float(np.max(np.abs(mix))), 20 * np.log10(np.sqrt(np.mean(mix ** 2))), seam))


main()
