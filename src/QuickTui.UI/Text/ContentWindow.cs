using System;

namespace QuickTui.UI.Text;

/// <inheritdoc/>
public class ContentWindow : IContentWindow {
    private int _height;
    private int _width;
    private TextPosition _origin;

    public ContentWindow() {
        _height = 0;
        _width = 0;
        _origin = new TextPosition(0, 0);
    }

    /// <inheritdoc/>
    public IContentWindow SetDimensions(int width, int height) {
        _width = width;
        _height = height;

        return this;
    }

    /// <inheritdoc/>
    public IContentWindow SetOrigin(TextPosition origin) {
        _origin = origin;

        return this;
    }

    /// <inheritdoc/>
    public Cell[] ContentBuffer(ITextContent content) {
        Cell[] buffer = Cell.EmptyCells(_width * _height);
        if (_origin.Line >= content.LineCount()) {
            return buffer;   
        }

        int row = 0;
        for (int lineIdx = _origin.Line; lineIdx < (_origin.Line + _height); lineIdx++) {
            string line = content.Lines[lineIdx];
            if (_origin.Column >= line.Length) {
                row++;
                continue;
            }

            int visibleLength = Math.Min(_width, line.Length - _origin.Column);
            ReadOnlySpan<char> visible = line.AsSpan(_origin.Column, visibleLength);
            for (int col = 0; col < visible.Length; col++) {
                buffer[col + (row * _width)] = new Cell(visible[col]);
            }

            row++;
        }

        return buffer;
    }

    /// <inheritdoc/>
    public TextPosition GetRelativePosition(ITextCaret caret) {
        return new TextPosition(
            caret.Position.Line - _origin.Line,
            caret.Position.Column - _origin.Column
        );
    }

    /// <summary>
    /// Update the window's position in the content so that the caret remains visible.
    /// </summary>
    /// <remarks>
    /// The general idea here is to move the window's origin the minimum amount required so
    /// that the cursor remains visible.
    /// </remarks>
    /// <param name="position"></param>
    /// <param name="content"></param>
    public void HandleCaretMove(TextPosition position, ITextContent content) {
        if (CaretIsVisible(position)) {
            return;
        }

        int newLine;
        if (position.Line < _origin.Line) {
            // Line not visibible, moved down
            newLine = position.Line;
        } else if (position.Line > (_origin.Line + _height - 1)) {
            // Line not visibible, moved up
            newLine = position.Line - _height + 1;
        } else {
            // Line still visible
            newLine = _origin.Line;
        }

        int newColumn;
        if (position.Column < _origin.Column) {
            // Column not visible, moved left
            newColumn = position.Column;
        } else if (position.Column > (_origin.Column + _width - 1)) {
            // Column not visible, moved right
            newColumn = position.Column - _width + 1;
        } else {
            // Column still visible
            newColumn = _origin.Column;
        }

        _origin = new TextPosition(
            newLine,
            newColumn
        );
    }

    /// <inheritdoc/>
    public void HandleResize(int width, int height) {

    }

    private bool CaretIsVisible(TextPosition position) {
        if (position.Line < _origin.Line || position.Line > (_origin.Line + _height - 1)) {
            return false;
        }

        if (position.Column < _origin.Column || position.Column > (_origin.Column + _width - 1)) {
            return false;
        }

        return true;
    }
}
