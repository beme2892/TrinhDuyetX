using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
namespace TrinhDuyetX;
public class MainForm : Form {
    private WebView2 wv = new() { Dock = DockStyle.Fill };
    public MainForm() {
        Text = "TrinhDuyetX";
        Size = new System.Drawing.Size(1400, 900);
        Controls.Add(wv);
        Load += async (_, _) => {
            await wv.EnsureCoreWebView2Async();
            wv.CoreWebView2.Navigate("https://google.com");
        };
    }
}