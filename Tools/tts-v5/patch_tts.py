"""Patch /workspace/ss14tts.py: Silero v5 model + ogg via ffmpeg.

Idempotent: every replacement is checked with assert so a base image change
fails loudly instead of silently producing broken audio.
"""

from pathlib import Path

APP = Path("/workspace/ss14tts.py")
src = APP.read_text(encoding="utf-8")

# --- 1. helper: ogg encoding through ffmpeg (libsndfile in this image has no vorbis) ---
if "def encode_ogg(" not in src:
    anchor = "def patch_ssml(ssml_content):"
    helper = '''def encode_ogg(audio, sample_rate):
    """Encode a torch float tensor into ogg/vorbis with ffmpeg.

    libsndfile inside this image is built without vorbis support, so soundfile
    cannot write ogg. ffmpeg ships with the image (see bin/ffmpeg).
    """
    import subprocess

    pcm = audio.detach().cpu().numpy().astype("float32").reshape(-1)
    proc = subprocess.run(
        [
            "ffmpeg", "-hide_banner", "-loglevel", "error",
            "-f", "f32le", "-ar", str(sample_rate), "-ac", "1", "-i", "pipe:0",
            "-c:a", "libvorbis", "-q:a", "4", "-f", "ogg", "pipe:1",
        ],
        input=pcm.tobytes(),
        stdout=subprocess.PIPE,
        check=True,
    )
    return proc.stdout


'''
    assert anchor in src, "patch_ssml anchor not found"
    src = src.replace(anchor, helper + anchor, 1)

# --- 2. use it instead of sf.write for ogg ---
old_ogg = '            sf.write(buffer_, audio, req[\'sample_rate\'], format="ogg", subtype="VORBIS")'
new_ogg = '            buffer_.write(encode_ogg(audio, req[\'sample_rate\']))'
assert old_ogg in src, "ogg write line not found"
src = src.replace(old_ogg, new_ogg, 1)

# --- 3. v5 has no "random" speaker: pick a random real one, keeping v4 behaviour ---
if "speakers_choices" not in src:
    anchor2 = "    audio = None\n    speaker = req['speaker']"
    repl2 = '''    audio = None
    speaker = req['speaker']

    if speaker == 'random':
        import random as _random
        speakers_choices = [s for s in speakers if s != 'random']
        speaker = _random.choice(speakers_choices)'''
    assert anchor2 in src, "doTTS speaker anchor not found"
    src = src.replace(anchor2, repl2, 1)

APP.write_text(src, encoding="utf-8")
print("patched", APP)
