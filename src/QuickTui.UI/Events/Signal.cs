using System;
using System.Collections.Generic;

namespace QuickTui.UI.Events;

/// <inheritdoc/>
public sealed class Signal<T> : ISignal<T> {
    private readonly List<Action<T>> _slots = [];

    public IDisposable Connect(Action<T> slot) {
        _slots.Add(slot);
        return new Connection(() => _slots.Remove(slot));
    }

    public void Emit(T value) {
        foreach (Action<T> slot in _slots.ToArray()) {
            slot(value);
        }
    }

    private sealed class Connection : IDisposable {
        private Action? _disconnect;

        public Connection(Action disconnect) {
            _disconnect = disconnect;
        }

        public void Dispose() {
            _disconnect?.Invoke();
            _disconnect = null;
        }
    }
}
