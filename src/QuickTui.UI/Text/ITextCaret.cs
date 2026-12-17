namespace QuickTui.UI.Text;

/// <summary>
/// ITextCaret is responsible for managaing the cursor position within a TextEditor's content. 
/// </summary>
public interface ITextCaret {
    /// <summary>
    /// The current position in the content.
    /// </summary>
    public TextPosition Position { get; }
    
    /// <summary>
    /// Move caret to arbitrary position. If the position is outside of the
    /// content range, it is clamped (e.g. end of line, last line, etc.)
    /// </summary>
    /// <param name="position"></param>
    /// <param name="content"></param>
    public TextPosition MoveTo(TextPosition position, ITextContent content);

    /// <summary>
    /// Move one character left
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveLeft(ITextContent content);

    /// <summary>
    /// Move one character right
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveRight(ITextContent content);

    /// <summary>
    /// Move up one line, preferred column or fallback to line end.
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveUp(ITextContent content);

    /// <summary>
    /// Move down one line, preferred column or fallback to line end.
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveDown(ITextContent content);

    /// <summary>
    /// Move on number of lines visible on page up from current position
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MovePageUp(ITextContent content);

    /// <summary>
    /// Move on number of lines visible on page down from current position
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MovePageDown(ITextContent content);

    /// <summary>
    /// Move to end of current word or end of next word if already at end of word.
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveNextWord(ITextContent content);

    /// <summary>
    /// Move to start of current word or start of previous word if already at start of word.
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MovePreviousWord(ITextContent content);

    /// <summary>
    /// Move to the first column of the current line
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveToLineStart(ITextContent content);

    /// <summary>
    /// Move to the last column of the current line
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveToLineEnd(ITextContent content);

    /// <summary>
    /// Move to the first line, first column
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveToStart(ITextContent content);

    /// <summary>
    /// Move to the last line, last column
    /// </summary>
    /// <param name="content"></param>
    public TextPosition MoveToEnd(ITextContent content);
}
