using UnityEngine;

public class WindowManager : MonoBehaviour
{
   private OpenCloseWindow openWindow;

//this bool is true if no windows are open
    public bool CanOpenWindow()
    {
        return openWindow == null;
    }

//opening window and setting that window as Openwindow to keep track of it
    public void OpenWindow(OpenCloseWindow window)
    {
        if (openWindow != null)
            return;

        openWindow = window;
        window.Open();
    }

//closes window and makes openWindow null as no windows are then open
    public void CloseWindow(OpenCloseWindow window)
    {
        if (openWindow != window)
            return;

        window.Close();
        openWindow = null;
    }
}
