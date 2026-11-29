using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace SuperClone;

/// <summary>One clone window. Its WebView2 uses this clone's own user-data
/// folder, so its cookies and logins never mix with other clones.</summary>
public sealed class CloneWindow : Form
{
    private readonly CloneItem _clone;
    private readonly WebView2 _web = new() { Dock = DockStyle.Fill };

    public string CloneId => _clone.Id;

    public CloneWindow(CloneItem clone)
    {
        _clone = clone;
        Text = "Super Clone - " + clone.Name;
        Width = 1100;
        Height = 750;
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(_web);
        Load += async (_, _) => await InitAsync();
    }

    private async Task InitAsync()
    {
        try
        {
            var userData = CloneStore.ProfileDir(_clone.Id);
            Directory.CreateDirectory(userData);
            var env = await CoreWebView2Environment.CreateAsync(null, userData);
            await _web.EnsureCoreWebView2Async(env);
            _web.CoreWebView2.Navigate(_clone.Url);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            MessageBox.Show(this,
                "WebView2 Runtime nahi mila. Microsoft Edge WebView2 Runtime install karein, phir dobara kholein:\nhttps://developer.microsoft.com/en-us/microsoft-edge/webview2/",
                "WebView2 chahiye",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Clone kholne me masla aaya: " + ex.Message,
                "Super Clone",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
