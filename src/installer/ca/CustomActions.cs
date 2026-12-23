using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using WixToolset.Dtf.WindowsInstaller;

namespace FeatureHeist.Ca
{
    public static class CustomActions
    {
        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        sealed class Owner : IWin32Window
        {
            public Owner(IntPtr h) { Handle = h; }
            public IntPtr Handle { get; }
        }

        // SourceDlg "Browse" for ISO: file dialog, result in FH_ISO_NEW (empty when cancelled)
        [CustomAction]
        public static ActionResult BrowseIso(Session session)
        {
            var current = session["ISO"];
            var owner = new Owner(GetForegroundWindow());
            string picked = null;
            var t = new Thread(() =>
            {
                using (var d = new OpenFileDialog())
                {
                    d.Filter = "Windows Server (*.iso;*.wim;*.esd)|*.iso;*.wim;*.esd|*.*|*.*";
                    d.CheckFileExists = true;
                    try
                    {
                        var dir = File.Exists(current) ? Path.GetDirectoryName(current) : current;
                        if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir)) d.InitialDirectory = dir;
                    }
                    catch (ArgumentException) { }
                    if (d.ShowDialog(owner) == DialogResult.OK) picked = d.FileName;
                }
            });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            session["FH_ISO_NEW"] = picked ?? string.Empty;
            return ActionResult.Success;
        }

        // SourceDlg folder button: folder dialog, result in FH_DIR_NEW (empty when cancelled)
        [CustomAction]
        public static ActionResult BrowseFolder(Session session)
        {
            var current = session["PAYLOADDIR"];
            var title = session["FH_DIR_TITLE"];
            var owner = new Owner(GetForegroundWindow());
            string picked = null;
            var t = new Thread(() =>
            {
                using (var d = new FolderBrowserDialog())
                {
                    d.Description = title;
                    try
                    {
                        while (!string.IsNullOrWhiteSpace(current) && !Directory.Exists(current)) current = Path.GetDirectoryName(current);
                        if (!string.IsNullOrWhiteSpace(current)) d.SelectedPath = current;
                    }
                    catch (ArgumentException) { }
                    if (d.ShowDialog(owner) == DialogResult.OK) picked = d.SelectedPath;
                }
            });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            session["FH_DIR_NEW"] = picked ?? string.Empty;
            return ActionResult.Success;
        }

        // SourceDlg "Next": FH_SRC_MISSING is set if a package has neither extracted files nor a source
        [CustomAction]
        public static ActionResult CheckSource(Session session)
        {
            var build = FileVersionInfo.GetVersionInfo(Path.Combine(Environment.SystemDirectory, "ntoskrnl.exe")).FileBuildPart.ToString();
            var missing = false;
            // same conditions as FH_ADD_* in FeatureHeist.wxs
            foreach (var p in new[] { new[] { "MPIO", "OLD_MPIO", "FH_PKG_MPIO" }, new[] { "LBFO", "OLD_LBFO", "FH_LBFOSVC" }, new[] { "LbfoAdmin", "OLD_ADMIN", "FH_PKG_ADMIN" } })
            {
                if (!session.EvaluateCondition($"&{p[0]}=3 AND NOT !{p[0]}=3 AND NOT {p[1]} AND NOT {p[2]}")) continue;
                missing |= !Exists(session["PAYLOADDIR"], build, p[0].ToLowerInvariant(), "manifest.json");
            }
            session["FH_SRC_MISSING"] = missing && !IsSource(session["ISO"].Trim()) ? "1" : string.Empty;
            return ActionResult.Success;
        }

        static bool IsSource(string s)
        {
            if (s.Length == 0) return false;
            if (Regex.IsMatch(s, @"\.(iso|wim|esd)$", RegexOptions.IgnoreCase)) return Exists(s);
            return Exists(s, "sources", "install.wim") || Exists(s, "sources", "install.esd");
        }

        static bool Exists(params string[] parts)
        {
            try { return File.Exists(Path.Combine(parts)); }
            catch (ArgumentException) { return false; }
        }
    }
}
