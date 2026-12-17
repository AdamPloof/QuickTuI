using System;

namespace QuickTui.UI.Events;

/// <summary>
/// A Signal is an event passed between two components/widgets.
/// </summary>
/// <typeparam name="T"></typeparam>
public interface ISignal<T> {
    /// <summary>
    /// Add a new action that this signal will be passed to when emited.
    /// </summary>
    /// <param name="slot"></param>
    /// <returns></returns>
    IDisposable Connect(Action<T> slot);
}