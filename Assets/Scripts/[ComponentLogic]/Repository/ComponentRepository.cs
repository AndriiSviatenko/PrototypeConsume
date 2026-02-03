using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

public class ComponentRepository
{
    private readonly Dictionary<Type, IComponent> _components = new();

    private readonly List<ITickableComponent> _tickables = new();
    private readonly List<IFixedTickableComponent> _fixedTickables = new();
    private readonly List<ILateTickableComponent> _lateTickables = new();
    private readonly List<IPlayableComponent> _playables = new();
    private readonly List<IDestroyableComponent> _destroyables = new();

    public int Count => _components.Count;
    public bool TryGet<T>() where T : class, IComponent =>
        Get<T>() != null;
    public T Get<T>() where T : class, IComponent
    {
        return _components.TryGetValue(typeof(T), out var component)
            ? component as T
            : null;
    }

    public void Add<T>(T component) where T : IComponent
    {
        if (component == null || _components.ContainsKey(typeof(T))) return;

        _components.Add(typeof(T), component);
        CacheInterfaces(component);
    }

    public void ReAdd<T>(T component) where T : IComponent
    {
        if (component == null) return;

        var type = typeof(T);

        if (_components.TryGetValue(type, out var oldComponent))
        {
            if (oldComponent is IPlayableComponent playable)
                playable.Stop();

            UncacheInterfaces(oldComponent);

            if (oldComponent is IDestroyableComponent destroyable)
                destroyable.Destroy();

            _components[type] = component;
        }
        else
        {
            _components.Add(type, component);
        }

        CacheInterfaces(component);
    }


    public void PrintComponents()
    {
        foreach (var keyValue in _components)
        {
            Debug.Log($"[CR] Name {keyValue.Key.Name} Logic {keyValue.Value.GetType().Name}");
        }
    }

    private void CacheInterfaces(IComponent component)
    {
        if (component is ITickableComponent tickable && !_tickables.Contains(tickable))
            _tickables.Add(tickable);

        if (component is IFixedTickableComponent fixedTickable && !_fixedTickables.Contains(fixedTickable))
            _fixedTickables.Add(fixedTickable);

        if (component is ILateTickableComponent lateTickable && !_lateTickables.Contains(lateTickable))
            _lateTickables.Add(lateTickable);

        if (component is IPlayableComponent playable && !_playables.Contains(playable))
            _playables.Add(playable);

        if (component is IDestroyableComponent destroyable && !_destroyables.Contains(destroyable))
            _destroyables.Add(destroyable);
    }

    public void Remove<T>() where T : IComponent
    {
        if (!_components.TryGetValue(typeof(T), out var component)) return;

        UncacheInterfaces(component);
        if (component is IDestroyableComponent destroyable)
            destroyable.Destroy();

        _components.Remove(typeof(T));
    }

    private void UncacheInterfaces(IComponent component)
    {
        if (component is ITickableComponent tickable)
            _tickables.Remove(tickable);

        if (component is IFixedTickableComponent fixedTickable)
            _fixedTickables.Remove(fixedTickable);

        if (component is ILateTickableComponent lateTickable)
            _lateTickables.Remove(lateTickable);

        if (component is IPlayableComponent playable)
            _playables.Remove(playable);

        if (component is IDestroyableComponent destroyable)
            _destroyables.Remove(destroyable);
    }

    public void RemoveAll()
    {
        foreach (var component in _components.Values)
        {
            if (component is IPlayableComponent playable)
                playable.Stop();

            if (component is IDestroyableComponent destroyable)
                destroyable.Destroy();
        }

        _components.Clear();
        _tickables.Clear();
        _fixedTickables.Clear();
        _lateTickables.Clear();
        _playables.Clear();
        _destroyables.Clear();
    }

    public void Tick()
    {
        if (_tickables.Count == 0)
        {
            Debug.LogWarning("Немає компонентів для Tick");
            return;
        }

        var delta = Time.deltaTime;
        var snapshot = _tickables.Where(t => t != null).ToArray();

        foreach (var component in snapshot)
        {
            try
            {
                component.Tick(delta);
            }
            catch (Exception ex)
            {
                Debug.LogError($"ПОМИЛКА в {component.GetType().Name}: {ex}");
            }
        }
    }

    public void FixedTick()
    {
        if (_fixedTickables.Count == 0)
        {
            Debug.LogWarning("Немає компонентів для FixedTick");
            return;
        }

        var delta = Time.fixedDeltaTime;
        var snapshot = _fixedTickables.Where(t => t != null).ToArray();

        foreach (var component in snapshot)
        {
            try
            {
                component.FixedTick(delta);
            }
            catch (Exception ex)
            {
                Debug.LogError($"ПОМИЛКА в {component.GetType().Name}: {ex}");
            }
        }
    }

    public void LateTick()
    {
        if (_lateTickables.Count == 0)
        {
            Debug.LogWarning("Немає компонентів для LateTick");
            return;
        }

        var delta = Time.deltaTime;
        var snapshot = _lateTickables.Where(t => t != null).ToArray();

        foreach (var component in snapshot)
        {
            try
            {
                component.LateTick(delta);
            }
            catch (Exception ex)
            {
                Debug.LogError($"ПОМИЛКА в {component.GetType().Name}: {ex}");
            }
        }
    }

    public void Play()
    {
        var playablesSnapshot = _playables.ToArray();

        for (int i = 0; i < playablesSnapshot.Length; i++)
        {
            var playable = playablesSnapshot[i];
            if (playable == null)
            {
                Debug.LogWarning("[ComponentRepository] Playable component is null.");
                continue;
            }

            try
            {
                Debug.Log($"[ComponentRepository] Playing: {playable.GetType().Name}");
                playable.Play();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ComponentRepository] Error playing {playable.GetType().Name}: {ex}");
            }
        }
    }

    public void Stop()
    {
        var playablesSnapshot = _playables.ToArray();

        for (int i = 0; i < playablesSnapshot.Length; i++)
        {
            var playable = playablesSnapshot[i];
            if (playable == null)
            {
                Debug.LogWarning("[ComponentRepository] Playable component is null.");
                continue;
            }

            try
            {
                Debug.Log($"[ComponentRepository] Stopping: {playable.GetType().Name}");
                playable.Stop();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ComponentRepository] Error stopping {playable.GetType().Name}: {ex}");
            }
        }
    }
}