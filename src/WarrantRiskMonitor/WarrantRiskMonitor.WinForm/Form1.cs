using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WarrantRiskMonitor.WinForm
{
    public partial class Form1 : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;
        
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        
        public Form1()
        {
            InitializeComponent();

            // 設定搜尋框浮水印
            SendMessage(txtKeyword.Handle, EM_SETCUEBANNER, 0, "輸入權證代碼搜尋 (如 03001)...");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
