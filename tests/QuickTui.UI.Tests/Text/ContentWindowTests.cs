using System.Linq;

using QuickTui.UI;
using QuickTui.UI.Text;

namespace QuickTui.UI.Tests.Text;

public class ContentWindowBufferTests {
    private static readonly string baseStr = """
        abcdefghijklmnop
        qrstuvwxyz
        ABCDEFGHIJKLMNOP
        QRSTUVWXYZ
        0123456789
        """;

    private static Cell[] Cells(params string[] rows) {
        return rows
            .SelectMany(row => row.Select(val => new Cell(val)))
            .ToArray();
    }

    [Fact]
    public void WindowAtStartFullContent() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(16, 5);
        window.SetOrigin(new TextPosition(0, 0));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "abcdefghijklmnop",
            "qrstuvwxyz".PadRight(16),
            "ABCDEFGHIJKLMNOP",
            "QRSTUVWXYZ".PadRight(16),
            "0123456789".PadRight(16)
        );

        Assert.Equal(expected, buffer);
    }

    [Fact]
    public void WindowAtStartPartialContent() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(10, 4);
        window.SetOrigin(new TextPosition(0, 0));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "abcdefghij",
            "qrstuvwxyz",
            "ABCDEFGHIJ",
            "QRSTUVWXYZ"
        );

        Assert.Equal(expected, buffer);
    }

    [Fact]
    public void WindowMidPage() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(16, 3);
        window.SetOrigin(new TextPosition(1, 0));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "qrstuvwxyz".PadRight(16),
            "ABCDEFGHIJKLMNOP",
            "QRSTUVWXYZ".PadRight(16)
        );

        Assert.Equal(expected, buffer);
    }

    [Fact]
    public void WindowMidPageWideRows() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(1, 2));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "stuvwxyz".PadRight(10),
            "CDEFGHIJKL",
            "STUVWXYZ".PadRight(10)
        );

        Assert.Equal(expected, buffer);
    }

    [Fact]
    public void WindowTallerThanContent() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(16, 7);
        window.SetOrigin(new TextPosition(0, 0));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "abcdefghijklmnop",
            "qrstuvwxyz".PadRight(16),
            "ABCDEFGHIJKLMNOP",
            "QRSTUVWXYZ".PadRight(16),
            "0123456789".PadRight(16),
            " ".PadRight(16),
            " ".PadRight(16)
        );

        Assert.Equal(expected, buffer);
    }

    [Fact]
    public void WindowWiderThanContent() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        window.SetDimensions(20, 5);
        window.SetOrigin(new TextPosition(0, 0));

        Cell[] buffer = window.ContentBuffer(content);
        Cell[] expected = Cells(
            "abcdefghijklmnop".PadRight(20),
            "qrstuvwxyz".PadRight(20),
            "ABCDEFGHIJKLMNOP".PadRight(20),
            "QRSTUVWXYZ".PadRight(20),
            "0123456789".PadRight(20)
        );

        Assert.Equal(expected, buffer);
    }
}

public class ContentWindowCaretTests {
    private static readonly string baseStr = """
        abcdefghijklmnop
        qrstuvwxyz
        ABCDEFGHIJKLMNOP
        QRSTUVWXYZ
        0123456789
        """;

    [Fact]
    public void RelativePositionOriginAtStart() {
        ContentWindow window = new();
        window.SetDimensions(5, 5);
        window.SetOrigin(new TextPosition(0, 0));
        TextCaret absCaret = new TextCaret(new TextPosition(2, 2));
        TextPosition relPos = window.GetRelativePosition(absCaret);

        Assert.Equal(new TextPosition(2, 2), relPos);
    }

    [Fact]
    public void RelativePositionOriginInMiddle() {
        ContentWindow window = new();
        window.SetDimensions(5, 5);
        window.SetOrigin(new TextPosition(1, 2));
        TextCaret absCaret = new TextCaret(new TextPosition(2, 4));
        TextPosition relPos = window.GetRelativePosition(absCaret);

        Assert.Equal(new TextPosition(1, 2), relPos);
    }

    [Fact]
    public void RelativePositionOriginAtEnd() {
        ContentWindow window = new();
        window.SetDimensions(5, 5);
        window.SetOrigin(new TextPosition(3, 3));
        TextCaret absCaret = new TextCaret(new TextPosition(7, 6));
        TextPosition relPos = window.GetRelativePosition(absCaret);

        Assert.Equal(new TextPosition(4, 3), relPos);
    }

    [Fact]
    public void CaretMoveHorizontalWindowDoesNotMove() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(0, 10);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            abcdefghij
            qrstuvwxyz
            ABCDEFGHIJ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 10), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveVerticalWindowDoesNotMove() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(2, 10);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            abcdefghij
            qrstuvwxyz
            ABCDEFGHIJ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(2, 10), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveDownOneLine() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(3, 4);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            qrstuvwxyz
            ABCDEFGHIJ
            QRSTUVWXYZ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(2, 4), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveUpOneLine() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 4);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(2, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            qrstuvwxyz
            ABCDEFGHIJ
            QRSTUVWXYZ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 4), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveRightOneColumn() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(0, 11);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            bcdefghijk
            rstuvwxyz
            BCDEFGHIJK
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 10), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveLeftOneColumn() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 1);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(1, 2));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            rstuvwxyz
            BCDEFGHIJK
            RSTUVWXYZ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 0), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveDownMultipleLines() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(4, 4);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            ABCDEFGHIJ
            QRSTUVWXYZ
            0123456789
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(2, 4), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveUpMultipleLines() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(0, 4);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(2, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            abcdefghij
            qrstuvwxyz
            ABCDEFGHIJ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 4), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveRightMultipleColumns() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(2, 15);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(1, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            vwxyz
            FGHIJKLMNO
            VWXYZ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 10), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveLeftMultipleColumns() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 1);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(1, 4));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            rstuvwxyz
            BCDEFGHIJK
            RSTUVWXYZ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 0), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveDiagonalRight() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(3, 8);
        window.SetDimensions(5, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            tuvwx
            DEFGH
            TUVWX
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(2, 5), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretMoveDiagonalLeft() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(0, 1);
        window.SetDimensions(5, 3);
        window.SetOrigin(new TextPosition(2, 3));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            bcdef
            rstuv
            BCDEF
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(0, 0), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretPreventsMovePastEndUp() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(100, 0);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            ABCDEFGHIJ
            QRSTUVWXYZ
            0123456789
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextPosition expectedPosition = new TextPosition(2, 0);
        TextCaret caret = new(new TextPosition(4, 0));

        Assert.Equal(expectedPosition, window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretPreventsMovePastEndRight() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(0, 100);
        window.SetDimensions(5, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            lmnop
            
            LMNOP
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 3);
        TextPosition expectedPosition = new TextPosition(0, 5);
        TextCaret caret = new(new TextPosition(0, 16));

        Assert.Equal(expectedPosition, window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void CaretPreventsMovePastEndDiagonal() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(100, 100);
        window.SetDimensions(5, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleCaretMove(caretPosition, content);

        string expectedContent = """
            FGHIJ
            VWXYZ
            56789
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 3);
        TextPosition expectedPosition = new TextPosition(2, 5);
        TextCaret caret = new(new TextPosition(4, 10));

        Assert.Equal(expectedPosition, window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }
}

public class ContentWindowResizeTests {
    private static readonly string baseStr = """
        abcdefghijklmnop
        qrstuvwxyz
        ABCDEFGHIJKLMNOP
        QRSTUVWXYZ
        0123456789
        """;

    [Fact]
    public void ResizeWindowSmallerCaretStillVisible() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 1);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleResize(5, 2, caretPosition, content);

        string expectedContent = """
            abcde
            qrstu
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 2);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 1), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void ResizeWindowLargerCaretStillVisible() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 1);
        window.SetDimensions(5, 2);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleResize(10, 3, caretPosition, content);

        string expectedContent = """
            abcdefghij
            qrstuvwxyz
            ABCDEFGHIJ
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 10, 3);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 1), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void ResizeWindowMoveToCaretRight() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(1, 8);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleResize(5, 2, caretPosition, content);

        string expectedContent = """
            defgh
            tuvwx
            DEFGH
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 2);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 5), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void ResizeWindowMoveToCaretDown() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(2, 1);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleResize(5, 2, caretPosition, content);

        string expectedContent = """
            qrstu
            ABCDE
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 2);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 1), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }

    [Fact]
    public void ResizeWindowMoveToCaretDiagonal() {
        TextContent content = new(baseStr);
        ContentWindow window = new();
        TextPosition caretPosition = new TextPosition(2, 8);
        window.SetDimensions(10, 3);
        window.SetOrigin(new TextPosition(0, 0));
        window.HandleResize(5, 2, caretPosition, content);

        string expectedContent = """
            tuvwx
            DEFGH
            """;
        Cell[] expectedBuffer = TextBuffer.FromString(expectedContent, 5, 2);
        TextCaret caret = new(caretPosition);

        Assert.Equal(new TextPosition(1, 5), window.GetRelativePosition(caret));
        Assert.Equal(expectedBuffer, window.ContentBuffer(content));
    }
}
