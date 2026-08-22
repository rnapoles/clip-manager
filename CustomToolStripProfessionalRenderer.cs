using System.Drawing;
using System.Windows.Forms;

namespace ClipManager
{
  public class CustomToolStripProfessionalRenderer : ToolStripProfessionalRenderer
  {
      protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
      {
          if (e.Item.Selected)
          {
              // Draw custom hover background
              Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);
              e.Graphics.FillRectangle(Brushes.DarkGray, rc);
              e.Graphics.DrawRectangle(Pens.Black, rc);
          }
          else
          {
              base.OnRenderMenuItemBackground(e);
          }
      }

      protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
      {
          // Change text color during custom paint
          e.TextColor = e.Item.Selected ? Color.White : Color.Black;
          base.OnRenderItemText(e);
      }
  }
}

