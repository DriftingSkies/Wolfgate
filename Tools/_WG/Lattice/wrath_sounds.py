"""Makes the Lattice's war sounds out of sounds the game already has, distorted into something that isn't of this world.

Sources, all in the repository: the Pyramid's laser charge and fire (Paragon-Moon), its swarm launch and shear (Wolfgate,
warped from vgstation, Wolfgate and CC0 sounds), the warden lance's own beam (DrMinky, CC-BY-4.0), the
Lattice's drift pulse and tacet burst (Wolfgate) and CM-SS13's glass breaks. Each is repitched, stretched, reversed,
layered an octave or two apart and run through slow flangers, phasers and choruses, then a diffuse noise reverb. Nothing
is crushed, clipped or echoed: everything stays smooth, so nothing stutters.

Run from the repository root:  python Tools/_WG/Lattice/wrath_sounds.py [--ffmpeg PATH]
"""

import argparse
import os
import re
import subprocess
import tempfile

AUDIO = os.path.join("Resources", "Audio")
OUT = os.path.join(AUDIO, "_WG", "Lattice", "Wrath")
RATE = 44100

CHARGE = os.path.join(AUDIO, "_WG", "Pyramid", "laser_charge.ogg")
FIRE = os.path.join(AUDIO, "_WG", "Pyramid", "laser_fire.ogg")
LAUNCH = os.path.join(AUDIO, "_WG", "Pyramid", "swarm_launch.ogg")
SHEAR = os.path.join(AUDIO, "_WG", "Pyramid", "shear1.ogg")
BEAM = os.path.join(AUDIO, "_WG", "Xenoborgs", "Weapons", "Guns", "Gunshots", "xenofirebeam.ogg")
PULSE = os.path.join(AUDIO, "_WG", "Lattice", "drift_pulse.ogg")
BURST = os.path.join(AUDIO, "_WG", "Lattice", "tacet_burst.ogg")
GLASS = os.path.join(AUDIO, "Effects", "glass_break{}.ogg")
LIMIT = "alimiter=limit=0.95:attack=5:release=80:level=disabled"


def tape(factor):
    """Plays a sound faster or slower, pitch and length together, like tape."""
    return f"aresample={RATE},asetrate={int(RATE * factor)},aresample={RATE}"


def shift(pitch, tempo=1.0):
    """Moves pitch and length apart, smoothly, for sounds that have to keep their timing."""
    return f"aresample={RATE},rubberband=pitch={pitch}:tempo={tempo}:transients=smooth:window=long:pitchq=quality"


def drift(speed=0.25):
    """A slow sweep that makes a sound seem to turn in the air."""
    return f"flanger=delay=4:depth=6:regen=0:width=80:speed={speed}:shape=sinusoidal"


def phase(speed=0.2):
    return f"aphaser=in_gain=0.7:out_gain=0.9:delay=3:decay=0.5:speed={speed}:type=t"


def choir():
    """A wide, slow chorus: one sound becomes several, a little apart."""
    return "chorus=0.6:0.9:55|70|90:0.35|0.3|0.25:0.25|0.32|0.4:2|2.6|3.1"


def impulse(ffmpeg, folder, seconds, name):
    """A diffuse room tail: pink noise dying away smoothly, with no discrete reflections to stutter."""
    path = os.path.join(folder, name)
    subprocess.run([ffmpeg, "-y", "-hide_banner", "-loglevel", "error", "-f", "lavfi",
                    "-i", f"anoisesrc=d={seconds}:c=pink:r={RATE}:a=0.5",
                    "-af", f"afade=t=out:st=0:d={seconds}:curve=exp,lowpass=f=5200,highpass=f=90",
                    "-ac", "1", path], check=True)
    return path


def render(ffmpeg, name, inputs, graph, room, wet, length, fade):
    """
    Renders a filter graph ending in [mix] through a diffuse reverb (the input at index <room>), trims and fades it,
    brings its loudest moment to just under full scale and encodes it as mono Ogg.
    """
    command = [ffmpeg, "-y", "-hide_banner", "-loglevel", "error"]
    for path in inputs:
        command += ["-i", path]

    graph += (f";[mix]asplit=2[dry][send];[send][{room}:a]afir=gtype=peak[tail];"
              f"[dry][tail]amix=inputs=2:weights=1 {wet}:duration=longest:normalize=0,"
              f"highpass=f=28,highpass=f=28,atrim=0:{length},afade=t=out:st={length - fade}:d={fade}[out]")

    with tempfile.TemporaryDirectory() as folder:
        raw = os.path.join(folder, "raw.wav")
        subprocess.run(command + ["-filter_complex", graph, "-map", "[out]", "-ac", "1", "-ar", str(RATE),
                                  "-c:a", "pcm_f32le", raw], check=True)
        report = subprocess.run([ffmpeg, "-hide_banner", "-i", raw, "-af", "volumedetect", "-f", "null", "-"],
                                capture_output=True, text=True, check=True).stderr
        peak = float(re.search(r"max_volume: (-?[0-9.]+) dB", report).group(1))
        target = os.path.join(OUT, name)
        subprocess.run([ffmpeg, "-y", "-loglevel", "error", "-i", raw, "-af", f"volume={-1.0 - peak}dB,{LIMIT}",
                        "-ac", "1", "-ar", str(RATE), "-c:a", "libvorbis", "-b:a", "96k", "-map_metadata", "-1", target],
                       check=True)
    print("wrote", target)


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--ffmpeg", default="ffmpeg")
    ffmpeg = parser.parse_args().ffmpeg
    os.makedirs(OUT, exist_ok=True)

    with tempfile.TemporaryDirectory() as rooms:
        short = impulse(ffmpeg, rooms, 1.4, "short.wav")
        long = impulse(ffmpeg, rooms, 3.6, "long.wav")

        # The painted strike's charge: the Pyramid's charge a fourth down, an octave under it, a ghost of it backwards
        # an octave up, all turning slowly. Six seconds, the length of the marks closing in.
        render(ffmpeg, "strike_charge.ogg", [CHARGE, short], (
            f"[0:a]asplit=3[a][b][c];"
            f"[a]{shift(0.75, 5.86 / 6.0)},{drift(0.3)}[main];"
            f"[b]{shift(0.5, 5.86 / 6.0)},lowpass=f=1800,volume=0.6[under];"
            f"[c]areverse,{shift(1.5, 5.86 / 6.0)},highpass=f=900,{phase(0.15)},volume=0.22[ghost];"
            "[main][under][ghost]amix=inputs=3:duration=longest:normalize=0[mix]"), 1, 0.35, 6.0, 0.25)

        # The strike landing: the Pyramid's fire slowed, the lance's own beam far below it, the drift pulse as a body blow.
        render(ffmpeg, "strike_fire.ogg", [FIRE, BEAM, PULSE, long], (
            f"[0:a]atrim=0:3.2,{tape(0.8)},{choir()}[fire];"
            f"[1:a]{tape(0.55)},{drift(0.5)},volume=0.8[beam];"
            f"[2:a]atrim=0:1.4,{tape(0.7)},lowpass=f=600,volume=0.9[thump];"
            "[fire][beam][thump]amix=inputs=3:duration=longest:normalize=0[mix]"), 3, 0.4, 3.4, 1.4)

        # The Hymnbreaker drawing breath: the charge squeezed into four seconds and dropped an octave, over the tacet
        # blast played backwards so it swells into the shot.
        render(ffmpeg, "hymn_charge.ogg", [CHARGE, BURST, PULSE, long], (
            f"[0:a]{shift(0.5, 5.86 / 4.0)},{phase(0.3)}[charge];"
            f"[1:a]atrim=0:4.5,pan=mono|c0=0.5*c0+0.5*c1,areverse,{shift(0.6)},afade=t=in:d=3:curve=exp,volume=0.7[swell];"
            f"[2:a]{shift(0.5, 3.6 / 4.0)},lowpass=f=400,volume=0.7[floor];"
            "[charge][swell][floor]amix=inputs=3:duration=longest:normalize=0[mix]"), 3, 0.3, 4.0, 0.15)

        # The Hymnbreaker's shot: the Pyramid's fire nearly an octave down, the tacet blast under it, the beam two
        # octaves down in a slow sweep, in a long tail.
        render(ffmpeg, "hymn_fire.ogg", [FIRE, BURST, BEAM, long], (
            f"[0:a]atrim=0:4,{tape(0.55)},{choir()}[fire];"
            f"[1:a]atrim=0:5,pan=mono|c0=0.5*c0+0.5*c1,{tape(0.8)},volume=0.8[blast];"
            f"[2:a]{tape(0.4)},{drift(0.2)},volume=0.7[beam];"
            "[fire][blast][beam]amix=inputs=3:duration=longest:normalize=0[mix]"), 3, 0.55, 6.0, 2.5)

        # The glyph swarm leaving: the Pyramid's launch a third up and an octave down at once, spread wide.
        render(ffmpeg, "glyph_launch.ogg", [LAUNCH, short], (
            f"[0:a]asplit=2[a][b];"
            f"[a]{shift(1.26)},{choir()}[high];"
            f"[b]{shift(0.5)},{phase(0.4)},volume=0.75[low];"
            "[high][low]amix=inputs=2:duration=longest:normalize=0[mix]"), 1, 0.35, 2.9, 0.8)

        # A warden lance's bolt: its own beam a little down with an octave under it, swept.
        render(ffmpeg, "lance_fire.ogg", [BEAM, short], (
            f"[0:a]asplit=2[a][b];"
            f"[a]{tape(0.82)},{drift(0.9)}[high];"
            f"[b]{tape(0.5)},lowpass=f=1400,volume=0.7[low];"
            "[high][low]amix=inputs=2:duration=longest:normalize=0[mix]"), 1, 0.3, 1.6, 0.5)

        # A tear in a hull: the shield shear slowed, a glass break far too low, a soft blow under it.
        render(ffmpeg, "tear_hull.ogg", [SHEAR, GLASS.format(1), PULSE, short], (
            f"[0:a]{tape(0.7)},{phase(0.5)}[shear];"
            f"[1:a]{tape(0.45)},{drift(0.4)},volume=0.8[glass];"
            f"[2:a]atrim=0:1.2,{tape(0.8)},lowpass=f=500,volume=0.8[thump];"
            "[shear][glass][thump]amix=inputs=3:duration=longest:normalize=0[mix]"), 3, 0.35, 2.0, 0.8)

        # A tear against a shield: the shear lifted, and the beam backwards brushing into it.
        render(ffmpeg, "tear_shield.ogg", [SHEAR, BEAM, short], (
            f"[0:a]{shift(1.25)},{phase(0.6)}[shear];"
            f"[1:a]areverse,{tape(1.1)},highpass=f=600,volume=0.5[brush];"
            "[brush][shear]amix=inputs=2:duration=longest:normalize=0[mix]"), 2, 0.3, 1.6, 0.6)

        # A live beam lashing out: the lance's beam high and swept, its own reverse ahead of it.
        render(ffmpeg, "lash.ogg", [BEAM, short], (
            f"[0:a]asplit=2[a][b];"
            f"[a]areverse,{tape(1.2)},volume=0.5[pre];"
            f"[b]{tape(1.4)},{drift(1.2)},adelay=220[hit];"
            "[pre][hit]amix=inputs=2:duration=longest:normalize=0[mix]"), 1, 0.3, 1.2, 0.4)

        # Something torn out of place: the lance's beam drawn in backwards and slow, then the shear let go in a choir
        # with a soft blow under it. (The Pyramid's flicker is crushed, so it stutters; it is not used here.)
        render(ffmpeg, "rift.ogg", [BEAM, SHEAR, PULSE, long], (
            f"[0:a]areverse,{tape(0.45)},afade=t=in:d=2:curve=exp[in];"
            f"[1:a]{tape(0.75)},{choir()},adelay=2600[out];"
            f"[2:a]atrim=0:1.2,{tape(0.7)},lowpass=f=500,adelay=2600,volume=0.7[thump];"
            "[in][out][thump]amix=inputs=3:duration=longest:normalize=0[mix]"), 3, 0.45, 5.0, 1.6)

        # A Ward breaking: glass far too low twice over, the tacet blast and the beam backwards, in a long tail.
        render(ffmpeg, "shatter.ogg", [GLASS.format(2), GLASS.format(3), BURST, BEAM, long], (
            f"[0:a]{tape(0.35)},{drift(0.3)}[g1];"
            f"[1:a]{tape(0.5)},{phase(0.4)},volume=0.8[g2];"
            f"[2:a]atrim=0:3,pan=mono|c0=0.5*c0+0.5*c1,{tape(0.7)},volume=0.7[blast];"
            f"[3:a]areverse,{tape(0.7)},volume=0.4[pull];"
            "[g1][g2][blast][pull]amix=inputs=4:duration=longest:normalize=0[mix]"), 4, 0.55, 4.5, 2.0)

        # A reality wave passing through: the drift pulse an octave down under a dark slice of the tacet blast.
        render(ffmpeg, "wave.ogg", [PULSE, BURST, long], (
            f"[0:a]{tape(0.5)},{phase(0.25)}[pulse];"
            f"[1:a]atrim=0:3,pan=mono|c0=0.5*c0+0.5*c1,{tape(0.45)},lowpass=f=900,volume=0.6[dark];"
            "[pulse][dark]amix=inputs=2:duration=longest:normalize=0[mix]"), 2, 0.5, 4.0, 1.6)

        # A core setting itself back down: a glass break slowed into a groan, over the drift pulse.
        render(ffmpeg, "core_holds.ogg", [GLASS.format(4), PULSE, long], (
            f"[0:a]{tape(0.4)},{drift(0.25)}[groan];"
            f"[1:a]{tape(0.6)},lowpass=f=700,volume=0.8[floor];"
            "[groan][floor]amix=inputs=2:duration=longest:normalize=0[mix]"), 2, 0.45, 3.5, 1.4)


if __name__ == "__main__":
    main()
