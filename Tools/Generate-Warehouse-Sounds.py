"""Bake the Warehouse CC0 Kenney Interface Sounds variations (FFmpeg, numpy, scipy)."""
from pathlib import Path
import subprocess
import wave

import numpy as np
from scipy.signal import butter, sosfilt

root = Path(__file__).resolve().parents[1]
source = root / 'Tools/asset-cache/interface/Audio'
out = root / 'UnityProject/Assets/Art/Warehouse'
rate = 22050


def layer(clip, speed, cutoff, duration, attack, decay, delay=0):
    data = subprocess.check_output([
        'ffmpeg', '-loglevel', 'error', '-i', str(source / (clip + '.ogg')),
        '-ac', '1', '-ar', str(round(rate / speed)), '-f', 'f32le', '-'])
    samples = np.frombuffer(data, '<f')[:round(rate * duration)]
    samples = sosfilt(butter(3, cutoff, fs=rate, output='sos'), samples)
    if clip.startswith('scratch'):
        # Scatter the scratch transients into a continuous soft brushing sound.
        spectrum = np.fft.rfft(samples)
        phase = np.random.default_rng(int(clip[-1])).uniform(-np.pi, np.pi, len(spectrum))
        samples = np.fft.irfft(abs(spectrum) * np.exp(1j * phase), len(samples))
    time = np.arange(len(samples)) / rate
    samples *= np.minimum(1, time / attack) * np.exp(-time / decay)
    samples *= np.minimum(1, (time[-1] - time) / .04)
    return np.pad(samples / max(abs(samples)), (round(delay * rate), 0))


def bake(name, *parts):
    mix = np.zeros(max(map(len, parts)))
    for part in parts:
        mix[:len(part)] += part
    mix *= .60 / max(abs(mix))
    with wave.open(str(out / ('Soft' + name + '.wav')), 'wb') as wav:
        wav.setparams((1, 2, rate, 0, 'NONE', ''))
        wav.writeframes((mix * 32767).astype('<i2').tobytes())


# Keep a short contact sound under the resonance rather than a pure UI tone.
contact = layer('click_001', .50, 800, .18, .006, .06)
brush = layer('scratch_001', .49, 1360, .42, .06, .15)
bake('Timber', layer('switch_005', .68, 720, .22, .005, .05), .45 * contact, .12 * brush)
bake('Stone', contact, .72 * layer('scratch_003', .63, 1050, .16, .008, .04))
bake('Glass', contact, .09 * brush, .15 * layer('glass_004', .17, 1500, .39, .008, .084),
     .13 * layer('glass_004', .13, 1250, .35, .008, .12, .023))
bake('Linen', brush, .55 * layer('scratch_002', .36, 1050, .48, .12, .22, .05))
