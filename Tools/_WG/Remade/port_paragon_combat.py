#!/usr/bin/env python3
"""Ports Paragon Moon's blade, bite, fracture and dismemberment sounds into `Resources/Audio/_WG/Remade/combat`.

    python Tools/_WG/Remade/port_paragon_combat.py [--paragon C:/Users/mxz/Documents/GitHub/Paragon-Moon]

The Remade hit, bite, pin and tear with these instead of the stock slash, pierce and bite. Every file is downmixed to
mono (they all play from a place, and a Debug client asserts on a placed stereo source), resampled to 44.1 kHz and
levelled: its mean is brought towards TARGET_MEAN by at most MAX_CUT down or MAX_BOOST up, under a soft limiter, and
then backed off towards PEAK_CEILING on the encoded file, so none reaches full scale. Nothing else is done to the sound. Reruns overwrite
the folder's files and rewrite its `attributions.yml`. Needs ffmpeg with libvorbis. port_assets.py wipes the whole
Remade audio folder: rerun this after it.
"""
from __future__ import annotations

import argparse
import re
import subprocess
from pathlib import Path

REPO = Path(__file__).resolve().parents[3]
OUT = REPO / "Resources/Audio/_WG/Remade/combat"
SOURCE_URL = "https://github.com/Endless-Seas/Paragon-Moon"

TARGET_MEAN = -15.0
MAX_CUT = 6.0
MAX_BOOST = 5.0
PEAK_CEILING = -1.0

# Output name -> path under Paragon's sound folder. The names say what the Remade do with them.
SOUNDS: dict[str, str] = {
    # Claws opening someone up.
    "claw_1": "combat/hits/bladed/genslash (1).ogg",
    "claw_2": "combat/hits/bladed/genslash (2).ogg",
    "claw_3": "combat/hits/bladed/genslash (3).ogg",
    "claw_4": "combat/hits/bladed/largeslash (1).ogg",
    "claw_5": "combat/hits/bladed/largeslash (2).ogg",
    "claw_6": "combat/hits/bladed/largeslash (3).ogg",
    "claw_7": "combat/hits/bladed/smallslash (1).ogg",
    "claw_8": "combat/hits/bladed/smallslash (2).ogg",
    "claw_9": "combat/hits/bladed/smallslash (3).ogg",
    # A blade, tail or proboscis going in.
    "stab_1": "combat/hits/bladed/genstab (1).ogg",
    "stab_2": "combat/hits/bladed/genstab (2).ogg",
    "stab_3": "combat/hits/bladed/genstab (3).ogg",
    "stab_4": "combat/hits/bladed/genthrust (1).ogg",
    "stab_5": "combat/hits/bladed/genthrust (2).ogg",
    # A limb lodging in someone, for an impale.
    "stuck": "combat/newstuck.ogg",
    # Teeth in flesh.
    "bite_1": "gore/flesh_eat_01.ogg",
    "bite_2": "gore/flesh_eat_02.ogg",
    "bite_3": "gore/flesh_eat_03.ogg",
    "bite_4": "gore/flesh_eat_04.ogg",
    "bite_5": "gore/flesh_eat_05.ogg",
    "bite_6": "gore/flesh_eat_06.ogg",
    # A limb coming off.
    "tear_1": "combat/dismemberment/dismem (1).ogg",
    "tear_2": "combat/dismemberment/dismem (2).ogg",
    "tear_3": "combat/dismemberment/dismem (3).ogg",
    "tear_4": "combat/dismemberment/dismem (5).ogg",
    "tear_5": "combat/dismemberment/dismem (6).ogg",
    "tear_6": "combat/dismemberment/grievous-behead.ogg",
    # A limb pulled back out of someone. The owner tried flesh_rem, flesh_rem2 and rend_hit beside it: only this one fits.
    "rip": "combat/wound_tear.ogg",
    # A body hitting a body at a run: a blow and a dry crack.
    "slam_1": "combat/hits/kick/kick.ogg",
    "slam_2": "combat/hits/kick/stomp.ogg",
    "slam_3": "combat/fracture/fracturedry (1).ogg",
    "slam_4": "combat/fracture/fracturedry (2).ogg",
    "slam_5": "combat/fracture/fracturedry (3).ogg",
    # The big ones landing a hit: bone giving way, wet.
    "crush_1": "combat/fracture/headcrush (1).ogg",
    "crush_2": "combat/fracture/headcrush (2).ogg",
    "crush_3": "combat/fracture/headcrush (3).ogg",
    "crush_4": "combat/fracture/headcrush (4).ogg",
    "crush_5": "combat/fracture/fracturewet (1).ogg",
    "crush_6": "combat/fracture/fracturewet (2).ogg",
    "crush_7": "combat/fracture/fracturewet (3).ogg",
}


def levels(src: Path) -> tuple[float, float]:
    """A file's mean and peak volume in dB."""
    out = subprocess.run(["ffmpeg", "-v", "info", "-i", str(src), "-ac", "1", "-af", "volumedetect", "-f", "null", "-"],
                         capture_output=True, text=True, check=True).stderr
    mean = float(re.search(r"mean_volume: (-?[\d.]+) dB", out).group(1))
    peak = float(re.search(r"max_volume: (-?[\d.]+) dB", out).group(1))
    return mean, peak


def convert(src: Path, dst: Path) -> float:
    """Writes the levelled mono copy. Returns the gain applied, in dB."""
    mean, _ = levels(src)
    gain = max(-MAX_CUT, min(MAX_BOOST, TARGET_MEAN - mean))
    # The encoder puts back some of a sharp attack the limiter took off, so the encoded file is measured and the
    # gain backed off until its peak clears PEAK_CEILING.
    for _ in range(4):
        # Mono first: left to the encoder, the downmix comes after the limiter and adds up to 3 dB back.
        chain = f"aformat=channel_layouts=mono,aresample=44100,volume={gain:.1f}dB,alimiter=limit=0.7:attack=2:release=40:level=false"
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(src), "-af", chain,
                        "-c:a", "libvorbis", "-q:a", "5", "-map_metadata", "-1", str(dst)], check=True)
        over = peak(dst) - PEAK_CEILING
        if over <= 0.0:
            break

        gain -= over + 0.3

    return gain


def peak(path: Path) -> float:
    """A file's true decoded peak in dB, which can pass full scale."""
    out = subprocess.run(["ffmpeg", "-v", "info", "-i", str(path), "-af", "astats=metadata=0", "-f", "null", "-"],
                         capture_output=True, text=True, check=True).stderr
    return max(float(value) for value in re.findall(r"Peak level dB: (-?[\d.]+)", out))


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--paragon", default="C:/Users/mxz/Documents/GitHub/Paragon-Moon")
    args = parser.parse_args()

    paragon = Path(args.paragon)
    sounds = paragon / "sound"
    commit = subprocess.run(["git", "-C", str(paragon), "rev-parse", "HEAD"], capture_output=True, text=True, check=True).stdout.strip()

    OUT.mkdir(parents=True, exist_ok=True)
    # Sounds dropped from the list go, so the folder holds what the list says and nothing else.
    for stale in OUT.glob("*.ogg"):
        if stale.stem not in SOUNDS:
            try:
                stale.unlink()
            except PermissionError:
                print(f"couldn't remove {stale.name}: it is open somewhere. Close it and rerun.")

    entries = []
    for name, rel in SOUNDS.items():
        src = sounds / rel
        if not src.is_file():
            raise SystemExit(f"missing in Paragon Moon: sound/{rel}")

        gain = convert(src, OUT / f"{name}.ogg")
        print(f"{name}.ogg  <- sound/{rel}  ({gain:+.1f} dB)")
        entries.append(
            f'- files: ["{name}.ogg"]\n'
            f'  license: "CC-BY-SA-3.0"\n'
            f'  copyright: "Roguetown sound as carried by Paragon Moon (sound/{rel} at {commit[:10]}), original author not recorded there. Downmixed to mono and levelled."\n'
            f'  source: "{SOURCE_URL}"\n')

    header = "# Written by Tools/_WG/Remade/port_paragon_combat.py. Don't edit by hand.\n\n"
    (OUT / "attributions.yml").write_text(header + "\n".join(entries), encoding="utf-8", newline="\r\n")
    print(f"{len(entries)} sounds in {OUT.relative_to(REPO)}")


if __name__ == "__main__":
    main()
