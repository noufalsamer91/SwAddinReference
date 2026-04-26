using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms.Integration;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;
using Environment = System.Environment;

namespace SwAddinReference
{
    [ComVisible(true)]
    [Guid("6F2A91E5-4D8B-43C7-8E15-7C2D9A6B4F11")]
    [ProgId("SwAddinReference.BoxAddIn")]
    public class BoxAddIn : ISwAddin
    {
        private ISldWorks _swApp;
        private int _addinCookie;
        private ITaskpaneView _taskpaneView;
        private TaskPaneControl _taskPaneControl;
        private ElementHost _elementHost;

        public static ISldWorks SwApp { get; private set; }

        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SwAddinReference",
            "log.txt");

        private static void Log(string message)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
                File.AppendAllText(LogPath, $"{DateTime.Now:HH:mm:ss} {message}\r\n");
            }
            catch { }
        }

        #region ISwAddin

        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            Log("ConnectToSW");
            try
            {
                _swApp = (ISldWorks)ThisSW;
                SwApp = _swApp;
                _addinCookie = Cookie;

                _swApp.SetAddinCallbackInfo2(0, this, _addinCookie);
                CreateTaskPane();
            }
            catch (Exception ex)
            {
                Log("ConnectToSW ERROR: " + ex);
                System.Windows.Forms.MessageBox.Show(
                    "SwAddinReference failed to load: " + ex.Message,
                    "SwAddinReference",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
            return true;
        }

        public bool DisconnectFromSW()
        {
            Log("DisconnectFromSW");
            try
            {
                RemoveTaskPane();
                _swApp = null;
                SwApp = null;
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            catch (Exception ex)
            {
                Log("DisconnectFromSW ERROR: " + ex);
            }
            return true;
        }

        #endregion

        #region Task pane

        private void CreateTaskPane()
        {
            string iconPath = CreateTaskPaneIcon();
            _taskpaneView = _swApp.CreateTaskpaneView2(iconPath, "Box Resizer");

            if (_taskpaneView == null)
                return;

            _taskPaneControl = new TaskPaneControl();
            _elementHost = new ElementHost
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Child = _taskPaneControl
            };
            _elementHost.Select();
            _taskpaneView.DisplayWindowFromHandlex64(_elementHost.Handle.ToInt64());
        }

        private void RemoveTaskPane()
        {
            if (_taskpaneView != null)
            {
                _taskpaneView.DeleteView();
                _taskpaneView = null;
            }
            if (_elementHost != null)
            {
                _elementHost.Dispose();
                _elementHost = null;
            }
            _taskPaneControl = null;
        }

        // Icon is generated at runtime to a per-user folder.
        // The install dir under %ProgramFiles% is read-only for non-admins, so a fixed-path bitmap won't work there.
        private static string CreateTaskPaneIcon()
        {
            string iconDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SwAddinReference");
            Directory.CreateDirectory(iconDir);
            string iconPath = Path.Combine(iconDir, "icon.bmp");

            using (var bmp = new System.Drawing.Bitmap(20, 20))
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.Clear(System.Drawing.Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                using (var font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold))
                using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(0, 100, 180)))
                {
                    var sf = new System.Drawing.StringFormat
                    {
                        Alignment = System.Drawing.StringAlignment.Center,
                        LineAlignment = System.Drawing.StringAlignment.Center
                    };
                    g.DrawString("B", font, brush, new System.Drawing.RectangleF(0, 0, 20, 20), sf);
                }

                bmp.Save(iconPath, System.Drawing.Imaging.ImageFormat.Bmp);
            }

            return iconPath;
        }

        #endregion

        #region COM registration

        [ComRegisterFunction]
        public static void RegisterFunction(Type t)
        {
            try
            {
                var keyPath = @"SOFTWARE\SolidWorks\AddIns\{" + t.GUID + "}";

                using (var key = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(keyPath))
                {
                    key.SetValue(null, 1);
                    key.SetValue("Title", "SwAddinReference");
                    key.SetValue("Description", "Parametric box resizer reference add-in");
                }

                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(keyPath))
                {
                    key.SetValue(null, 1);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Failed to register add-in: " + ex.Message,
                    "SwAddinReference",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        [ComUnregisterFunction]
        public static void UnregisterFunction(Type t)
        {
            try
            {
                var keyPath = @"SOFTWARE\SolidWorks\AddIns\{" + t.GUID + "}";
                Microsoft.Win32.Registry.LocalMachine.DeleteSubKeyTree(keyPath, false);
                Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(keyPath, false);
            }
            catch { }
        }

        #endregion
    }
}
