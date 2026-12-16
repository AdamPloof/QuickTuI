namespace QuickTui.UI.Text;

/// <summary>
/// IContentWindow is responseible for presenting the visible slice of
/// TextContent based on the dimensions available to an ITextEditor.
/// </summary>
public interface IContentWindow {
    /// <summary>
    /// Set the dimension of the window
    /// </summary>
    /// <returns></returns>
    public IContentWindow SetDimensions(int width, int height);

    /// <summary>
    /// Set the origin, aka the top left corner of the window.
    /// </summary>
    /// <param name="origin"></param>
    /// <returns></returns>
    public IContentWindow SetOrigin(TextPosition origin);

    /// <summary>
    /// Get visible content as a cell buffer.
    /// </summary>
    /// <returns></returns>
    public Cell[] ContentBuffer(ITextContent content);

    /// <summary>
    /// Get the caret position relative to its location in the IContentWindow.
    /// </summary>
    /// <returns></returns>
    public TextPosition GetRelativePosition(ITextCaret caret);

    /// <summary>
    /// Update the window's position in the content so that the caret remains visible.
    /// </summary>
    /// <param name="newPosition"></param>
    /// <param name="content"></param>
    public void HandleCaretMove(TextPosition position, ITextContent content);

    /// <summary>
    /// Update the dimensions of the window on resizing terminal window or the widget.
    /// </summary>
    /// <remarks>
    /// Ensures that the cursor is still visible after the content window is resized.
    /// <remarks>
    /// <param name="width"></param>
    /// <param name="height"></param>
    public void HandleResize(int width, int height, TextPosition position, ITextContent content);
}
