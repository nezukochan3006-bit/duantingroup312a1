using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace TypingTestApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            var webView = new WebView2();
            webView.Dock = DockStyle.Fill;
            this.Controls.Add(webView);
            
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.Navigate(System.IO.Path.Combine(
                Application.StartupPath, "index.html"));
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}