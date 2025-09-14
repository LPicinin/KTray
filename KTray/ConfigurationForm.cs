using System.Drawing.Printing;

namespace KTray
{
    public partial class ConfigurationForm : Form
    {
        public ConfigurationForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = "POS-80";

           pd.PrintPage += (sender, e) =>
            {
                e.Graphics.DrawString(txTexto.Text, new Font("Consolas", 10), Brushes.Black, 0, 0);
            };

            pd.Print();
        }
    }
}
