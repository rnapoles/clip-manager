using System;
using ClipManager.Models;

/// <summary>
/// Test for text sanitization in ClipItem.GetPreview()
/// Verifies that newlines, tabs, and control characters are removed
/// </summary>
class TestTextSanitization
{
    static void Main()
    {
        Console.WriteLine("=== Text Sanitization Test ===\n");

        bool allTestsPassed = true;

        // Test 1: Newline removal
        Console.WriteLine("Test 1: Remove newlines (\\n)");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Line 1\nLine 2\nLine 3"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("\n"))
            {
                Console.WriteLine("  PASS: Newlines removed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Newlines still present");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 2: Carriage return removal
        Console.WriteLine("\nTest 2: Remove carriage returns (\\r)");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Line 1\rLine 2\rLine 3"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("\r"))
            {
                Console.WriteLine("  PASS: Carriage returns removed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Carriage returns still present");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 3: Windows line ending removal (\\r\\n)
        Console.WriteLine("\nTest 3: Remove Windows line endings (\\r\\n)");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Line 1\r\nLine 2\r\nLine 3"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("\r") && !preview.Contains("\n"))
            {
                Console.WriteLine("  PASS: Windows line endings removed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Line endings still present");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 4: Tab removal
        Console.WriteLine("\nTest 4: Remove tabs (\\t)");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Column1\tColumn2\tColumn3"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("\t"))
            {
                Console.WriteLine("  PASS: Tabs removed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Tabs still present");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 5: Multiple spaces collapsed
        Console.WriteLine("\nTest 5: Collapse multiple spaces");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Word1    Word2     Word3"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("  "))
            {
                Console.WriteLine("  PASS: Multiple spaces collapsed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Multiple spaces still present");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 6: Truncation with ellipsis
        Console.WriteLine("\nTest 6: Truncate long text with ellipsis");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "This is a very long text that should be truncated to fit within the maximum length"
            };

            string preview = clip.GetPreview(30);
            
            if (preview.EndsWith("...") && preview.Length == 33) // 30 + "..."
            {
                Console.WriteLine("  PASS: Text truncated with ellipsis");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Truncation incorrect");
                Console.WriteLine("  Expected length: 33, Got: " + preview.Length);
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 7: Complex multi-line text
        Console.WriteLine("\nTest 7: Complex multi-line text with tabs");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "Line 1\r\nLine 2\tTabbed\nLine 3\r\n\tIndented"
            };

            string preview = clip.GetPreview(100);
            
            if (!preview.Contains("\n") && !preview.Contains("\r") && !preview.Contains("\t"))
            {
                Console.WriteLine("  PASS: All control characters removed");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Some control characters remain");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 8: Empty after sanitization
        Console.WriteLine("\nTest 8: Text that becomes empty after sanitization");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Text,
                TextContent = "\n\r\t   \n\r"
            };

            string preview = clip.GetPreview(100);
            
            if (preview == "[Empty]")
            {
                Console.WriteLine("  PASS: Empty text handled correctly");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected [Empty], got: \"" + preview + "\"");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Test 9: Bitmap type
        Console.WriteLine("\nTest 9: Bitmap content type");
        try
        {
            ClipItem clip = new ClipItem
            {
                ContentType = ClipContentType.Bitmap,
                BitmapContent = new byte[] { 1, 2, 3 }
            };

            string preview = clip.GetPreview(100);
            
            if (preview == "[Image]")
            {
                Console.WriteLine("  PASS: Bitmap shows [Image]");
                Console.WriteLine("  Result: \"" + preview + "\"");
            }
            else
            {
                Console.WriteLine("  FAIL: Expected [Image], got: \"" + preview + "\"");
                allTestsPassed = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("  FAIL: " + ex.Message);
            allTestsPassed = false;
        }

        // Summary
        Console.WriteLine("\n=== Test Summary ===");
        if (allTestsPassed)
        {
            Console.WriteLine("All tests PASSED!");
            Console.WriteLine("\nText Sanitization Features:");
            Console.WriteLine("  ✓ Removes newlines (\\n)");
            Console.WriteLine("  ✓ Removes carriage returns (\\r)");
            Console.WriteLine("  ✓ Removes tabs (\\t)");
            Console.WriteLine("  ✓ Removes control characters");
            Console.WriteLine("  ✓ Collapses multiple spaces");
            Console.WriteLine("  ✓ Trims leading/trailing spaces");
            Console.WriteLine("  ✓ Truncates with ellipsis (...)");
            Console.WriteLine("  ✓ Handles empty text");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("Some tests FAILED!");
            Environment.Exit(1);
        }
    }
}
