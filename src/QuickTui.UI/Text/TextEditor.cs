using System;
using System.Drawing;
using System.Diagnostics;

using QuickTui.UI.Events;

namespace QuickTui.UI.Text;

/// <inheritdoc/>
public class TextEditor : ITextEditor {
    private ITextContent _content;
    private ITextCaret _caret;
    private IContentWindow _window;

    public TextEditor(ITextContent content, ITextCaret caret, IContentWindow window) {
        _content = content;
        _caret = caret;
        _window = window;

        if (_content.LineCount() == 0) {
            _content.Lines.Add("");
        }
    }

    public Cell[] ContentBuffer() {
        return _window.ContentBuffer(_content);
    }
    
    public Cursor GetCursor() {
        TextPosition relativePos = _window.GetRelativePosition(_caret);

        return new Cursor() {
            Position = new Point(relativePos.Column, relativePos.Line)
        };
    }

    public void HandleInput(UiEvent uiEvent) {
        TextPosition prevPosition = _caret.Position;
        TextPosition newPosition = uiEvent switch {
            TextInputEvent e => _content.Insert(e.Text, _caret.Position),
            KeyEvent e => HandleKeyEvent(e),
            ResizeEvent e => HandleResize(e),
            _ => throw new NotSupportedException(
                $"Cannot parse event of type {uiEvent.GetType()} to EditorCommand"
            )
        };

        if (newPosition != _caret.Position) {
            _caret.MoveTo(newPosition, _content);
        }

        if (prevPosition != _caret.Position) {
            _window.HandleCaretMove(_caret.Position, _content);
        }

        uiEvent.MarkHandled();
    }

    private TextPosition HandleKeyEvent(KeyEvent keyEvent) {
        // TODO: It be nice if there was a more reliable way to keep TextCaret and TextContent
        //       in sync. Maybe a signal/slot?
        TextPosition newPosition;
        switch (keyEvent.Key) {
            case ConsoleKey.Backspace:
                newPosition = _content.Backspace(1, _caret.Position);
                break;
            case ConsoleKey.Delete:
                newPosition = _content.Delete(1, _caret.Position);
                break;
            case ConsoleKey.Enter:
                newPosition = _content.InsertLineBreak(_caret.Position);
                break;
            case ConsoleKey.LeftArrow:
                if (keyEvent.Modifiers.HasFlag(ConsoleModifiers.Alt)) {
                    newPosition = _caret.MovePreviousWord(_content);
                } else {
                    newPosition = _caret.MoveLeft(_content);
                }
                break;
            case ConsoleKey.RightArrow:
                if (keyEvent.Modifiers.HasFlag(ConsoleModifiers.Alt)) {
                    newPosition = _caret.MoveNextWord(_content);
                } else {
                    newPosition = _caret.MoveRight(_content);
                }
                break;
            case ConsoleKey.DownArrow:
                // TODO: this is platform specific behavior (mac)
                if (keyEvent.Modifiers.HasFlag(ConsoleModifiers.Control)) {
                    newPosition = _caret.MoveToEnd(_content);
                } else {
                    newPosition = _caret.MoveDown(_content);
                }
                break;
            case ConsoleKey.UpArrow:
                // TODO: this is platform specific behavior (mac)
                if (keyEvent.Modifiers.HasFlag(ConsoleModifiers.Control)) {
                    newPosition = _caret.MoveToStart(_content);
                } else {
                    newPosition = _caret.MoveUp(_content);
                }
                break;
            case ConsoleKey.PageDown:
                newPosition = _caret.MovePageDown(_content);
                break;
            case ConsoleKey.PageUp:
                newPosition = _caret.MovePageUp(_content);
                break;
            case ConsoleKey.End:
                newPosition = _caret.MoveToLineEnd(_content);
                break;
            case ConsoleKey.Home:
                newPosition = _caret.MoveToLineStart(_content);
                break;
            default:
                throw new NotSupportedException(
                    $"Unsupported KeyEvent cannot be convert to EditorCommand. Key: {keyEvent.Key}"
                );
        }

        return newPosition;
    }
    
    private TextPosition HandleResize(ResizeEvent resizeEvent) {
        _window.HandleResize(resizeEvent.Width, resizeEvent.Height, _caret.Position, _content);

        return _caret.Position;
    }
}
