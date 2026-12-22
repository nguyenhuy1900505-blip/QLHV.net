using QLHienvatnet.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHienvatnet
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MessageBox.Show(
                "Đây là sản phẩm nghiên cứu và phát triển của sinh viên, không có giá trị thương mại; chỉ có giá trị mang tính nghiên cứu.\n\n" +
                "Sản phẩm được nghiên cứu và phát triển dựa theo tham chiếu chuẩn ISO 9001:2015.",
                "Thông báo nghiên cứu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Application.Run(new FrmLogin());
        }
    }
}
