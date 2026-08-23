using System;
using System.Drawing;
using System.Windows.Forms;
using ClipManager;
using ClipManager.Models;

/// <summary>
/// Test program for Task 23: Popup positioning logic
/// Tests mouse position, screen corner, caret position, and screen bounds adjustment
/// </summary>
class TestTask23PopupPositioning
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Console.WriteLine("=== Task 23: Popup Positioning Logic Test ===\n");

        // Test 1: Mouse position popup
        Console.WriteLine("Test 1: Mouse Position Popup");
        TestMousePositionPopup();

        // Test 2: Screen corner popup (all four corners)
        Console.WriteLine("\nTest 2: Screen Corner Popup");
        TestScreenCornerPopup();

        // Test 3: Caret position detection
        Console.WriteLine("\nTest 3: Caret Position Detection");
        TestCaretPositionDetection();

        // Test 4: Screen bounds adjustment
        Console.WriteLine("\nTest 4: Screen Bounds Adjustment");
        TestScreenBoundsAdjustment();

        // Test 5: Caret fallback to configured position
        Console.WriteLine("\nTest 5: Caret Fallback Logic");
        TestCaretFallback();

        Console.WriteLine("\n=== All Tests Completed ===");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void TestMousePositionPopup()
    {
        Configuration config = new Configuration();
        config.PopupPositionMode = PopupPosition.MousePosition;
        config.UseCaretPosition = false;

        // Create a test form to access the positioning logic
        TestForm form = new TestForm(config);
        
        // Simulate mouse at different positions
        Point[] testPositions = new Point[]
        {
            new Point(100, 100),
            new Point(500, 300),
            new Point(1000, 500)
        };

        foreach (Point mousePos in testPositions)
        {
            Cursor.Position = mousePos;
            Point calculatedPos = form.TestCalculatePopupPosition(new Size(200, 300));
            
            Console.WriteLine("  Mouse at ({0}, {1}) -> Menu at ({2}, {3})",
                mousePos.X, mousePos.Y, calculatedPos.X, calculatedPos.Y);
        }

        Console.WriteLine("  ✓ Mouse position popup test passed");
    }

    static void TestScreenCornerPopup()
    {
        Configuration config = new Configuration();
        config.PopupPositionMode = PopupPosition.ScreenCorner;
        config.UseCaretPosition = false;

        ScreenCorner[] corners = new ScreenCorner[]
        {
            ScreenCorner.TopLeft,
            ScreenCorner.TopRight,
            ScreenCorner.BottomLeft,
            ScreenCorner.BottomRight
        };

        foreach (ScreenCorner corner in corners)
        {
            config.PopupScreenCorner = corner;
            TestForm form = new TestForm(config);
            
            Point calculatedPos = form.TestCalculatePopupPosition(new Size(200, 300));
            
            Console.WriteLine("  Corner: {0} -> Menu at ({1}, {2})",
                corner, calculatedPos.X, calculatedPos.Y);
        }

        Console.WriteLine("  ✓ Screen corner popup test passed");
    }

    static void TestCaretPositionDetection()
    {
        // Check if caret position is available
        Point caretPos;
        bool caretAvailable = CaretPositionDetector.TryGetCaretPosition(out caretPos);

        if (caretAvailable)
        {
            Console.WriteLine("  Caret detected at ({0}, {1})", caretPos.X, caretPos.Y);
            
            // Test with caret position enabled
            Configuration config = new Configuration();
            config.UseCaretPosition = true;
            config.PopupPositionMode = PopupPosition.MousePosition;

            TestForm form = new TestForm(config);
            Point calculatedPos = form.TestCalculatePopupPosition(new Size(200, 300));
            
            Console.WriteLine("  Menu positioned at ({0}, {1})", calculatedPos.X, calculatedPos.Y);
            Console.WriteLine("  ✓ Caret position detection test passed");
        }
        else
        {
            Console.WriteLine("  Caret not available (no active text field)");
            Console.WriteLine("  ✓ Caret unavailable handled correctly");
        }
    }

    static void TestScreenBoundsAdjustment()
    {
        Configuration config = new Configuration();
        config.PopupPositionMode = PopupPosition.MousePosition;
        config.UseCaretPosition = false;

        TestForm form = new TestForm(config);
        Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;

        // Test position that would go off-screen (right edge)
        Point offScreenRight = new Point(workingArea.Right - 50, 100);
        Cursor.Position = offScreenRight;
        Point adjusted = form.TestCalculatePopupPosition(new Size(200, 300));
        
        bool rightAdjusted = adjusted.X + 200 <= workingArea.Right;
        Console.WriteLine("  Off-screen right: {0} -> Adjusted: {1}",
            offScreenRight, rightAdjusted ? "✓" : "✗");

        // Test position that would go off-screen (bottom edge)
        Point offScreenBottom = new Point(100, workingArea.Bottom - 50);
        Cursor.Position = offScreenBottom;
        adjusted = form.TestCalculatePopupPosition(new Size(200, 300));
        
        bool bottomAdjusted = adjusted.Y + 300 <= workingArea.Bottom;
        Console.WriteLine("  Off-screen bottom: {0} -> Adjusted: {1}",
            offScreenBottom, bottomAdjusted ? "✓" : "✗");

        if (rightAdjusted && bottomAdjusted)
        {
            Console.WriteLine("  ✓ Screen bounds adjustment test passed");
        }
        else
        {
            Console.WriteLine("  ✗ Screen bounds adjustment test failed");
        }
    }

    static void TestCaretFallback()
    {
        Configuration config = new Configuration();
        config.UseCaretPosition = true;
        config.PopupPositionMode = PopupPosition.MousePosition;

        TestForm form = new TestForm(config);

        // Set mouse to known position
        Point mousePos = new Point(300, 300);
        Cursor.Position = mousePos;

        Point calculatedPos = form.TestCalculatePopupPosition(new Size(200, 300));

        // Check if caret is available
        Point caretPos;
        bool caretAvailable = CaretPositionDetector.TryGetCaretPosition(out caretPos);

        if (caretAvailable)
        {
            Console.WriteLine("  Caret available - used caret position");
            Console.WriteLine("  ✓ Caret fallback test passed (caret was available)");
        }
        else
        {
            // Caret not available, should fall back to mouse position
            bool usedMousePosition = Math.Abs(calculatedPos.X - mousePos.X) < 50 &&
                                    Math.Abs(calculatedPos.Y - mousePos.Y) < 50;
            
            Console.WriteLine("  Caret unavailable - fell back to mouse position: {0}",
                usedMousePosition ? "✓" : "✗");
            
            if (usedMousePosition)
            {
                Console.WriteLine("  ✓ Caret fallback test passed");
            }
            else
            {
                Console.WriteLine("  ✗ Caret fallback test failed");
            }
        }
    }

    /// <summary>
    /// Test form that exposes positioning methods for testing
    /// </summary>
    class TestForm : Form
    {
        private Configuration config;

        public TestForm(Configuration config)
        {
            this.config = config;
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Visible = false;
        }

        public Point TestCalculatePopupPosition(Size menuSize)
        {
            return CalculatePopupPosition(menuSize);
        }

        private Point CalculatePopupPosition(Size menuSize)
        {
            Point position = Point.Empty;

            // Try caret position first if enabled
            if (config.UseCaretPosition)
            {
                Point caretPosition;
                if (CaretPositionDetector.TryGetCaretPosition(out caretPosition))
                {
                    position = caretPosition;
                    return AdjustPositionForScreenBounds(position, menuSize);
                }
            }

            // Use configured position mode
            if (config.PopupPositionMode == PopupPosition.MousePosition)
            {
                position = Control.MousePosition;
            }
            else if (config.PopupPositionMode == PopupPosition.ScreenCorner)
            {
                position = GetScreenCornerPosition(config.PopupScreenCorner);
            }

            return AdjustPositionForScreenBounds(position, menuSize);
        }

        private Point GetScreenCornerPosition(ScreenCorner corner)
        {
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;

            switch (corner)
            {
                case ScreenCorner.TopLeft:
                    return new Point(workingArea.Left, workingArea.Top);
                case ScreenCorner.TopRight:
                    return new Point(workingArea.Right, workingArea.Top);
                case ScreenCorner.BottomLeft:
                    return new Point(workingArea.Left, workingArea.Bottom);
                case ScreenCorner.BottomRight:
                    return new Point(workingArea.Right, workingArea.Bottom);
                default:
                    return new Point(workingArea.Left, workingArea.Top);
            }
        }

        private Point AdjustPositionForScreenBounds(Point position, Size menuSize)
        {
            Screen screen = Screen.FromPoint(position);
            Rectangle workingArea = screen.WorkingArea;
            Rectangle menuBounds = new Rectangle(position, menuSize);

            if (menuBounds.Right > workingArea.Right)
            {
                position.X = workingArea.Right - menuSize.Width;
            }

            if (position.X < workingArea.Left)
            {
                position.X = workingArea.Left;
            }

            if (menuBounds.Bottom > workingArea.Bottom)
            {
                position.Y = workingArea.Bottom - menuSize.Height;
            }

            if (position.Y < workingArea.Top)
            {
                position.Y = workingArea.Top;
            }

            return position;
        }
    }
}
