using System;
using System.Windows.Forms;

namespace Geyser
{
	public partial class RichiestaIP : Form
	{
		public static string IP {get; set;}
		public RichiestaIP()
		{
			InitializeComponent();
		}
		private void ConfermaIP(object sender, EventArgs e)
		{
			IP = txtIP.Text;
			DialogResult = DialogResult.OK;
			Close();
		}
        private void TastoPremuto(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ConfermaIP(1, new EventArgs());
            }
        }
    }
}
