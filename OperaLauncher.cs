using System;
using System.Diagnostics;
using MediaPortal.GUI.Library;
using MediaPortal.Configuration;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;

namespace OperaLauncher
{
  [PluginIcons("OperaLauncher.opera-logo.png", "OperaLauncher.opera-logo_disabled.png")]

  public class OperaLauncher : GUIWindow, ISetupForm
  {
    public const string PLUGIN_NAME = "Opera Mobile Launcher";
    public string Path;
    public bool noFullscreen;
    public bool TouchInferface;
    public string Arguments;
    public bool UseButtonForwarding;
    public IntPtr OperaHwnd = IntPtr.Zero;
    public IntPtr MediaPortalHwnd = IntPtr.Zero;
    public IntPtr TaskBarHwnd = IntPtr.Zero;

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool BringWindowToTop(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool EnableWindow(IntPtr hWnd, bool bEnable);

    [DllImport("user32.dll")]
    private static extern IntPtr SetFocus(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetActiveWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);


    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_APPCOMMAND = 0x0319;

    private const int VK_RETURN = 0x0D;
    private const int VK_LEFT = 0x25;
    private const int VK_UP = 0x26;
    private const int VK_RIGHT = 0x27;
    private const int VK_DOWN = 0x28;
    private const int VK_F1 = 0x70;
    private const int VK_F2 = 0x71;
    private const int VK_NUMPAD0 = 0x60;
    private const int VK_NUMPAD1 = 0x61;
    private const int VK_NUMPAD2 = 0x62;
    private const int VK_NUMPAD3 = 0x63;
    private const int VK_NUMPAD4 = 0x64;
    private const int VK_NUMPAD5 = 0x65;
    private const int VK_NUMPAD6 = 0x66;
    private const int VK_NUMPAD7 = 0x67;
    private const int VK_NUMPAD8 = 0x68;
    private const int VK_NUMPAD9 = 0x69;
    private const int VK_BACK = 0x8;

    private const int SWP_HIDEWINDOW = 0x80;
    private const int SWP_SHOWWINDOW = 0x40;
    private const int SWP_NOMOVE = 0x2;

    public string MediaPortalWindowName = "WindowsForms10.Window.8.app.0.2386859";

    ProcessStartInfo startInfo = new ProcessStartInfo();
    Process opera = new Process();
    public OperaLauncher()
    {
      using (MediaPortal.Profile.Settings xmlReader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        Path = xmlReader.GetValueAsString(OperaLauncher.PLUGIN_NAME, "Path", "");
        noFullscreen = xmlReader.GetValueAsBool(OperaLauncher.PLUGIN_NAME, "noFullscreen", false);
        TouchInferface = xmlReader.GetValueAsBool(OperaLauncher.PLUGIN_NAME, "TouchInferface", false);
        Arguments = xmlReader.GetValueAsString(OperaLauncher.PLUGIN_NAME, "Arguments", "");
        UseButtonForwarding = xmlReader.GetValueAsBool(OperaLauncher.PLUGIN_NAME, "UseButtonForwarding", true);
      }
    }

    protected override void OnPageLoad()
    {
      string strUrl = GUIPropertyManager.GetProperty("#browserlink");
      startOpera(strUrl);

      if(!UseButtonForwarding)
        GUIWindowManager.ShowPreviousWindow();
      base.OnPageLoad();

    }

    protected override void OnPageDestroy(int newWindowId)
    {
      //close opera
      opera.CloseMainWindow();
      if (UseButtonForwarding)
      {
        SetWindowPos(TaskBarHwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_SHOWWINDOW);
        ShowWindowAsync(FindWindow(MediaPortalWindowName, null), 9); //restore MP
      }
    }

    public void startOpera(string strUrl = null)
    {
      string arguments = "";
      if (!noFullscreen)
        arguments += " -fullscreen";
      if (TouchInferface)
        arguments += " -tabletui";
      else
        arguments += " -notouchwithtouchevents";

      arguments += " -hasmenuandback";
      arguments += " " + Arguments;

      opera.StartInfo.FileName = @Path;
      opera.StartInfo.WorkingDirectory = Directory.GetParent(Path).FullName;
      if (strUrl != null)
        opera.StartInfo.Arguments = arguments + " -url " + strUrl;
      else
        opera.StartInfo.Arguments = arguments;

      opera.StartInfo.CreateNoWindow = true;
      //opera.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;

      try
      {
        opera.Start();
        opera.WaitForInputIdle();

        //ShowWindowAsync(MediaPortalHwnd, 0); //verberg MP
        
        if (UseButtonForwarding)
        {
          Thread.Sleep(100);  // <-- ugly hack

          if (opera.MainWindowHandle == IntPtr.Zero)
          {
            Log.Debug("Opera process handle not found, finding by Window name");
            OperaHwnd = FindOperaWindowHandle();
          }
          else
          {
            OperaHwnd = opera.MainWindowHandle;
            Log.Debug("opera.MainWindowHandle: " + opera.MainWindowHandle);
          }

          MediaPortalHwnd = FindWindow(MediaPortalWindowName, null);

          Log.Debug("Opera Handle: " + OperaHwnd);
          Log.Debug("MediaPortal Handle: " + MediaPortalHwnd);

          TaskBarHwnd = FindWindow("Shell_traywnd", "");
          SetWindowPos(TaskBarHwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_HIDEWINDOW);   // Hide Taskbar

          SetForegroundWindow(MediaPortalHwnd); //mediaportal to foreground
          SetWindowPos(MediaPortalHwnd, OperaHwnd, 0, 0, SystemInformation.PrimaryMonitorSize.Width, SystemInformation.PrimaryMonitorSize.Height, SWP_HIDEWINDOW | SWP_NOMOVE); //mediaportol on top, but hidden
        }

        Cursor.Hide();
      }
      catch (Exception ex)
      {
        Log.Error("Start Opera failed: " + ex.Message);
        Cursor.Show();
      }
    }

    public IntPtr FindOperaWindowHandle()
    {
      string OperaWindowName = "Opera Mobile (480x800)";
      if (!noFullscreen)
      {
        OperaWindowName = "Opera Mobile (" + SystemInformation.PrimaryMonitorSize.Width + "x" + SystemInformation.PrimaryMonitorSize.Height + ")";
      }
      else if (Arguments.Contains("-displaysize"))
      {
        Match match = Regex.Match(Arguments, @"-displaysize ([0-9x]*)\s*", RegexOptions.IgnoreCase);
        if (match.Success)
        {
          // Finally, we get the Group value and display it.
          string resolution = match.Groups[1].Value;
          OperaWindowName = "Opera Mobile (" + resolution + ")";
        }
      }
      
      Log.Debug("OperaWindowName: " + OperaWindowName);
      OperaHwnd = FindWindowEx(IntPtr.Zero, IntPtr.Zero, "QWidget", OperaWindowName);
      Log.Debug("OperaHwnd: " + OperaHwnd);
      return OperaHwnd;
    }

    public override void OnAction(MediaPortal.GUI.Library.Action action)
    {
      if (UseButtonForwarding)
      {
        switch (action.wID)
        {
          case MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU:
            GUIPropertyManager.SetProperty("#keypressed", "Info");
            Log.Debug("Info");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_F1, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_F1, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_PREV_ITEM:
            GUIPropertyManager.SetProperty("#keypressed", "Replay");
            Log.Debug("Replay");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_F2, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_F2, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_UP:
            GUIPropertyManager.SetProperty("#keypressed", "Channel Up");
            Log.Debug("Channel Up");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD8, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD8, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_DOWN:
            GUIPropertyManager.SetProperty("#keypressed", "Channel Down");
            Log.Debug("Channel Down");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD2, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD2, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM:
            GUIPropertyManager.SetProperty("#keypressed", "OK");
            Log.Debug("OK");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_RETURN, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_RETURN, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_LEFT:
            GUIPropertyManager.SetProperty("#keypressed", "LEFT");
            Log.Debug("LEFT");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_LEFT, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_LEFT, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_RIGHT:
            GUIPropertyManager.SetProperty("#keypressed", "RIGHT");
            Log.Debug("RIGHT");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_RIGHT, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_RIGHT, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_UP:
            GUIPropertyManager.SetProperty("#keypressed", "UP");
            Log.Debug("UP");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_UP, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_UP, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_DOWN:
            GUIPropertyManager.SetProperty("#keypressed", "DOWN");
            Log.Debug("DOWN");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_DOWN, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_DOWN, 0);
            break;

          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_0:
            GUIPropertyManager.SetProperty("#keypressed", "0");
            Log.Debug("0");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD0, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD0, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_1:
            GUIPropertyManager.SetProperty("#keypressed", "1");
            Log.Debug("1");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD1, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD1, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_2:
            GUIPropertyManager.SetProperty("#keypressed", "2");
            Log.Debug("2");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD2, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD2, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_3:
            GUIPropertyManager.SetProperty("#keypressed", "3");
            Log.Debug("3");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD3, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD3, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_4:
            GUIPropertyManager.SetProperty("#keypressed", "4");
            Log.Debug("4");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD4, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD4, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_5:
            GUIPropertyManager.SetProperty("#keypressed", "5");
            Log.Debug("5");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD5, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD5, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_6:
            GUIPropertyManager.SetProperty("#keypressed", "6");
            Log.Debug("6");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD6, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD6, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_7:
            GUIPropertyManager.SetProperty("#keypressed", "7");
            Log.Debug("7");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD7, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD7, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_8:
            GUIPropertyManager.SetProperty("#keypressed", "8");
            Log.Debug("8");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD8, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD8, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.REMOTE_9:
            GUIPropertyManager.SetProperty("#keypressed", "9");
            Log.Debug("9");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_NUMPAD9, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_NUMPAD9, 0);
            break;
          case MediaPortal.GUI.Library.Action.ActionType.ACTION_REWIND:
            GUIPropertyManager.SetProperty("#keypressed", "REWIND");
            Log.Debug("REWIND");
            SendMessage(OperaHwnd, WM_KEYDOWN, VK_BACK, 0);
            SendMessage(OperaHwnd, WM_KEYUP, VK_BACK, 0);
            break;
        }
      }
      base.OnAction(action);
    }


    public override bool Init() //bij het laden van MediaPortal
    {
      Log.Debug("Init Opera Mobile Launcher");
      if (UseButtonForwarding)
        return Load(GUIGraphicsContext.Skin + @"\OperaMobile.xml");
      else
        return true;
    }

    #region ISetupForm Members

    // Returns the name of the plugin which is shown in the plugin menu
    public string PluginName()
    {
      return PLUGIN_NAME;
    }

    // Returns the description of the plugin is shown in the plugin menu
    public string Description()
    {
      return "Starts Opera Mobile Emulator from MediaPortal";
    }

    // Returns the author of the plugin which is shown in the plugin menu
    public string Author()
    {
      return "Dragy";
    }

    // show the setup dialog
    public void ShowPlugin()
    {
      FormSettings frm = new FormSettings();
      frm.ShowDialog();
    }

    // Indicates whether plugin can be enabled/disabled
    public bool CanEnable()
    {
      return true;
    }

    // Get Windows-ID
    public int GetWindowId()
    {
      // WindowID of windowplugin belonging to this setup
      // enter your own unique code
      return 156778;
    }

    // Indicates if plugin is enabled by default;
    public bool DefaultEnabled()
    {
      return true;
    }

    // indicates if a plugin has it's own setup screen
    public bool HasSetup()
    {
      return true;
    }

    /// <summary>
    /// If the plugin should have it's own button on the main menu of MediaPortal then it
    /// should return true to this method, otherwise if it should not be on home
    /// it should return false
    /// </summary>
    /// <param name="strButtonText">text the button should have</param>
    /// <param name="strButtonImage">image for the button, or empty for default</param>
    /// <param name="strButtonImageFocus">image for the button, or empty for default</param>
    /// <param name="strPictureImage">subpicture for the button or empty for none</param>
    /// <returns>true : plugin needs it's own button on home
    /// false : plugin does not need it's own button on home</returns>

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = "Opera Mobile";
      strButtonImage = String.Empty;
      strButtonImageFocus = String.Empty;
      strPictureImage = String.Empty;
      return true;
    }

    // With GetID it will be an window-plugin / otherwise a process-plugin
    // Enter the id number here again
    public override int GetID
    {
      get
      {
        return 156778;
      }

      set
      {
      }
    }

    #endregion

  }
}