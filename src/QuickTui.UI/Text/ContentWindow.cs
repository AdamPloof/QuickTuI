using System;
using QuickTui.UI.Helpers;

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
        // TODO: if the window resizes and the caret is no longer visible, then the origin
        // needs to move. My current thinking is to add back a HandleResize method that takes in
        // width, height, caret position and content. This would set the dimensions and call
        // HandleCaretMove to adjust the origin as needed.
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
            if (lineIdx >= content.LineCount()) {
                break;
            }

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
        int clampedLine = Numeric.Clamp(position.Line, 0, content.LineCount() - 1);
        TextPosition clampedPos = new TextPosition(
            clampedLine,
            Numeric.Clamp(position.Column, 0, content.LineLength(clampedLine))
        );

        if (CaretIsVisible(clampedPos)) {
            return;
        }

        int newLine;
        if (clampedPos.Line < _origin.Line) {
            // Line not visibible, moved down
            newLine = clampedPos.Line;
        } else if (clampedPos.Line > (_origin.Line + _height - 1)) {
            // Line not visibible, moved up
            newLine = clampedPos.Line - _height + 1;
        } else {
            // Line still visible
            newLine = _origin.Line;
        }

        int newColumn;
        if (clampedPos.Column < _origin.Column) {
            // Column not visible, moved left
            newColumn = clampedPos.Column;
        } else if (clampedPos.Column > (_origin.Column + _width)) {
            // Column not visible, moved right
            newColumn = clampedPos.Column - _width;
        } else {
            // Column still visible
            newColumn = _origin.Column;
        }

        _origin = new TextPosition(
            newLine,
            newColumn
        );
    }

    public void HandleResize(int width, int height, TextPosition position, ITextContent content) {
        _width = width;
        _height = height;
        HandleCaretMove(position, content);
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
