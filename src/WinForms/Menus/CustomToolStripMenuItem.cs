using System;
using System.Windows.Forms;

public class CustomToolStripMenuItem : ToolStripMenuItem
{
    // Backing field for the property
    private bool _isClicked = false;

    /// <summary>
    /// Gets or sets a value indicating whether the menu item has been clicked.
    /// </summary>
    public bool IsClicked
    {
        get { return _isClicked; }
        set { _isClicked = value; }
    }

    public CustomToolStripMenuItem(): base()
	{

	}
		
	public CustomToolStripMenuItem(string text) : base(text)
	{

	}
    
    // Override the click behavior to automatically toggle or set the flag
    protected override void OnClick(EventArgs e)
    {
        // Set to true when clicked (or toggle it using: _isClicked = !_isClicked;)
        _isClicked = true; 

        // Call the base class method to ensure standard click events still fire
        base.OnClick(e);
    }
}
