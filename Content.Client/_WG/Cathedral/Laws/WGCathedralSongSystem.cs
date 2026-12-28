using Content.Client._WG.Cathedral.Feasts;
using Content.Client._WG.Cathedral.Procession;
using Content.Client._WG.CodaSong;
using Content.Client.Audio;
using Content.Shared._WG.Cathedral.Land;
using Content.Shared._WG.Cathedral.Laws;
using Content.Shared._WG.Cathedral.Music;
using Content.Shared._WG.Cathedral.Nave;
using Content.Shared._WG.Lattice;
using Content.Shared.CCVar;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Client.ResourceManagement;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Configuration;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Client._WG.Cathedral.Laws;

/// <summary>
/// The song of the Shard as a visitor hears it: the setting that is being sung, at the bar it has come to, with the
/// voices of the place they stand in, and without their own.
/// </summary>
public sealed partial class WGCathedralSongSystem : EntitySystem
{
    /// <summary>Loudest any stem is, in decibels, and the volume at which it isn't heard.</summary>
    private const float Loudest = -6f, Silent = -60f;

    /// <summary>Seconds a voice takes to come up or fall away as the listener goes from place to place.</summary>
    private const float Cross = 2.5f;

    /// <summary>Seconds between two stems being read for the first time, so that no frame has to read more than one.</summary>
    private const float ReadEvery = 0.4f;

    private static readonly string[] Settings = { "first", "second", "third" };
    private static readonly string[] Names = { "soprano", "alto", "tenor", "bass", "profondo", "organ", "road", "wrath" };

    [Dependency] private ContentAudioSystem _music = default!;
    [Dependency] private IConfigurationManager _config = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private IResourceCache _cache = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private WGCathedralFeastSystem _feasts = default!;
    [Dependency] private WGCathedralHymnSystem _hymn = default!;
    [Dependency] private WGCodaSongSystem _coda = default!;

    private readonly EntityUid?[] _stems = new EntityUid?[WGCathedralSong.Stems];
    private readonly float[] _gains = new float[WGCathedralSong.Stems];
    private readonly float[] _asked = new float[WGCathedralSong.Stems];
    private readonly HashSet<string> _read = new();
    private int _setting = -1;
    private long _turn = -1;
    private float _volume = 1f;
    private float _hush = 1f;

    /// <summary>Seconds since the alarm was rung.</summary>
    private float _rung;
    private TimeSpan _nextRead;

    /// <inheritdoc/>
    public override void Initialize()
    {
        base.Initialize();
        Subs.CVar(_config, CCVars.AmbientMusicVolume, value => _volume = value, true);
    }

    /// <inheritdoc/>
    public override void Shutdown()
    {
        base.Shutdown();
        Stop();
    }

    /// <inheritdoc/>
    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);
        if (_player.LocalEntity is not { } me || !TryComp(me, out TransformComponent? xform) || !TryComp<WGCathedralLayerComponent>(xform.MapUid, out var layer))
        {
            if (_coda.Yields)
            {
                _coda.Yields = false;
                Stop();
            }

            return;
        }

        // Here there is one song, and everybody hears the same of it.
        _coda.Yields = true;
        _coda.Commands = layer.Alarm;
        var now = _timing.CurTime;
        var (setting, into) = WGCathedralSong.At(now);
        var turn = (long) Math.Floor(now.TotalSeconds / WGCathedralSong.Length);
        if (_turn != turn)
        {
            Stop();
            _turn = turn;
            _setting = setting;
        }

        Start(layer, into, now);
        // The next setting is read while everything stands still for the bell.
        if (into > WGCathedralSong.Length - (WGCathedralBreath.Length - WGCathedralBreath.Stroke))
            Read(layer, (setting + 1) % Settings.Length, now);

        Mix(me, layer, (_transform.GetWorldPosition(xform) - layer.Centre).Length(), now, frameTime);
    }

    private static string Path(int setting, int stem) => $"/Audio/_WG/Cathedral/Office/{Settings[setting]}/{Names[stem]}.ogg";

    /// <summary>Whether a stem is wanted: the one for the alarm is neither read nor played until it is rung.</summary>
    private static bool Wanted(WGCathedralLayerComponent layer, int stem) => stem != (int) WGSongStem.Wrath || layer.Alarm;

    /// <summary>Brings in the stems that aren't sounding yet, each at the bar the others have come to.</summary>
    private void Start(WGCathedralLayerComponent layer, double into, TimeSpan now)
    {
        for (var i = 0; i < _stems.Length; i++)
        {
            if (_stems[i] != null || !Wanted(layer, i))
                continue;

            var path = Path(_setting, i);
            if (!_read.Contains(path))
            {
                if (now < _nextRead)
                    return;

                _nextRead = now + TimeSpan.FromSeconds(ReadEvery);
                _cache.GetResource<AudioResource>(path);
                _read.Add(path);
                return;
            }

            _gains[i] = 0f;
            var param = AudioParams.Default.WithVolume(Silent).WithPlayOffset((float) into);
            _stems[i] = _audio.PlayGlobal(new SoundPathSpecifier(path), Filter.Local(), false, param)?.Entity;
        }
    }

    private void Read(WGCathedralLayerComponent layer, int setting, TimeSpan now)
    {
        for (var i = 0; i < Names.Length && now >= _nextRead; i++)
        {
            var path = Path(setting, i);
            if (!Wanted(layer, i) || !_read.Add(path))
                continue;

            _nextRead = now + TimeSpan.FromSeconds(ReadEvery);
            _cache.GetResource<AudioResource>(path);
        }
    }

    private void Mix(EntityUid me, WGCathedralLayerComponent layer, float distance, TimeSpan now, float frameTime)
    {
        var gains = _asked;
        var place = CompOrNull<WGCathedralPlaceComponent>(me);
        var where = place?.Place ?? (layer.Under ? WGCathedralPlace.Crypts : layer.Ground ? WGCathedralPlace.Fields : WGCathedralPlace.Steeple);
        WGCathedralSong.Levels(gains, where, place?.Index ?? 1, distance, layer.Filled, layer.Silent, layer.Alarm);
        if (!layer.Alarm)
            Speakers(me, gains);

        _rung = layer.Alarm ? _rung + frameTime : 0f;
        if (_rung < WGCathedralSong.Bare)
            gains[(int) WGSongStem.Wrath] = 0f;
        if (place?.Part is { } part)
        {
            // Whoever comes in with it hears it whole, for as long as it is theirs.
            var sings = CompOrNull<WGNaveVisitorComponent>(me)?.Hummed == WGCathedralBreath.Count(now) && WGCathedralBreath.Turn(now) == part;
            var heard = sings ? 1f : WGCathedralSong.Missing(Drift(me));
            gains[(int) part] *= heard;
            if (part == WGSongPart.Bass)
                gains[(int) WGSongStem.Profondo] *= 0.25f + 0.75f * heard;
        }

        // Nothing is sung while the bell is held; the stems go on unheard, so that they are still together after it.
        _hush = Math.Clamp(_hush + (layer.Still || layer.Held(now) || _feasts.On?.Mute == true ? -frameTime / 0.25f : frameTime / 0.6f), 0f, 1f);
        // It sits back under a fight's music, unless it is the alarm, and gives way to an internet sound or a mute.
        var held = _music.WgMusicHeldElsewhere ? 0f : _music.WgCombatMusicPlaying && !layer.Alarm ? 0.35f : 1f;
        for (var i = 0; i < _stems.Length; i++)
        {
            if (_stems[i] is not { } stem)
                continue;

            var cross = layer.Alarm ? WGCathedralSong.BreaksOff : Cross;
            _gains[i] += Math.Clamp(gains[i] - _gains[i], -frameTime / cross, frameTime / cross);
            var gain = _gains[i] * _hush * (1f - _hymn.Amount) * held * _volume;
            _audio.SetVolume(stem, gain <= 0.001f ? Silent : Loudest + 20f * MathF.Log10(gain));
        }
    }

    /// <summary>A speaker that was brought here sings with everyone: the voice of the roads and the men under it, louder the nearer it is.</summary>
    private void Speakers(EntityUid me, float[] gains)
    {
        var at = _transform.GetMapCoordinates(me);
        var near = 0f;
        var speakers = EntityQueryEnumerator<WGAgreedSpeakerComponent, TransformComponent>();
        while (speakers.MoveNext(out _, out _, out var xform))
        {
            if (xform.MapID == at.MapId)
                near = Math.Max(near, 1f - (_transform.GetWorldPosition(xform) - at.Position).Length() / WGAgreedSpeakerComponent.Range);
        }

        if (near <= 0f)
            return;

        gains[(int) WGSongStem.Road] = Math.Max(gains[(int) WGSongStem.Road], near);
        gains[(int) WGSongStem.Bass] = Math.Max(gains[(int) WGSongStem.Bass], near * 0.6f);
    }

    /// <summary>The Drift a listener feels, in the steps the client is told it in.</summary>
    private float Drift(EntityUid me)
    {
        return TryComp<WGDriftComponent>(me, out var mind) ? Math.Max(Math.Max(mind.Level, mind.MindLevel), mind.FeltLevel) * WGDriftComponent.LevelStep : 0f;
    }

    private void Stop()
    {
        for (var i = 0; i < _stems.Length; i++)
        {
            _audio.Stop(_stems[i]);
            _stems[i] = null;
            _gains[i] = 0f;
        }

        _turn = -1;
    }
}
