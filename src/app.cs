// 無理やり歌わせ計算機: 同じフォルダの app.html を自分の窓で開くだけの入れ物。
// ほかのソフトの操作、音声の解析、API の呼び出しはしない。外のページは開かない。
using System; using System.Drawing; using System.IO; using System.Reflection; using System.Threading.Tasks; using System.Windows.Forms;
using Microsoft.Web.WebView2.Core; using Microsoft.Web.WebView2.WinForms;
[assembly: AssemblyTitle("無理やり歌わせ計算機")] [assembly: AssemblyProduct("無理やり歌わせ計算機")] [assembly: AssemblyVersion("0.1.0.0")] [assembly: AssemblyFileVersion("0.1.0.0")]
class Win : Form {
  const string Host = "app.invalid"; readonly WebView2 v = new WebView2(); readonly string test;
  protected override bool ShowWithoutActivation { get { return test != null; } }
  Win(string t) {
    test = t; Text = "無理やり歌わせ計算機 0.1"; ClientSize = new Size(1240, 860); StartPosition = FormStartPosition.CenterScreen; Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    if (t != null) { StartPosition = FormStartPosition.Manual; Location = new Point(-20000, 0); ShowInTaskbar = false; }
    v.Dock = DockStyle.Fill; Controls.Add(v); Load += async (s, e) => { try { await Start(); } catch (WebView2RuntimeNotFoundException) { MessageBox.Show("Microsoft Edge WebView2 ランタイムが必要です。Microsoft の公式サイトから入れてください。", Text); Close(); } catch (Exception x) { if (test != null) { File.WriteAllText(test, "ERR " + x); Close(); } else { MessageBox.Show(x.Message, Text); Close(); } } };
  }
  async Task Start() {
    var data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MuriyariKeisanki" + (test != null ? "Test" : ""));
    var env = await CoreWebView2Environment.CreateAsync(null, data, new CoreWebView2EnvironmentOptions("--disable-background-networking --disable-component-update"));
    await v.EnsureCoreWebView2Async(env); var c = v.CoreWebView2; var g = c.Settings;
    g.AreDevToolsEnabled = false; g.IsStatusBarEnabled = false; g.IsReputationCheckingRequired = false; g.IsPasswordAutosaveEnabled = false; g.IsGeneralAutofillEnabled = false; g.AreHostObjectsAllowed = false; g.IsWebMessageEnabled = false;
    c.SetVirtualHostNameToFolderMapping(Host, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "web"), CoreWebView2HostResourceAccessKind.Deny);
    c.NavigationStarting += (s, e) => { if (!e.Uri.StartsWith("https://" + Host + "/")) e.Cancel = true; };
    c.NewWindowRequested += (s, e) => e.Handled = true;
    c.DownloadStarting += (s, e) => {                                  // 保存先をたずねる（イベントの外で窓を出す）
      e.Handled = true; if (test != null) { e.ResultFilePath = test + ".json"; return; }
      var w = e.GetDeferral(); BeginInvoke(new Action(() => { using (w) using (var d = new SaveFileDialog { FileName = Path.GetFileName(e.ResultFilePath), Filter = "歌のデータ (*.json)|*.json" }) { if (d.ShowDialog(this) == DialogResult.OK) e.ResultFilePath = d.FileName; else e.Cancel = true; } }));
    };
    if (test != null) c.NavigationCompleted += async (s, e) => { var r = await c.ExecuteScriptAsync("(()=>{document.getElementById('demo').click();document.getElementById('save').click();return document.title+'|'+document.querySelectorAll('.ph').length+'|'+document.getElementById('sum').textContent+'|'+(localStorage.getItem('muriyari')||'').length+'|'+location.origin})()"); await Task.Delay(1500); using (var f = File.Create(test + ".png")) await c.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, f); File.WriteAllText(test, r); Close(); };
    c.Navigate("https://" + Host + "/app.html");
  }
  [STAThread] static void Main(string[] a) { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Win(a.Length == 2 && a[0] == "--selftest" ? Path.GetFullPath(a[1]) : null)); }
}
